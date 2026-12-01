using Bookstore.Data;
using Bookstore.DTOs.Admin;
using Bookstore.Models;
using Bookstore.Models.Enums;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class AdminDashboardService : IAdminDashboardService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminDashboardService(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IEnumerable<UserAdminDto>> GetAllUsersAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var result = new List<UserAdminDto>();

        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserAdminDto
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName,
                IsActive = u.IsActive,
                EmailConfirmed = u.EmailConfirmed,
                CreatedAt = u.CreatedAt,
                Roles = roles.ToList()
            });
        }

        return result;
    }

    public async Task<bool> ToggleUserStatusAsync(string userId, bool activate)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        user.IsActive = activate;
        await _userManager.UpdateAsync(user);
        return true;
    }

    public async Task<bool> ConfirmUserEmailAsync(string userId, bool confirmed = true)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        user.EmailConfirmed = confirmed;
        await _userManager.UpdateAsync(user);
        return true;
    }

    public async Task<bool> AssignRoleAsync(string userId, string roleName)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        if (!await _roleManager.RoleExistsAsync(roleName))
            throw new ArgumentException($"Role '{roleName}' does not exist.");

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        var result = await _userManager.AddToRoleAsync(user, roleName);

        return result.Succeeded;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(DateTime? fromDate, DateTime? toDate, int lowStockThreshold = 5)
    {
        var orderQuery = _context.Orders.AsNoTracking().AsQueryable();

        if (fromDate.HasValue)
            orderQuery = orderQuery.Where(o => o.CreatedAt >= fromDate.Value);
        if (toDate.HasValue)
            orderQuery = orderQuery.Where(o => o.CreatedAt <= toDate.Value);

        var paidOrders = orderQuery.Where(o => o.Status != OrderStatus.Cancelled && o.Status != OrderStatus.Refunded);
        var totalSales = await paidOrders.SumAsync(o => (decimal?)o.TotalAmount) ?? 0m;
        var totalOrders = await orderQuery.CountAsync();

        var statusGroups = await orderQuery
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
            .ToListAsync();

        var ordersCountByStatus = statusGroups.ToDictionary(g => g.Status, g => g.Count);

        var topSelling = await _context.OrderItems
            .Include(oi => oi.Order)
            .Include(oi => oi.Book)
            .Where(oi => oi.Order.Status != OrderStatus.Cancelled && oi.Order.Status != OrderStatus.Refunded)
            .GroupBy(oi => new { oi.BookId, oi.Book.Title })
            .Select(g => new TopSellingBookDto
            {
                BookId = g.Key.BookId,
                Title = g.Key.Title,
                UnitsSold = g.Sum(oi => oi.Quantity),
                TotalRevenue = g.Sum(oi => oi.Quantity * oi.PriceAtPurchase)
            })
            .OrderByDescending(b => b.UnitsSold)
            .Take(5)
            .ToListAsync();

        var lowStock = await _context.Books
            .Where(b => b.StockQuantity <= lowStockThreshold && !b.IsDeleted)
            .Select(b => new LowStockBookDto
            {
                BookId = b.Id,
                Title = b.Title,
                StockQuantity = b.StockQuantity,
                Price = b.Price
            })
            .OrderBy(b => b.StockQuantity)
            .ToListAsync();

        return new DashboardSummaryDto
        {
            TotalSales = totalSales,
            TotalOrders = totalOrders,
            OrdersCountByStatus = ordersCountByStatus,
            TopSellingBooks = topSelling,
            LowStockBooks = lowStock
        };
    }
}
