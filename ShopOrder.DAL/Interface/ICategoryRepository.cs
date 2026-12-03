using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Interface;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<int> CreateAsync(Category entity);
    Task<Category?> UpdateAsync(int id, Category entity);
    Task<bool> DeleteAsync(int id);
    Task<bool> CheckCategoryExisting(int id);
}