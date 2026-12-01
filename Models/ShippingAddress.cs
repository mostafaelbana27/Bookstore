namespace Bookstore.Models;

public class ShippingAddress
{
    public int    Id          { get; set; }
    public string FullName    { get; set; } = string.Empty;
    public string Phone       { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string City        { get; set; } = string.Empty;
    public string Country     { get; set; } = string.Empty;
    public string PostalCode  { get; set; } = string.Empty;
    public bool   IsDefault   { get; set; } = false;

    public string ApplicationUserId { get; set; } = string.Empty;
    public ApplicationUser User     { get; set; } = null!;
}
