using Bookstore.DTOs.Users;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookstore.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserProfileService _profileService;

    public UsersController(IUserProfileService profileService)
    {
        _profileService = profileService;
    }

    private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // GET: api/users/profile
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var profile = await _profileService.GetProfileAsync(CurrentUserId);
        return Ok(profile);
    }

    // PUT: api/users/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileDto dto)
    {
        var updated = await _profileService.UpdateProfileAsync(CurrentUserId, dto);
        return Ok(updated);
    }

    // GET: api/users/addresses
    [HttpGet("addresses")]
    public async Task<IActionResult> GetAddresses()
    {
        var addresses = await _profileService.GetShippingAddressesAsync(CurrentUserId);
        return Ok(addresses);
    }

    // POST: api/users/addresses
    [HttpPost("addresses")]
    public async Task<IActionResult> AddAddress([FromBody] CreateShippingAddressDto dto)
    {
        var address = await _profileService.AddShippingAddressAsync(CurrentUserId, dto);
        return Ok(address);
    }

    // PUT: api/users/addresses/{id}
    [HttpPut("addresses/{id:int}")]
    public async Task<IActionResult> UpdateAddress(int id, [FromBody] CreateShippingAddressDto dto)
    {
        var updated = await _profileService.UpdateShippingAddressAsync(CurrentUserId, id, dto);
        if (updated == null) return NotFound(new { message = "Address not found." });
        return Ok(updated);
    }

    // DELETE: api/users/addresses/{id}
    [HttpDelete("addresses/{id:int}")]
    public async Task<IActionResult> DeleteAddress(int id)
    {
        var success = await _profileService.DeleteShippingAddressAsync(CurrentUserId, id);
        if (!success) return NotFound(new { message = "Address not found." });
        return NoContent();
    }
}
