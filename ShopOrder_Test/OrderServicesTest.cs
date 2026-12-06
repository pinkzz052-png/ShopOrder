using Moq;
using ShopOrder.BLL.CustomException;
using ShopOrder.BLL.Services;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.DTOS;
using ShopOrder.Models.Models;

namespace ShopOrder_Test
{
    public class OrderServicesTest
    {
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IProductRepository> _mockProductRepo;
        private readonly Mock<IOrderItemRepository> _mockOrderItemRepo;
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly OrderServices _sut; // SUT = System Under Test (đối tượng đang test)
        public OrderServicesTest()
        {
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockProductRepo = new Mock<IProductRepository>();
            _mockOrderItemRepo = new Mock<IOrderItemRepository>();
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _sut = new OrderServices(_mockOrderRepo.Object, _mockProductRepo.Object, _mockOrderItemRepo.Object, _mockUnitOfWork.Object);
        }

        [Fact]
        public async Task GetAllAsync_WhenOrdersExist_ReturnsListOfOrders()
        {
            //Arrange (Chuẩn bị)
            List<Order> orders = new List<Order>
            {
                new Order { Id = 1, CustomerName = "Nguyen Van A", TotalAmount = 100 },
                new Order { Id = 2, CustomerName = "Nguyen Van B", TotalAmount = 200 }
            };
            List<OrderDto> orderDtos = new List<OrderDto>
            {
                new OrderDto { Id = 1, CustomerName = "Nguyen Van A", TotalAmount = 100 },
                new OrderDto { Id = 2, CustomerName = "Nguyen Van B", TotalAmount = 200 }
            };
            _mockOrderRepo.Setup(repo => repo.GetAllAsync()).ReturnsAsync(orders);
            //Act (Thực thi)

            var results = await _sut.GetAllAsync();

            //Assert (Kiểm tra)
            Assert.NotNull(results);
            foreach (var result in results)
            {
                var expectedOrder = orderDtos.Find(o => o.Id == result.Id);
                Assert.NotNull(expectedOrder);
                Assert.Equal(expectedOrder.CustomerName, result.CustomerName);
                Assert.Equal(expectedOrder.TotalAmount, result.TotalAmount);
            }
        }
        [Fact]
        public async Task GetByIdAsync_WhenOrderExists_ReturnsOrder()
        {
            //Arrange (Chuẩn bị)
            var order = new Order { Id = 1, CustomerName = "Nguyen Van A", TotalAmount = 100 };
            var orderDto = new OrderDto { Id = 1, CustomerName = "Nguyen Van A", TotalAmount = 100 };
            _mockOrderRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(order);

            //Act (Thực thi)
            var result = await _sut.GetByIdAsync(1);

            //Assert (Kiểm tra)
            Assert.Equal(orderDto.Id, result.Id);
            Assert.Equal(orderDto.CustomerName, result.CustomerName);
            Assert.Equal(orderDto.TotalAmount, result.TotalAmount);
        }
        [Fact]
        public async Task GetById_WhenOrderNotExists_ThrowException()
        {
            //Arrange (Chuẩn bị)
            _mockOrderRepo.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(default(Order));

            //Act (Thực thi) và Assert (Kiểm tra)
            await Assert.ThrowsAsync<NotFoundException>(async () => await _sut.GetByIdAsync(1));
        }
        [Fact]
        public async Task CreateAsync_WhenSuccess_ReturnsNewOrderId()
        {
            var newOrderDto = new CreateOrderRequest
            {
                CustomerId = 1,
                Note = "Test order",
                Items = new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest { ProductId = 1, Quantity = 2 },
                }
            };
            _mockUnitOfWork.Setup(uow => uow.BeginTransactionAsync()).Returns(Task.CompletedTask);
            _mockProductRepo.Setup(repo => repo.GetByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync(new List<Product>
            {
                new Product { Id = 1, Name = "Product 1", Price = 10, StockQuantity = 100 }
            });

            _mockProductRepo.Setup(repo => repo.DecreaseStockQuantityAsync(1, 2)).ReturnsAsync(true);

            _mockOrderRepo.Setup(repo => repo.CreateAsync(It.IsAny<Order>())).ReturnsAsync(1);

            _mockOrderItemRepo.Setup(repo => repo.CreateOrderItemAsync(It.IsAny<List<OrderItem>>())).Returns(Task.FromResult(true));

            _mockUnitOfWork.Setup(uow => uow.CommitAsync()).Returns(Task.CompletedTask);

            var result = await _sut.CreateAsync(newOrderDto);

            Assert.Equal(1, result);
        }
        [Fact]
        public async Task CreateAsync_WhenItemsIsEmpty_ThrowsInvalidOperationException()
        {
            var newOrderDto = new CreateOrderRequest
            {
                CustomerId = 1,
                Note = "Test order",
                Items = new List<CreateOrderItemRequest>()
            };
            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _sut.CreateAsync(newOrderDto));
        }
        [Fact]
        public async Task CreateAsync_WhenQuantityIsZero_ThrowsInvalidOperationException()
        {
            var newOrderDto = new CreateOrderRequest
            {
                CustomerId = 1,
                Note = "Test order",
                Items = new List<CreateOrderItemRequest>
                {
                    new CreateOrderItemRequest { ProductId = 1, Quantity = 0 },
                }
            };

            await Assert.ThrowsAsync<InvalidOperationException>(async () => await _sut.CreateAsync(newOrderDto));
        }
    }
}
