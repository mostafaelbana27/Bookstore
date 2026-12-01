namespace Bookstore.DTOs.Auth;

public class AuthResponseDto
{
    public string Token     { get; set; } = string.Empty;
    public string Email     { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public IList<string> Roles { get; set; } = [];
    public DateTime ExpiresAt { get; set; }
}
