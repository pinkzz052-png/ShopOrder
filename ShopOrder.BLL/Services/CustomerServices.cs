using Mapster;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;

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

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer is null) return null;
        return customer.Adapt<CustomerDto>();
    }

    public async Task<int> CreateAsync(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address
        };
        var newCustomerId = await _customerRepository.CreateAsync(customer);
        
        return newCustomerId;
    }

    public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerRequest request)
    {
        if (request.Email is null || request.Address is null) 
            throw new ArgumentNullException(nameof(Exception.Message));
        var customer = new Customer
        {
            FullName = request.FullName,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address
        };
        var updatedCustomer = await _customerRepository.UpdateAsync(id, customer);
        if  (updatedCustomer is null) return null;
        return updatedCustomer.Adapt<CustomerDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return false;
    }
}