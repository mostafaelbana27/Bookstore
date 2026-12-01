using Bookstore.DTOs.Books;

namespace Bookstore.Services.Interfaces;

public interface IPublisherService
{
    Task<IEnumerable<PublisherDto>> GetAllAsync();
    Task<PublisherDto?> GetByIdAsync(int id);
    Task<PublisherDto> CreateAsync(CreatePublisherDto dto);
    Task<PublisherDto?> UpdateAsync(int id, UpdatePublisherDto dto);
    Task<bool> DeleteAsync(int id);
}
