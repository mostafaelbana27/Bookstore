using Bookstore.DTOs.Wishlist;

namespace Bookstore.Services.Interfaces;

public interface IWishlistService
{
    Task<WishlistDto> GetWishlistAsync(string userId);
    Task<WishlistDto> AddItemAsync(string userId, int bookId);
    Task<WishlistDto> RemoveItemAsync(string userId, int bookId);
    Task<bool> MoveToCartAsync(string userId, int bookId);
}
