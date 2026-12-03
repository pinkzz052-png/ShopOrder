using Microsoft.Data.SqlClient;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Interface;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(Product entity);
    Task<Product?> UpdateAsync(int id, Product entity);
    Task<bool> DeleteAsync(int id);
    Task<bool> DecreaseStockQuantityAsync(int productId, int quantity);
    Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids);
    Task<bool> IncreaseStockQuantityAsync(int productId, int quantity);
}