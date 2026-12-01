using Bookstore.Data;
using Bookstore.DTOs.Cart;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _context;
    private const int MaxQuantityPerItem = 10;

    public CartService(AppDbContext context)
    {
        _context = context;
    }

    private async Task<Cart> GetOrCreateCartEntityAsync(string userId)
    {
        var cart = await _context.Carts
            .Include(c => c.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(c => c.ApplicationUserId == userId);

        if (cart == null)
        {
            cart = new Cart
            {
                ApplicationUserId = userId,
                Items = []
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task<CartDto> GetCartAsync(string userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        return MapToDto(cart);
    }

    public async Task<CartDto> AddItemToCartAsync(string userId, AddToCartDto dto)
    {
        if (dto.Quantity <= 0)
            throw new ArgumentException("Quantity must be at least 1.");

        var book = await _context.Books.FindAsync(dto.BookId)
            ?? throw new KeyNotFoundException("Book not found.");

        if (book.IsDeleted)
            throw new InvalidOperationException("Cannot add a deleted book to cart.");

        if (book.StockQuantity <= 0)
            throw new InvalidOperationException("Book is out of stock.");

        var cart = await GetOrCreateCartEntityAsync(userId);
        var existingItem = cart.Items.FirstOrDefault(i => i.BookId == dto.BookId);

        var requestedTotalQuantity = (existingItem?.Quantity ?? 0) + dto.Quantity;

        if (requestedTotalQuantity > MaxQuantityPerItem)
            throw new InvalidOperationException($"Cannot exceed maximum limit of {MaxQuantityPerItem} copies per item.");

        if (requestedTotalQuantity > book.StockQuantity)
            throw new InvalidOperationException($"Only {book.StockQuantity} copies are available in stock.");

        if (existingItem != null)
        {
            existingItem.Quantity = requestedTotalQuantity;
        }
        else
        {
            cart.Items.Add(new CartItem
            {
                BookId = dto.BookId,
                Quantity = dto.Quantity
            });
        }

        await _context.SaveChangesAsync();
        return MapToDto(cart);
    }

    public async Task<CartDto> UpdateItemQuantityAsync(string userId, int itemId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be at least 1.");

        if (quantity > MaxQuantityPerItem)
            throw new InvalidOperationException($"Cannot exceed maximum limit of {MaxQuantityPerItem} copies per item.");

        var cart = await GetOrCreateCartEntityAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        if (quantity > item.Book.StockQuantity)
            throw new InvalidOperationException($"Only {item.Book.StockQuantity} copies are available in stock.");

        item.Quantity = quantity;
        await _context.SaveChangesAsync();

        return MapToDto(cart);
    }

    public async Task<CartDto> RemoveItemAsync(string userId, int itemId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        var item = cart.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();

        return MapToDto(cart);
    }

    public async Task<bool> ClearCartAsync(string userId)
    {
        var cart = await GetOrCreateCartEntityAsync(userId);
        if (!cart.Items.Any()) return true;

        _context.CartItems.RemoveRange(cart.Items);
        await _context.SaveChangesAsync();
        return true;
    }

    private static CartDto MapToDto(Cart cart)
    {
        return new CartDto
        {
            Id = cart.Id,
            Items = cart.Items.Select(i => new CartItemDto
            {
                Id = i.Id,
                BookId = i.BookId,
                BookTitle = i.Book?.Title ?? string.Empty,
                CoverImageUrl = i.Book?.CoverImageUrl,
                UnitPrice = i.Book?.Price ?? 0,
                Quantity = i.Quantity,
                AvailableStock = i.Book?.StockQuantity ?? 0
            }).ToList()
        };
    }
}
