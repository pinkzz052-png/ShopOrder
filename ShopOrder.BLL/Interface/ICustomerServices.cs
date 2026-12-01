using ShopOrder.Models.DTOS;

namespace ShopOrder.BLL.Interface;

public interface ICustomerServices
{
    Task<List<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateCustomerRequest request);
    Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerRequest request);
    Task<bool> DeleteAsync(int id);
}