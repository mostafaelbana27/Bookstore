using Bookstore.DTOs.Admin;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminDashboardService _adminService;

    public AdminController(IAdminDashboardService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _adminService.GetAllUsersAsync();
        return Ok(users);
    }

    [HttpPut("users/{userId}/status")]
    public async Task<IActionResult> ToggleUserStatus(string userId, [FromQuery] bool activate)
    {
        var success = await _adminService.ToggleUserStatusAsync(userId, activate);
        if (!success) return NotFound(new { message = "User not found." });
        return Ok(new { message = $"User status updated successfully." });
    }

    [HttpPut("users/{userId}/confirm-email")]
    public async Task<IActionResult> ConfirmEmail(string userId, [FromQuery] bool confirmed = true)
    {
        var success = await _adminService.ConfirmUserEmailAsync(userId, confirmed);
        if (!success) return NotFound(new { message = "User not found." });
        return Ok(new { message = "User email confirmation updated." });
    }

    [HttpPost("users/{userId}/role")]
    public async Task<IActionResult> AssignRole(string userId, [FromBody] AssignRoleDto dto)
    {
        try
        {
            var success = await _adminService.AssignRoleAsync(userId, dto.RoleName);
            if (!success) return NotFound(new { message = "User not found or role assignment failed." });
            return Ok(new { message = $"Role '{dto.RoleName}' assigned successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] int lowStockThreshold = 5)
    {
        var stats = await _adminService.GetDashboardSummaryAsync(fromDate, toDate, lowStockThreshold);
        return Ok(stats);
    }
}
