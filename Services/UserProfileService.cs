using Bookstore.Data;
using Bookstore.DTOs.Users;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class UserProfileService : IUserProfileService
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserProfileService(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<UserProfileDto> GetProfileAsync(string userId)
    {
        var user = await _context.Users
            .Include(u => u.ShippingAddresses)
            .FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new KeyNotFoundException("User not found.");

        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            ShippingAddresses = user.ShippingAddresses.Select(MapAddressDto).ToList()
        };
    }

    public async Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateUserProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;

        await _userManager.UpdateAsync(user);
        return await GetProfileAsync(userId);
    }

    public async Task<IEnumerable<ShippingAddressDto>> GetShippingAddressesAsync(string userId)
    {
        return await _context.ShippingAddresses
            .AsNoTracking()
            .Where(a => a.ApplicationUserId == userId)
            .Select(a => MapAddressDto(a))
            .ToListAsync();
    }

    public async Task<ShippingAddressDto> AddShippingAddressAsync(string userId, CreateShippingAddressDto dto)
    {
        if (dto.IsDefault)
        {
            var defaults = await _context.ShippingAddresses
                .Where(a => a.ApplicationUserId == userId && a.IsDefault)
                .ToListAsync();
            foreach (var d in defaults) d.IsDefault = false;
        }

        var address = new ShippingAddress
        {
            ApplicationUserId = userId,
            FullName = dto.FullName,
            Phone = dto.Phone,
            AddressLine = dto.AddressLine,
            City = dto.City,
            Country = dto.Country,
            PostalCode = dto.PostalCode,
            IsDefault = dto.IsDefault
        };

        _context.ShippingAddresses.Add(address);
        await _context.SaveChangesAsync();

        return MapAddressDto(address);
    }

    public async Task<ShippingAddressDto?> UpdateShippingAddressAsync(string userId, int addressId, CreateShippingAddressDto dto)
    {
        var address = await _context.ShippingAddresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.ApplicationUserId == userId);

        if (address == null) return null;

        if (dto.IsDefault)
        {
            var defaults = await _context.ShippingAddresses
                .Where(a => a.ApplicationUserId == userId && a.IsDefault && a.Id != addressId)
                .ToListAsync();
            foreach (var d in defaults) d.IsDefault = false;
        }

        address.FullName = dto.FullName;
        address.Phone = dto.Phone;
        address.AddressLine = dto.AddressLine;
        address.City = dto.City;
        address.Country = dto.Country;
        address.PostalCode = dto.PostalCode;
        address.IsDefault = dto.IsDefault;

        await _context.SaveChangesAsync();
        return MapAddressDto(address);
    }

    public async Task<bool> DeleteShippingAddressAsync(string userId, int addressId)
    {
        var address = await _context.ShippingAddresses
            .FirstOrDefaultAsync(a => a.Id == addressId && a.ApplicationUserId == userId);

        if (address == null) return false;

        _context.ShippingAddresses.Remove(address);
        await _context.SaveChangesAsync();
        return true;
    }

    private static ShippingAddressDto MapAddressDto(ShippingAddress a) => new()
    {
        Id = a.Id,
        FullName = a.FullName,
        Phone = a.Phone,
        AddressLine = a.AddressLine,
        City = a.City,
        Country = a.Country,
        PostalCode = a.PostalCode,
        IsDefault = a.IsDefault
    };
}
