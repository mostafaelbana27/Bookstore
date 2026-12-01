using Bookstore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book>            Books            { get; set; }
    public DbSet<Author>          Authors          { get; set; }
    public DbSet<Category>        Categories       { get; set; }
    public DbSet<Publisher>       Publishers       { get; set; }
    public DbSet<Review>          Reviews          { get; set; }
    public DbSet<ShippingAddress> ShippingAddresses { get; set; }
    public DbSet<Cart>            Carts            { get; set; }
    public DbSet<CartItem>        CartItems        { get; set; }
    public DbSet<Order>           Orders           { get; set; }
    public DbSet<OrderItem>       OrderItems       { get; set; }
    public DbSet<Wishlist>        Wishlists        { get; set; }
    public DbSet<WishlistItem>    WishlistItems    { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all entity configurations from this assembly
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
