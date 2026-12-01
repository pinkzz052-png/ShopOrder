using Mapster;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;

namespace ShopOrder.BLL.Services;

public class ProductServices : IProductServices
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductServices(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();
        return products.Select(p => p.Adapt<ProductDto>()).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product is null ? null : product.Adapt<ProductDto>();
    }

    public async Task<int> CreateAsync(CreateProductRequestDto dto)
    {
        var categoryExisting = await _categoryRepository.CheckCategoryExisting(dto.Category_Id);
        if (!categoryExisting) throw new InvalidOperationException("Category does not exist");
        if (dto.Name.Length <= 0) throw new InvalidOperationException("Name is required");
        if (dto.Price < 0) throw new InvalidOperationException("Price must equal or greater than zero");
        if (dto.Stock_Quantity < 0) throw new InvalidOperationException("StockQuantity must equal greater than zero");
        
        var product = new Product
        {
            Category_Id = dto.Category_Id,
            Name = dto.Name,
            Price = dto.Price,
            Stock_Quantity = dto.Stock_Quantity,
            Description =  dto.Description
        };
        var newProductId = await _productRepository.CreateAsync(product);
        return newProductId;
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductRequestDto dto)
    {
        var product = new Product
        {
            Category_Id = dto.CategoryId,
            Name = dto.Name,
            Price = dto.Price,
            Stock_Quantity = dto.StockQuantity
        };
        var updateProduct = await _productRepository.UpdateAsync(id, product);
        return updateProduct is null ? null : updateProduct.Adapt<ProductDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _productRepository.DeleteAsync(id);
    }
}