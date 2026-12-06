using Mapster;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;
using ShopOrder.BLL.CustomException;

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

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null) throw new NotFoundException($"Không tìm thấy sản phẩm với id: {id}");
        return product.Adapt<ProductDto>();
    }

    public async Task<int> CreateAsync(CreateProductRequestDto dto)
    { 

        var product = dto.Adapt<Product>();
        var newProductId = await _productRepository.CreateAsync(product);
        return newProductId;
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductRequestDto dto)
    {
        var product = dto.Adapt<Product>();
        var updateProduct = await _productRepository.UpdateAsync(id, product);
        if (updateProduct is null) throw new NotFoundException($"Không tìm thấy sản phẩm với id: {id}");
        return updateProduct.Adapt<ProductDto>();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _productRepository.DeleteAsync(id);
    }
}