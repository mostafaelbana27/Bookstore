using Bookstore.DTOs.Users;

namespace Bookstore.Services.Interfaces;

public interface IUserProfileService
{
    Task<UserProfileDto> GetProfileAsync(string userId);
    Task<UserProfileDto> UpdateProfileAsync(string userId, UpdateUserProfileDto dto);
    Task<IEnumerable<ShippingAddressDto>> GetShippingAddressesAsync(string userId);
    Task<ShippingAddressDto> AddShippingAddressAsync(string userId, CreateShippingAddressDto dto);
    Task<ShippingAddressDto?> UpdateShippingAddressAsync(string userId, int addressId, CreateShippingAddressDto dto);
    Task<bool> DeleteShippingAddressAsync(string userId, int addressId);
}
