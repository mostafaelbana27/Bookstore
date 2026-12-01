using Bookstore.DTOs.Cart;

namespace Bookstore.Services.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(string userId);
    Task<CartDto> AddItemToCartAsync(string userId, AddToCartDto dto);
    Task<CartDto> UpdateItemQuantityAsync(string userId, int itemId, int quantity);
    Task<CartDto> RemoveItemAsync(string userId, int itemId);
    Task<bool> ClearCartAsync(string userId);
}
