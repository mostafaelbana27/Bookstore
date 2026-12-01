namespace Bookstore.Models;

public class Wishlist
{
    public int    Id { get; set; }
    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser User     { get; set; } = null!;

    public ICollection<WishlistItem> Items { get; set; } = [];
}
