using Bookstore.Data;
using Bookstore.DTOs.Books;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class PublisherService : IPublisherService
{
    private readonly AppDbContext _context;

    public PublisherService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PublisherDto>> GetAllAsync()
    {
        return await _context.Publishers
            .AsNoTracking()
            .Select(p => new PublisherDto 
            { 
                Id = p.Id, 
                Name = p.Name, 
                Website = p.Website 
            })
            .ToListAsync();
    }

    public async Task<PublisherDto?> GetByIdAsync(int id)
    {
        var pub = await _context.Publishers.FindAsync(id);
        if (pub == null) return null;

        return new PublisherDto 
        { 
            Id = pub.Id, 
            Name = pub.Name, 
            Website = pub.Website 
        };
    }

    public async Task<PublisherDto> CreateAsync(CreatePublisherDto dto)
    {
        var pub = new Publisher 
        { 
            Name = dto.Name, 
            Website = dto.Website 
        };

        _context.Publishers.Add(pub);
        await _context.SaveChangesAsync();

        return new PublisherDto 
        { 
            Id = pub.Id, 
            Name = pub.Name, 
            Website = pub.Website 
        };
    }

    public async Task<PublisherDto?> UpdateAsync(int id, UpdatePublisherDto dto)
    {
        var pub = await _context.Publishers.FindAsync(id);
        if (pub == null) return null;

        pub.Name = dto.Name;
        pub.Website = dto.Website;

        await _context.SaveChangesAsync();

        return new PublisherDto 
        { 
            Id = pub.Id, 
            Name = pub.Name, 
            Website = pub.Website 
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pub = await _context.Publishers.Include(p => p.Books).FirstOrDefaultAsync(p => p.Id == id);
        if (pub == null) return false;

        _context.Publishers.Remove(pub);
        await _context.SaveChangesAsync();
        return true;
    }
}
