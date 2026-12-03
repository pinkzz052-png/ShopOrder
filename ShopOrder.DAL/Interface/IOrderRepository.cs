using System.ComponentModel.Design;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Interface;

public interface IOrderRepository
{
    Task<IEnumerable<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<int> CreateAsync(Order order);
    Task<bool> UpdateStatusAsync(int id, string status);
    Task<Order?> CheckOrderExistsAndGetStatusAsync(int id);
}