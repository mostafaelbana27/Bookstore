namespace Bookstore.Models;

public class OrderItem
{
    public int     Id           { get; set; }
    public int     Quantity     { get; set; }
    public decimal PriceAtPurchase { get; set; } // Frozen price

    public int   OrderId { get; set; }
    public Order Order   { get; set; } = null!;

    public int  BookId { get; set; }
    public Book Book   { get; set; } = null!;
}
