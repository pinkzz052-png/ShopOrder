using Mapster;
using Moq;
using ShopOrder.BLL.Services;
using ShopOrder.DAL.Interface;
using Xunit;
using Xunit.Abstractions;
using ShopOrder.Models.Models;
using ShopOrder.Models.DTOS;
using ShopOrder.BLL.CustomException;

namespace ShopOrder;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _mockRepo;
    private readonly Mock<ICategoryRepository> _mockCatRepo;
    private readonly ProductServices _sut; // SUT = System Under Test (đối tượng đang test)

    // Constructor trong xUnit sẽ chạy lại trước MỖI hàm test -> đảm bảo các test độc lập nhau
    public ProductServiceTests()
    {
        _mockRepo = new Mock<IProductRepository>();
        _mockCatRepo = new Mock<ICategoryRepository>();
        _sut = new ProductServices(_mockRepo.Object, _mockCatRepo.Object); // Truyền đối tượng giả vào Service
    }

    // 1. Test trường hợp thành công (Happy Path) dùng [Fact]
    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProduct()
    {
        // Arrange (Chuẩn bị)
        var expectedProduct = new Product { Id = 1, Name = "Bàn phím cơ", Price = 1500000 };
        
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(expectedProduct);
        //Act (Thực thi)
        var resuslt = await _sut.GetByIdAsync(1);
        
        //Assert (Kiểm tra)
        Assert.NotNull(resuslt);
        Assert.Equal(expectedProduct.Id, resuslt.Id);
        Assert.Equal(expectedProduct.Name, resuslt.Name);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange (Chuẩn bị)
        _mockRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(default(Product));

        // Không cần Act (thực thi hàm) vì Assert.ThrowsAsync sẽ thực thi hàm bên trong nó luôn
        // Nếu thực thi hàm trước Assert.ThrowsAsync thì sẽ không bắt được exception, vì exception đã bị ném ra trước khi Assert kiểm tra

        //Assert (kiểm tra)
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(1));
    }

    [Fact]
    public async Task CreateAsync_WhenCreateSuccessed_ReturnIdNewProduct()
    {
        // Arrange (Chuẩn bị)
        var requestCreateProduct = new CreateProductRequestDto { CategoryId = 1, Name = "Sữa dâu" };
        var expectedId = 1;

        _mockCatRepo.Setup(repo => repo.CheckCategoryExisting(1))
            .ReturnsAsync(true);

        // Dùng It.IsAny để Moq luôn trả về expectedId (1) khi CreateAsync được gọi
        _mockRepo.Setup(repo => repo.CreateAsync(It.IsAny<Product>()))
            .ReturnsAsync(expectedId);

        // Act (Thực thi) - Chỉ gọi đúng hàm đang cần test!
        var createdProductId = await _sut.CreateAsync(requestCreateProduct);

        // Assert (Kiểm tra kết quả trả về)
        Assert.Equal(expectedId, createdProductId);

        // Verify (Kiểm tra luôn xem Service có map đúng dữ liệu từ DTO sang Product trước khi gọi Repo không)
        _mockRepo.Verify(repo => repo.CreateAsync(It.Is<Product>(p => 
            p.CategoryId == requestCreateProduct.CategoryId &&
            p.Name == requestCreateProduct.Name
        )), Times.Once);
    }
    
}