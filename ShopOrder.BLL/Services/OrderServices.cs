using ShopOrder.Models.DTOS;
using ShopOrder.BLL.Interface;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;
using Mapster;
using ShopOrder.BLL.CustomException;

namespace ShopOrder.BLL.Services;

public class OrderServices : IOrderServices
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderServices(IOrderRepository orderRepository, IProductRepository productRepository,
        IOrderItemRepository orderItemRepository, IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _orderItemRepository = orderItemRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Adapt<List<OrderDto>>();
    }

    public async Task<OrderDto> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null) throw new NotFoundException($"Không tìm thấy order với id: {id}");
        return order.Adapt<OrderDto>();
    }

    public async Task<int> CreateAsync(CreateOrderRequest request)
    {
        if (request.Items.Count == 0)
        {
            throw new InvalidOperationException("Don hang phai co it nhat 1 san pham");
        }

        var groupItems = request.Items
            .GroupBy(p => p.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(x => x.Quantity)
            })
            .OrderBy(x => x.ProductId) // chống DeadLock
            .ToList();

        if (groupItems.Any(x => x.Quantity <= 0))
            throw new InvalidOperationException("So luong mua phai lon hon khong");

        var productIds = groupItems.Select(x => x.ProductId).ToList();
        var products = await _productRepository.GetByIdsAsync(productIds);
        var productDict = products.ToDictionary(k => k.Id);

        var missingIds = productIds.Where(id => !productDict.ContainsKey(id)).ToList();
        if (missingIds.Count > 0)
            throw new InvalidOperationException($"Product(s) {string.Join(", ", missingIds)}");

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>(groupItems.Count);

            foreach (var item in groupItems)
            {
                if (!productDict.TryGetValue(item.ProductId, out var product))
                    throw new InvalidOperationException($"Product {item.ProductId} doesn't exist");

                var stockUpdated = await _productRepository.DecreaseStockQuantityAsync(item.ProductId, item.Quantity);
                if (!stockUpdated)
                    throw new InvalidOperationException("khong du so luong");

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                });

                totalAmount += item.Quantity * product.Price;
            }

            var order = new Order
            {
                CustomerId = request.CustomerId,
                TotalAmount = totalAmount,
                Note = request.Note
            };
            int newOrderId = await _orderRepository.CreateAsync(order);

            foreach (var item in orderItems)
            {
                item.OrderId = newOrderId;
            }

            var createdOrderItems = await _orderItemRepository.CreateOrderItemAsync(orderItems);
            if (!createdOrderItems) throw new InvalidOperationException("khong the tao don hang, vui long thu lai");

            await _unitOfWork.CommitAsync();
            return newOrderId;
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> UpdateStatusAsync(int id, UpdateStatusOrderRequest request)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Status))
            throw new InvalidOperationException("Trang thai khong duoc de trong");

        var newStatus = request.Status.Trim().ToLower();
        if (newStatus != "pending" || newStatus != "cancelled")
            throw new InvalidOperationException("Trang thai khong hop le");

        // Lấy Order một lần từ Db
        var order = await _orderRepository.GetByIdAsync(id);
        if (order is null)
            throw new NotFoundException("Khong tim thay don hang");

        if (order.Status != "pending")
            throw new InvalidOperationException($"Khong the chuyen trang thai tu {order.Status} sang {newStatus} ");



        if (request.Status == "cancelled" && order.Status == "pending")
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var updatedOrder = await _orderRepository.UpdateStatusAsync(id, newStatus);
                if (updatedOrder == false) throw new UpdateFailedException("Cap nhat trang thai khong thanh cong");

                foreach (var item in order.Items)
                {
                    var updatedProduct = await _productRepository.IncreaseStockQuantityAsync(item.ProductId, item.Quantity);
                    if (!updatedProduct) throw new UpdateFailedException("Cap nhat so luong khong thanh cong");
                }

                await _unitOfWork.CommitAsync();
                return true;
            }
            catch
            {
                await _unitOfWork.RollbackAsync();
                throw;
            }
        }
        if (request.Status == "paid" && order.Status == "pending")
        {
            var updatedOrder = await _orderRepository.UpdateStatusAsync(id, request.Status);
            if (!updatedOrder) throw new UpdateFailedException("Cap nhat trang thai khong thanh cong");
            return true;
        }
        else
        {
            throw new UpdateFailedException("Cap nhat trang thai khong thanh cong, vui long thu lai");
        }
    }
}