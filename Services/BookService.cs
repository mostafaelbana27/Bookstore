using Bookstore.Data;
using Bookstore.DTOs.Books;
using Bookstore.DTOs.Common;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public BookService(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<PagedResult<BookListDto>> GetBooksAsync(BookFilterQuery query)
    {
        var dbQuery = _context.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .Include(b => b.Reviews)
            .AsQueryable();

        // 1. Search (Title, Author name, ISBN)
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            dbQuery = dbQuery.Where(b =>
                b.Title.ToLower().Contains(search) ||
                b.ISBN.ToLower().Contains(search) ||
                b.Authors.Any(a => a.Name.ToLower().Contains(search)));
        }

        // 2. Filter by Category
        if (query.CategoryId.HasValue)
        {
            dbQuery = dbQuery.Where(b => b.Categories.Any(c => c.Id == query.CategoryId.Value));
        }

        // 3. Filter by Author
        if (query.AuthorId.HasValue)
        {
            dbQuery = dbQuery.Where(b => b.Authors.Any(a => a.Id == query.AuthorId.Value));
        }

        // 4. Filter by Price Range
        if (query.MinPrice.HasValue)
        {
            dbQuery = dbQuery.Where(b => b.Price >= query.MinPrice.Value);
        }
        if (query.MaxPrice.HasValue)
        {
            dbQuery = dbQuery.Where(b => b.Price <= query.MaxPrice.Value);
        }

        // 5. Filter by Language
        if (!string.IsNullOrWhiteSpace(query.Language))
        {
            dbQuery = dbQuery.Where(b => b.Language.ToLower() == query.Language.Trim().ToLower());
        }

        // 6. In-Stock Only
        if (query.InStockOnly == true)
        {
            dbQuery = dbQuery.Where(b => b.StockQuantity > 0);
        }

        // 7. Sorting
        dbQuery = query.SortBy?.ToLower() switch
        {
            "price_asc" or "price" => dbQuery.OrderBy(b => b.Price),
            "price_desc" => dbQuery.OrderByDescending(b => b.Price),
            "title" => dbQuery.OrderBy(b => b.Title),
            "publicationdate" => dbQuery.OrderBy(b => b.PublicationDate),
            "rating" => dbQuery.OrderByDescending(b => b.Reviews.Any() ? b.Reviews.Average(r => r.Rating) : 0),
            "newest" => dbQuery.OrderByDescending(b => b.PublicationDate),
            _ => dbQuery.OrderByDescending(b => b.Id)
        };

        var totalCount = await dbQuery.CountAsync();
        var page = query.Page <= 0 ? 1 : query.Page;
        var pageSize = query.PageSize <= 0 ? 10 : query.PageSize;

        var items = await dbQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookListDto
            {
                Id = b.Id,
                Title = b.Title,
                ISBN = b.ISBN,
                Price = b.Price,
                PublicationDate = b.PublicationDate,
                Language = b.Language,
                PageCount = b.PageCount,
                CoverImageUrl = b.CoverImageUrl,
                StockQuantity = b.StockQuantity,
                PublisherName = b.Publisher != null ? b.Publisher.Name : string.Empty,
                Authors = b.Authors.Select(a => a.Name).ToList(),
                Categories = b.Categories.Select(c => c.Name).ToList(),
                AverageRating = b.Reviews.Any() ? Math.Round(b.Reviews.Average(r => r.Rating), 1) : 0,
                ReviewCount = b.Reviews.Count
            })
            .ToListAsync();

        return new PagedResult<BookListDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<BookDetailsDto?> GetBookByIdAsync(int id)
    {
        var book = await _context.Books
            .AsNoTracking()
            .Include(b => b.Publisher)
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .Include(b => b.Reviews).ThenInclude(r => r.User)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return null;

        return new BookDetailsDto
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN,
            Description = book.Description,
            Price = book.Price,
            PublicationDate = book.PublicationDate,
            Language = book.Language,
            PageCount = book.PageCount,
            CoverImageUrl = book.CoverImageUrl,
            StockQuantity = book.StockQuantity,
            PublisherName = book.Publisher?.Name ?? string.Empty,
            Authors = book.Authors.Select(a => a.Name).ToList(),
            Categories = book.Categories.Select(c => c.Name).ToList(),
            AverageRating = book.Reviews.Any() ? Math.Round(book.Reviews.Average(r => r.Rating), 1) : 0,
            ReviewCount = book.Reviews.Count,
            Publisher = book.Publisher == null ? new PublisherDto() : new PublisherDto
            {
                Id = book.Publisher.Id,
                Name = book.Publisher.Name,
                Website = book.Publisher.Website
            },
            AuthorDetails = book.Authors.Select(a => new AuthorDto
            {
                Id = a.Id,
                Name = a.Name,
                Bio = a.Bio,
                PhotoUrl = a.PhotoUrl
            }).ToList(),
            CategoryDetails = book.Categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description
            }).ToList(),
            Reviews = book.Reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt,
                UserName = $"{r.User?.FirstName} {r.User?.LastName}".Trim()
            }).ToList()
        };
    }

    public async Task<BookDetailsDto> CreateBookAsync(CreateBookDto dto)
    {
        // Unique ISBN check
        if (await _context.Books.AnyAsync(b => b.ISBN == dto.ISBN))
            throw new InvalidOperationException($"A book with ISBN '{dto.ISBN}' already exists.");

        var authors = await _context.Authors.Where(a => dto.AuthorIds.Contains(a.Id)).ToListAsync();
        var categories = await _context.Categories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();

        var book = new Book
        {
            Title = dto.Title,
            ISBN = dto.ISBN,
            Description = dto.Description,
            Price = dto.Price,
            PublicationDate = dto.PublicationDate,
            Language = dto.Language,
            PageCount = dto.PageCount,
            StockQuantity = dto.StockQuantity,
            PublisherId = dto.PublisherId,
            Authors = authors,
            Categories = categories
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return (await GetBookByIdAsync(book.Id))!;
    }

    public async Task<BookDetailsDto?> UpdateBookAsync(int id, UpdateBookDto dto)
    {
        var book = await _context.Books
            .Include(b => b.Authors)
            .Include(b => b.Categories)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null) return null;

        // Check if updating ISBN conflicts with another book
        if (await _context.Books.AnyAsync(b => b.ISBN == dto.ISBN && b.Id != id))
            throw new InvalidOperationException($"A book with ISBN '{dto.ISBN}' already exists.");

        book.Title = dto.Title;
        book.ISBN = dto.ISBN;
        book.Description = dto.Description;
        book.Price = dto.Price;
        book.PublicationDate = dto.PublicationDate;
        book.Language = dto.Language;
        book.PageCount = dto.PageCount;
        book.StockQuantity = dto.StockQuantity;
        book.PublisherId = dto.PublisherId;

        // Update authors & categories
        book.Authors = await _context.Authors.Where(a => dto.AuthorIds.Contains(a.Id)).ToListAsync();
        book.Categories = await _context.Categories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();

        await _context.SaveChangesAsync();
        return await GetBookByIdAsync(id);
    }

    public async Task<bool> SoftDeleteBookAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null) return false;

        book.IsDeleted = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string> UploadCoverImageAsync(int id, IFormFile file)
    {
        var book = await _context.Books.FindAsync(id)
            ?? throw new KeyNotFoundException("Book not found.");

        if (file == null || file.Length == 0)
            throw new ArgumentException("Invalid file.");

        // Size limit 5MB
        if (file.Length > 5 * 1024 * 1024)
            throw new ArgumentException("File size exceeds 5MB.");

        // Validate extension
        var ext = Path.GetExtension(file.FileName).ToLower();
        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowedExts.Contains(ext))
            throw new ArgumentException("Invalid file type. Allowed: .jpg, .jpeg, .png, .webp");

        var uploadDir = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads", "covers");
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadDir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var relativeUrl = $"/uploads/covers/{fileName}";
        book.CoverImageUrl = relativeUrl;
        await _context.SaveChangesAsync();

        return relativeUrl;
    }

    public async Task<ReviewDto> AddReviewAsync(int bookId, string userId, CreateReviewDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        var book = await _context.Books.FindAsync(bookId)
            ?? throw new KeyNotFoundException("Book not found.");

        var user = await _context.Users.FindAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        var review = new Review
        {
            BookId = bookId,
            ApplicationUserId = userId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return new ReviewDto
        {
            Id = review.Id,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt,
            UserName = $"{user.FirstName} {user.LastName}".Trim()
        };
    }
}
