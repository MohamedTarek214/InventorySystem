using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Repositories;

namespace ProductInventory.BLL.Services;

public class SupplierService : ISupplierService
{
    private const string NameTakenMessage = "A supplier with this name already exists.";

    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SupplierViewModel>> GetAllAsync()
    {
        var rows = await _repository.GetAllWithProductCountAsync();

        return rows.Select(r => new SupplierViewModel
        {
            Id = r.Supplier.Id,
            Name = r.Supplier.Name,
            Phone = r.Supplier.Phone,
            Email = r.Supplier.Email,
            ProductCount = r.ProductCount
        }).ToList();
    }

    public async Task<SupplierFormViewModel?> GetForEditAsync(int id)
    {
        var supplier = await _repository.GetByIdAsync(id);
        if (supplier is null)
        {
            return null;
        }

        return new SupplierFormViewModel
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email
        };
    }

    public async Task<ServiceResult> CreateAsync(SupplierFormViewModel model)
    {
        var name = model.Name.Trim();

        if (await _repository.NameExistsAsync(name))
        {
            return ServiceResult.Invalid(nameof(SupplierFormViewModel.Name), NameTakenMessage);
        }

        await _repository.AddAsync(new Supplier
        {
            Name = name,
            Phone = NormalizeText(model.Phone),
            Email = NormalizeText(model.Email)
        });

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(int id, SupplierFormViewModel model)
    {
        var supplier = await _repository.GetByIdAsync(id);
        if (supplier is null)
        {
            return ServiceResult.NotFound();
        }

        var name = model.Name.Trim();

        if (await _repository.NameExistsAsync(name, excludeId: id))
        {
            return ServiceResult.Invalid(nameof(SupplierFormViewModel.Name), NameTakenMessage);
        }

        supplier.Name = name;
        supplier.Phone = NormalizeText(model.Phone);
        supplier.Email = NormalizeText(model.Email);
        await _repository.UpdateAsync(supplier);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var supplier = await _repository.GetByIdAsync(id);
        if (supplier is null)
        {
            return ServiceResult.NotFound();
        }

        if (await _repository.HasProductsAsync(id))
        {
            return ServiceResult.Invalid(
                string.Empty,
                "This supplier is used by products (including deleted ones), so it cannot be deleted.");
        }

        await _repository.DeleteAsync(supplier);
        return ServiceResult.Ok();
    }

    private static string? NormalizeText(string? text)
        => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
