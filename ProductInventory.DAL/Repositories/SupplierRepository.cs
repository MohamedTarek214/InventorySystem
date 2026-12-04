using Microsoft.EntityFrameworkCore;
using ProductInventory.DAL.Data;
using ProductInventory.DAL.Entities;

namespace ProductInventory.DAL.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Supplier>> GetAllAsync()
    {
        return await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<(Supplier Supplier, int ProductCount)>> GetAllWithProductCountAsync()
    {
        var rows = await _context.Suppliers
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new { Supplier = s, Count = s.Products.Count(p => p.IsActive) })
            .ToListAsync();

        return rows
            .Select(r => (Supplier: r.Supplier, ProductCount: r.Count))
            .ToList();
    }

    public Task<Supplier?> GetByIdAsync(int id)
    {
        return _context.Suppliers.FirstOrDefaultAsync(s => s.Id == id);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        return _context.Suppliers.AnyAsync(s =>
            s.Name == name && (excludeId == null || s.Id != excludeId));
    }

    public Task<bool> HasProductsAsync(int id)
    {
        return _context.Products.AnyAsync(p => p.SupplierId == id);
    }

    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Supplier supplier)
    {
        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }
}
