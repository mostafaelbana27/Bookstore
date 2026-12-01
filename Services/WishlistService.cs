using Bookstore.Data;
using Bookstore.DTOs.Cart;
using Bookstore.DTOs.Wishlist;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class WishlistService : IWishlistService
{
    private readonly AppDbContext _context;
    private readonly ICartService _cartService;

    public WishlistService(AppDbContext context, ICartService cartService)
    {
        _context = context;
        _cartService = cartService;
    }

    private async Task<Wishlist> GetOrCreateWishlistEntityAsync(string userId)
    {
        var wishlist = await _context.Wishlists
            .Include(w => w.Items)
                .ThenInclude(i => i.Book)
            .FirstOrDefaultAsync(w => w.ApplicationUserId == userId);

        if (wishlist == null)
        {
            wishlist = new Wishlist
            {
                ApplicationUserId = userId,
                Items = []
            };
            _context.Wishlists.Add(wishlist);
            await _context.SaveChangesAsync();
        }

        return wishlist;
    }

    public async Task<WishlistDto> GetWishlistAsync(string userId)
    {
        var wishlist = await GetOrCreateWishlistEntityAsync(userId);
        return MapToDto(wishlist);
    }

    public async Task<WishlistDto> AddItemAsync(string userId, int bookId)
    {
        var book = await _context.Books.FindAsync(bookId)
            ?? throw new KeyNotFoundException("Book not found.");

        if (book.IsDeleted)
            throw new InvalidOperationException("Cannot add a deleted book to wishlist.");

        var wishlist = await GetOrCreateWishlistEntityAsync(userId);
        if (!wishlist.Items.Any(i => i.BookId == bookId))
        {
            wishlist.Items.Add(new WishlistItem
            {
                BookId = bookId
            });
            await _context.SaveChangesAsync();
        }

        return MapToDto(wishlist);
    }

    public async Task<WishlistDto> RemoveItemAsync(string userId, int bookId)
    {
        var wishlist = await GetOrCreateWishlistEntityAsync(userId);
        var item = wishlist.Items.FirstOrDefault(i => i.BookId == bookId);

        if (item != null)
        {
            _context.WishlistItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return MapToDto(wishlist);
    }

    public async Task<bool> MoveToCartAsync(string userId, int bookId)
    {
        var wishlist = await GetOrCreateWishlistEntityAsync(userId);
        var item = wishlist.Items.FirstOrDefault(i => i.BookId == bookId);

        if (item == null)
            throw new KeyNotFoundException("Book is not in your wishlist.");

        // Add to cart
        await _cartService.AddItemToCartAsync(userId, new AddToCartDto
        {
            BookId = bookId,
            Quantity = 1
        });

        // Remove from wishlist
        _context.WishlistItems.Remove(item);
        await _context.SaveChangesAsync();

        return true;
    }

    private static WishlistDto MapToDto(Wishlist wishlist)
    {
        return new WishlistDto
        {
            Id = wishlist.Id,
            Items = wishlist.Items.Select(i => new WishlistItemDto
            {
                Id = i.Id,
                BookId = i.BookId,
                BookTitle = i.Book?.Title ?? string.Empty,
                Price = i.Book?.Price ?? 0,
                CoverImageUrl = i.Book?.CoverImageUrl,
                StockQuantity = i.Book?.StockQuantity ?? 0
            }).ToList()
        };
    }
}
