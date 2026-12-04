using ProductInventory.BLL.Common;
using ProductInventory.BLL.ViewModels;
using ProductInventory.DAL.Entities;
using ProductInventory.DAL.Repositories;

namespace ProductInventory.BLL.Services;

public class CategoryService : ICategoryService
{
    private const string NameTakenMessage = "A category with this name already exists.";

    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CategoryViewModel>> GetAllAsync()
    {
        var rows = await _repository.GetAllWithProductCountAsync();

        return rows.Select(r => new CategoryViewModel
        {
            Id = r.Category.Id,
            Name = r.Category.Name,
            RequiresExpiryDate = r.Category.RequiresExpiryDate,
            ProductCount = r.ProductCount
        }).ToList();
    }

    public async Task<CategoryFormViewModel?> GetForEditAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category is null)
        {
            return null;
        }

        return new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            RequiresExpiryDate = category.RequiresExpiryDate
        };
    }

    public async Task<ServiceResult> CreateAsync(CategoryFormViewModel model)
    {
        var name = model.Name.Trim();

        if (await _repository.NameExistsAsync(name))
        {
            return ServiceResult.Invalid(nameof(CategoryFormViewModel.Name), NameTakenMessage);
        }

        await _repository.AddAsync(new Category
        {
            Name = name,
            RequiresExpiryDate = model.RequiresExpiryDate
        });

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(int id, CategoryFormViewModel model)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult.NotFound();
        }

        var name = model.Name.Trim();

        if (await _repository.NameExistsAsync(name, excludeId: id))
        {
            return ServiceResult.Invalid(nameof(CategoryFormViewModel.Name), NameTakenMessage);
        }

        category.Name = name;
        category.RequiresExpiryDate = model.RequiresExpiryDate;
        await _repository.UpdateAsync(category);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category is null)
        {
            return ServiceResult.NotFound();
        }

        if (await _repository.HasProductsAsync(id))
        {
            return ServiceResult.Invalid(
                string.Empty,
                "This category is used by products (including deleted ones), so it cannot be deleted. Rename it instead.");
        }

        await _repository.DeleteAsync(category);
        return ServiceResult.Ok();
    }
}
