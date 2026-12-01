using Bookstore.Models.Enums;

namespace Bookstore.DTOs.Admin;

public class UserAdminDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool EmailConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<string> Roles { get; set; } = [];
}

public class AssignRoleDto
{
    public string RoleName { get; set; } = string.Empty;
}

public class DashboardSummaryDto
{
    public decimal TotalSales { get; set; }
    public int TotalOrders { get; set; }
    public Dictionary<string, int> OrdersCountByStatus { get; set; } = [];
    public List<TopSellingBookDto> TopSellingBooks { get; set; } = [];
    public List<LowStockBookDto> LowStockBooks { get; set; } = [];
}

public class TopSellingBookDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int UnitsSold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class LowStockBookDto
{
    public int BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public decimal Price { get; set; }
}
