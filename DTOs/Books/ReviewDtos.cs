namespace Bookstore.DTOs.Books;

public class ReviewDto
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public string UserName { get; set; } = string.Empty;
}

public class CreateReviewDto
{
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; }
}
