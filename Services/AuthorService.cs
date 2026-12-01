using Bookstore.Data;
using Bookstore.DTOs.Books;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _context;

    public AuthorService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAsync()
    {
        return await _context.Authors
            .AsNoTracking()
            .Select(a => new AuthorDto 
            { 
                Id = a.Id, 
                Name = a.Name, 
                Bio = a.Bio, 
                PhotoUrl = a.PhotoUrl 
            })
            .ToListAsync();
    }

    public async Task<AuthorDto?> GetByIdAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return null;

        return new AuthorDto 
        { 
            Id = author.Id, 
            Name = author.Name, 
            Bio = author.Bio, 
            PhotoUrl = author.PhotoUrl 
        };
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
    {
        var author = new Author 
        { 
            Name = dto.Name, 
            Bio = dto.Bio, 
            PhotoUrl = dto.PhotoUrl 
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return new AuthorDto 
        { 
            Id = author.Id, 
            Name = author.Name, 
            Bio = author.Bio, 
            PhotoUrl = author.PhotoUrl 
        };
    }

    public async Task<AuthorDto?> UpdateAsync(int id, UpdateAuthorDto dto)
    {
        var author = await _context.Authors.FindAsync(id);
        if (author == null) return null;

        author.Name = dto.Name;
        author.Bio = dto.Bio;
        author.PhotoUrl = dto.PhotoUrl;

        await _context.SaveChangesAsync();

        return new AuthorDto 
        { 
            Id = author.Id, 
            Name = author.Name, 
            Bio = author.Bio, 
            PhotoUrl = author.PhotoUrl 
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _context.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
        if (author == null) return false;

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();
        return true;
    }
}
