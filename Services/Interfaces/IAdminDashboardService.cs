using Bookstore.DTOs.Admin;

namespace Bookstore.Services.Interfaces;

public interface IAdminDashboardService
{
    Task<IEnumerable<UserAdminDto>> GetAllUsersAsync();
    Task<bool> ToggleUserStatusAsync(string userId, bool activate);
    Task<bool> ConfirmUserEmailAsync(string userId, bool confirmed = true);
    Task<bool> AssignRoleAsync(string userId, string roleName);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(DateTime? fromDate, DateTime? toDate, int lowStockThreshold = 5);
}
