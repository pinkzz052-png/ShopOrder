using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly IDbSession _dbSession;

    public OrderRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        const string sql = @"
                SELECT id, customer_id, order_date, status, total_amount, note
				FROM Orders 
                ORDER BY id DESC";

        return await _dbSession.Connection.QueryAsync<Order>(sql, _dbSession.Transaction);
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT o.id, o.customer_id, o.order_date, o.Status, o.total_amount, o.Note,
                   c.full_name AS customer_name
            FROM orders o
            INNER JOIN customers c ON c.id = o.customer_id
            WHERE o.Id = @Id;

            SELECT oi.id, oi.order_id, oi.product_id, p.name AS ProductName, oi.quantity, oi.unit_price
            FROM order_items oi
            LEFT JOIN products p ON p.id = oi.product_id
            WHERE oi.order_id = @Id;";

        await using var multi =  await _dbSession.Connection.QueryMultipleAsync(
            sql, new { Id = id }, transaction: _dbSession.Transaction);
        
        var order = await multi.ReadSingleOrDefaultAsync<Order>();
        if (order is null) return null;

        order.Items = (await multi.ReadAsync<OrderItem>()).ToList();
        return order;
    }

    public async Task<int> CreateAsync(Order order)
    {
        const string sql = @"
                INSERT INTO orders (customer_id, total_amount, note)
                VALUES (@CustomerId, @TotalAmount, @Note)
                RETURNING id";

        return await _dbSession.Connection.ExecuteScalarAsync<int>(sql, order, transaction: _dbSession.Transaction);
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        const string sql = @"
                UPDATE orders
                SET status = @Status
                WHERE id = @Id AND status = 'pending'
        ";

        var rowAffected =  await _dbSession.Connection.ExecuteAsync(sql, new { Id = id, Status = status }, transaction: _dbSession.Transaction);
        
        return rowAffected > 0;


    }

    public Task<Order?> CheckOrderExistsAndGetStatusAsync(int id)
    {
        const string sql = @"
            SELECT id, status
            FROM orders
            WHERE id = @Id AND status = 'pending'";
        
        return _dbSession.Connection.QuerySingleOrDefaultAsync<Order?>(sql, new { Id = id });
    }
}