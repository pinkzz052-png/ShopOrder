using ShopOrder.Models.DTOS;

namespace ShopOrder.BLL.Interface;

public interface IOrderServices
{
    Task<List<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(int id);
    Task<int?> CreateAsync(CreateOrderRequest request);
    Task<bool> UpdateStatusAsync(int id, UpdateStatusOrderRequest status);
    
}