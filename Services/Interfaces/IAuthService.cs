using Bookstore.DTOs.Auth;
using Bookstore.Models;

namespace Bookstore.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task ChangePasswordAsync(string userId, ChangePasswordDto dto);
}
