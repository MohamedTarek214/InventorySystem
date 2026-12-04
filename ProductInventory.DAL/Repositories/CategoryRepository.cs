using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<(Category Category, int ProductCount)>> GetAllWithProductCountAsync()
    {
        var rows = await _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new { Category = c, Count = c.Products.Count(p => p.IsActive) })
            .ToListAsync();

        return rows
            .Select(r => (Category: r.Category, ProductCount: r.Count))
            .ToList();
    }

    public Task<Category?> GetByIdAsync(int id)
    {
        return _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        return _context.Categories.AnyAsync(c =>
            c.Name == name && (excludeId == null || c.Id != excludeId));
    }

    public Task<bool> HasProductsAsync(int id)
    {
        return _context.Products.AnyAsync(p => p.CategoryId == id);
    }

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }
}
