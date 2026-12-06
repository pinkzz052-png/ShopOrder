using Mapster;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;
using ShopOrder.BLL.CustomException;

namespace ShopOrder.BLL.Services;

public class CustomerServices : ICustomerServices
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerServices(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<List<CustomerDto>> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();
        return customers.Select(c => c.Adapt<CustomerDto>()).ToList();
    }

    public async Task<CustomerDto> GetByIdAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer is null) throw new NotFoundException($"Không tìm thấy customer với id: {id}");
        return customer.Adapt<CustomerDto>();
    }

    public async Task<int> CreateAsync(CreateCustomerRequest request)
    {
        var customer = request.Adapt<Customer>();
        var newCustomerId = await _customerRepository.CreateAsync(customer);

        return newCustomerId;
    }

    public async Task<CustomerDto> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        var customer = request.Adapt<Customer>();
        var updatedCustomer = await _customerRepository.UpdateAsync(id, customer);
        if (updatedCustomer is null) throw new UpdateFailedException("Customer update failed.");
        return updatedCustomer.Adapt<CustomerDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return false;
    }
}