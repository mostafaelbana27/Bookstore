namespace Bookstore.Models;

public class Cart
{
    public int    Id     { get; set; }
    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser User     { get; set; } = null!;

    public ICollection<CartItem> Items { get; set; } = [];
}
