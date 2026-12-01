using Bookstore.DTOs.Books;
using Bookstore.DTOs.Common;
using Microsoft.AspNetCore.Http;

namespace Bookstore.Services.Interfaces;

public interface IBookService
{
    Task<PagedResult<BookListDto>> GetBooksAsync(BookFilterQuery query);
    Task<BookDetailsDto?> GetBookByIdAsync(int id);
    Task<BookDetailsDto> CreateBookAsync(CreateBookDto dto);
    Task<BookDetailsDto?> UpdateBookAsync(int id, UpdateBookDto dto);
    Task<bool> SoftDeleteBookAsync(int id);
    Task<string> UploadCoverImageAsync(int id, IFormFile file);
    Task<ReviewDto> AddReviewAsync(int bookId, string userId, CreateReviewDto dto);
}
