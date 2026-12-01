namespace Bookstore.Models;

public class Book
{
    public int     Id              { get; set; }
    public string  Title           { get; set; } = string.Empty;
    public string  ISBN            { get; set; } = string.Empty;
    public string? Description     { get; set; }
    public decimal Price           { get; set; }
    public DateTime PublicationDate { get; set; }
    public string  Language        { get; set; } = string.Empty;
    public int     PageCount       { get; set; }
    public string? CoverImageUrl   { get; set; }
    public int     StockQuantity   { get; set; }
    public bool    IsDeleted       { get; set; } = false; // Soft Delete

    // Concurrency token
    public byte[]  RowVersion      { get; set; } = [];

    // Foreign Keys
    public int PublisherId { get; set; }
    public Publisher Publisher { get; set; } = null!;

    // Many-to-Many
    public ICollection<Author>   Authors    { get; set; } = [];
    public ICollection<Category> Categories { get; set; } = [];

    // Navigation
    public ICollection<Review>      Reviews      { get; set; } = [];
    public ICollection<CartItem>    CartItems    { get; set; } = [];
    public ICollection<OrderItem>   OrderItems   { get; set; } = [];
    public ICollection<WishlistItem> WishlistItems { get; set; } = [];
}
