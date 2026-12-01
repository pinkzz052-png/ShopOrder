using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Interface;

public interface ICategoryRepository : IRepository<Category>
{
    Task<bool> CheckCategoryExisting(int id);
}