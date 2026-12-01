using Bookstore.Models.Enums;

namespace Bookstore.Models;

public class Order
{
    public int         Id          { get; set; }
    public string      OrderNumber { get; set; } = string.Empty; // ORD-20261115-0001
    public OrderStatus Status      { get; set; } = OrderStatus.Pending;
    public DateTime    CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime?   UpdatedAt   { get; set; }
    public decimal     TotalAmount { get; set; }

    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser User     { get; set; } = null!;

    public int             ShippingAddressId { get; set; }
    public ShippingAddress ShippingAddress   { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = [];
}
