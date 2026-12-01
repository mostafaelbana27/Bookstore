namespace Bookstore.DTOs.Books;

public class BookListDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime PublicationDate { get; set; }
    public string Language { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public string? CoverImageUrl { get; set; }
    public int StockQuantity { get; set; }
    public string PublisherName { get; set; } = string.Empty;
    public List<string> Authors { get; set; } = [];
    public List<string> Categories { get; set; } = [];
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public class BookDetailsDto : BookListDto
{
    public string? Description { get; set; }
    public PublisherDto Publisher { get; set; } = null!;
    public List<AuthorDto> AuthorDetails { get; set; } = [];
    public List<CategoryDto> CategoryDetails { get; set; } = [];
    public List<ReviewDto> Reviews { get; set; } = [];
}

public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public DateTime PublicationDate { get; set; }
    public string Language { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public int StockQuantity { get; set; }
    public int PublisherId { get; set; }
    public List<int> AuthorIds { get; set; } = [];
    public List<int> CategoryIds { get; set; } = [];
}

public class UpdateBookDto : CreateBookDto
{
}

public class BookFilterQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Language { get; set; }
    public bool? InStockOnly { get; set; }
    public string? SortBy { get; set; } // price_asc, price_desc, title, publicationDate, rating, newest
}
