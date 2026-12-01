namespace Bookstore.DTOs.Books;

public class AuthorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
}

public class CreateAuthorDto
{
    public string Name { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? PhotoUrl { get; set; }
}

public class UpdateAuthorDto : CreateAuthorDto
{
}
