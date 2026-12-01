using Mapster;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;

namespace ShopOrder.BLL.Services;

public class CategoryServices : ICategoryServices
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryServices(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return categories.Select(c => c.Adapt<CategoryDto>()).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null) return null;
        return category.Adapt<CategoryDto>();
    }

    public async Task<int> CreateAsync(CreateCategoryRequest request)
    {
        if (request.Name is null) throw new InvalidOperationException("Category name cannot be null.");
        
        var category = new Category
        {
            Name = request.Name
        };
        var createdId = await _categoryRepository.CreateAsync(category);
        
        return createdId;
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _categoryRepository.UpdateAsync(id, new Category
        {
            Name = request.Name
        });
        if (category is null) throw new InvalidOperationException("Category update failed.");
        return category.Adapt<CategoryDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }
}