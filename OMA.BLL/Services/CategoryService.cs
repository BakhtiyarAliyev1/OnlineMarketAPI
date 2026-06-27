using Microsoft.EntityFrameworkCore;
using OMA.BLL.Abstract;
using OMA.BLL.DTOs;
using OMA.DAL.Context;
using OMA.DAL.Entities;

namespace OMA.BLL.Services;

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
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count(p => p.IsActive)
            }).ToListAsync();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var c = await _context.Categories.Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);
        if (c == null) return null;
        return new CategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            ProductCount = c.Products.Count(p => p.IsActive)
        };
    }

    public async Task<CategoryDto> CreateAsync(string name, string? description)
    {
        var cat = new Category { Name = name, Description = description };
        _context.Categories.Add(cat);
        await _context.SaveChangesAsync();
        return new CategoryDto { Id = cat.Id, Name = cat.Name, Description = cat.Description };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat == null) return false;
        _context.Categories.Remove(cat);
        await _context.SaveChangesAsync();
        return true;
    }
}
