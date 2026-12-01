namespace Bookstore.DTOs.Books;

public class PublisherDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
}

public class CreatePublisherDto
{
    public string Name { get; set; } = string.Empty;
    public string? Website { get; set; }
}

public class UpdatePublisherDto : CreatePublisherDto
{
}
