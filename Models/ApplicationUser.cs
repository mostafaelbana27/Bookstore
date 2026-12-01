using Microsoft.AspNetCore.Identity;

namespace Bookstore.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public bool   IsActive  { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<ShippingAddress> ShippingAddresses { get; set; } = [];
    public Cart?    Cart     { get; set; }
    public Wishlist? Wishlist { get; set; }
    public ICollection<Order>  Orders  { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
