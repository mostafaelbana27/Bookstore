using Bookstore.Models;
using System.Security.Claims;

namespace Bookstore.Services.Interfaces;

public interface IJwtService
{
    string GenerateToken(ApplicationUser user, IList<string> roles);
}
