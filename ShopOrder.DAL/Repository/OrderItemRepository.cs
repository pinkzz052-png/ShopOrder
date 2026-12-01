using Dapper;
using Microsoft.Data.SqlClient;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Repository;

public class OrderItemRepository : IOrderItemRepository
{
    private readonly IDbSession _dbSession;

    public OrderItemRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }
    public async Task<bool> CreateOrderItemAsync(List<OrderItem> orderItems)
    {
        const string sql = @"
            INSERT INTO order_items (order_id, product_id, quantity, unit_price)
            VALUES (@Order_Id, @Product_Id, @Quantity, @Unit_Price)
            ";
        
        var rowsAffected = await _dbSession.Connection.ExecuteAsync(sql, orderItems, transaction: _dbSession.Transaction);
        
        return rowsAffected == orderItems.Count;
    }
}