using Bookstore.Data;
using Bookstore.DTOs.Common;
using Bookstore.DTOs.Orders;
using Bookstore.Models;
using Bookstore.Models.Enums;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderDto> CheckoutAsync(string userId, CheckoutDto dto)
    {
        var address = await _context.ShippingAddresses
            .FirstOrDefaultAsync(a => a.Id == dto.ShippingAddressId && a.ApplicationUserId == userId)
            ?? throw new ArgumentException("Invalid shipping address selected.");

        var cart = await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.ApplicationUserId == userId)
            ?? throw new InvalidOperationException("Cart not found.");

        if (!cart.Items.Any())
            throw new InvalidOperationException("Your cart is empty.");

        // Begin transaction for atomic stock decrement & order placement
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Re-validate stock and books
            foreach (var cartItem in cart.Items)
            {
                var book = await _context.Books.FindAsync(cartItem.BookId);
                if (book == null || book.IsDeleted)
                    throw new InvalidOperationException($"Book '{cartItem.Book?.Title ?? "Unknown"}' is no longer available.");

                if (book.StockQuantity < cartItem.Quantity)
                    throw new InvalidOperationException($"Not enough stock for '{book.Title}'. Available: {book.StockQuantity}.");

                // Decrement stock
                book.StockQuantity -= cartItem.Quantity;
            }

            // Generate unique readable order number
            var datePrefix = DateTime.UtcNow.ToString("yyyyMMdd");
            var todayCount = await _context.Orders
                .CountAsync(o => o.OrderNumber.StartsWith($"ORD-{datePrefix}"));
            var orderNumber = $"ORD-{datePrefix}-{(todayCount + 1):D4}";

            // Capture prices at checkout time
            var orderItems = cart.Items.Select(ci => new OrderItem
            {
                BookId = ci.BookId,
                Quantity = ci.Quantity,
                PriceAtPurchase = ci.Book.Price
            }).ToList();

            var totalAmount = orderItems.Sum(oi => oi.PriceAtPurchase * oi.Quantity);

            var order = new Order
            {
                OrderNumber = orderNumber,
                ApplicationUserId = userId,
                ShippingAddressId = dto.ShippingAddressId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                TotalAmount = totalAmount,
                Items = orderItems
            };

            _context.Orders.Add(order);

            // Empty cart upon successful order creation
            _context.CartItems.RemoveRange(cart.Items);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return (await GetOrderByIdAsync(order.Id))!;
        }
        catch (DbUpdateConcurrencyException)
        {
            await transaction.RollbackAsync();
            throw new InvalidOperationException("Another checkout modified stock at the same time. Please try again.");
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> GetCustomerOrdersAsync(string userId)
    {
        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.ApplicationUserId == userId)
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.Items)
                .ThenInclude(i => i.Book)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(MapToDto);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(int orderId, string? userId = null)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.Items)
                .ThenInclude(i => i.Book)
            .Where(o => o.Id == orderId);

        if (!string.IsNullOrEmpty(userId))
        {
            query = query.Where(o => o.ApplicationUserId == userId);
        }

        var order = await query.FirstOrDefaultAsync();
        return order == null ? null : MapToDto(order);
    }

    public async Task<bool> CancelOrderAsync(int orderId, string userId)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(o => o.Id == orderId && o.ApplicationUserId == userId);

        if (order == null) return false;

        // Orders can only be cancelled while pending or paid
        if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Paid)
            throw new InvalidOperationException($"Cannot cancel order in status '{order.Status}'. Only pending or paid orders can be cancelled.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // Restore stock
            foreach (var item in order.Items)
            {
                var book = await _context.Books.FindAsync(item.BookId);
                if (book != null)
                {
                    book.StockQuantity += item.Quantity;
                }
            }

            order.Status = OrderStatus.Cancelled;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<PagedResult<OrderDto>> GetAllOrdersAsync(OrderFilterQuery query)
    {
        var dbQuery = _context.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.ShippingAddress)
            .Include(o => o.Items)
                .ThenInclude(i => i.Book)
            .AsQueryable();

        if (query.Status.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.Status == query.Status.Value);
        }

        if (query.FromDate.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.CreatedAt >= query.FromDate.Value);
        }

        if (query.ToDate.HasValue)
        {
            dbQuery = dbQuery.Where(o => o.CreatedAt <= query.ToDate.Value);
        }

        dbQuery = dbQuery.OrderByDescending(o => o.CreatedAt);

        var total = await dbQuery.CountAsync();
        var page = query.Page <= 0 ? 1 : query.Page;
        var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

        var items = await dbQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<OrderDto>
        {
            Items = items.Select(MapToDto),
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
    {
        var order = await _context.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId)
            ?? throw new KeyNotFoundException("Order not found.");

        ValidateStatusTransition(order.Status, newStatus);

        // If transitioning to Cancelled or Refunded from active state, restore stock
        if (newStatus == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
            {
                var book = await _context.Books.FindAsync(item.BookId);
                if (book != null) book.StockQuantity += item.Quantity;
            }
        }

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return (await GetOrderByIdAsync(orderId))!;
    }

    private static void ValidateStatusTransition(OrderStatus current, OrderStatus next)
    {
        var isValid = (current, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Paid) => true,
            (OrderStatus.Pending, OrderStatus.Cancelled) => true,
            (OrderStatus.Paid, OrderStatus.Processing) => true,
            (OrderStatus.Paid, OrderStatus.Cancelled) => true,
            (OrderStatus.Paid, OrderStatus.Refunded) => true,
            (OrderStatus.Processing, OrderStatus.Shipped) => true,
            (OrderStatus.Processing, OrderStatus.Refunded) => true,
            (OrderStatus.Shipped, OrderStatus.Delivered) => true,
            (OrderStatus.Shipped, OrderStatus.Refunded) => true,
            (OrderStatus.Delivered, OrderStatus.Refunded) => true,
            _ => false
        };

        if (!isValid)
            throw new InvalidOperationException($"Invalid status transition from '{current}' to '{next}'.");
    }

    private static OrderDto MapToDto(Order o)
    {
        var addr = o.ShippingAddress;
        var addrSummary = addr != null
            ? $"{addr.FullName}, {addr.AddressLine}, {addr.City}, {addr.Country} ({addr.Phone})"
            : string.Empty;

        return new OrderDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            Status = o.Status,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt,
            TotalAmount = o.TotalAmount,
            CustomerName = $"{o.User?.FirstName} {o.User?.LastName}".Trim(),
            CustomerEmail = o.User?.Email ?? string.Empty,
            ShippingAddressSummary = addrSummary,
            Items = o.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                BookId = i.BookId,
                BookTitle = i.Book?.Title ?? string.Empty,
                CoverImageUrl = i.Book?.CoverImageUrl,
                Quantity = i.Quantity,
                PriceAtPurchase = i.PriceAtPurchase
            }).ToList()
        };
    }
}
