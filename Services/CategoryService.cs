using Bookstore.Data;
using Bookstore.DTOs.Books;
using Bookstore.Models;
using Bookstore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .Select(c => new CategoryDto 
            { 
                Id = c.Id, 
                Name = c.Name, 
                Description = c.Description 
            })
            .ToListAsync();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat == null) return null;

        return new CategoryDto 
        { 
            Id = cat.Id, 
            Name = cat.Name, 
            Description = cat.Description 
        };
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var cat = new Category 
        { 
            Name = dto.Name, 
            Description = dto.Description 
        };

        _context.Categories.Add(cat);
        await _context.SaveChangesAsync();

        return new CategoryDto 
        { 
            Id = cat.Id, 
            Name = cat.Name, 
            Description = cat.Description 
        };
    }

    public async Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat == null) return null;

        cat.Name = dto.Name;
        cat.Description = dto.Description;

        await _context.SaveChangesAsync();

        return new CategoryDto 
        { 
            Id = cat.Id, 
            Name = cat.Name, 
            Description = cat.Description 
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cat = await _context.Categories.Include(c => c.Books).FirstOrDefaultAsync(c => c.Id == id);
        if (cat == null) return false;

        _context.Categories.Remove(cat);
        await _context.SaveChangesAsync();
        return true;
    }
}
