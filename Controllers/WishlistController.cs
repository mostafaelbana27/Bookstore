using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class WishlistController : ControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: api/wishlist
    [HttpGet]
    public async Task<IActionResult> GetWishlist()
    {
        var wishlist = await _wishlistService.GetWishlistAsync(CurrentUserId);
        return Ok(wishlist);
    }

    // POST: api/wishlist/books/{bookId}
    [HttpPost("books/{bookId:int}")]
    public async Task<IActionResult> AddToWishlist(int bookId)
    {
        try
        {
            var wishlist = await _wishlistService.AddItemAsync(CurrentUserId, bookId);
            return Ok(wishlist);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // DELETE: api/wishlist/books/{bookId}
    [HttpDelete("books/{bookId:int}")]
    public async Task<IActionResult> RemoveFromWishlist(int bookId)
    {
        var wishlist = await _wishlistService.RemoveItemAsync(CurrentUserId, bookId);
        return Ok(wishlist);
    }

    // POST: api/wishlist/books/{bookId}/move-to-cart
    [HttpPost("books/{bookId:int}/move-to-cart")]
    public async Task<IActionResult> MoveToCart(int bookId)
    {
        try
        {
            await _wishlistService.MoveToCartAsync(CurrentUserId, bookId);
            return Ok(new { message = "Book moved to cart successfully." });
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or ArgumentException)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
