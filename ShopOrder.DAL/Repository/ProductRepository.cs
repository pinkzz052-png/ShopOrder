
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;
using Dapper;

namespace ShopOrder.DAL.Repository;

public class ProductRepository : IProductRepository
{
    private readonly IDbSession _dbSession;

    public ProductRepository(
    IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string sql = @"
                SELECT id, category_id, name, price, stock_quantity, is_active, created_at, description
                FROM products  
                WHERE is_active = true
                ORDER BY id;";
        
        return await _dbSession.Connection.QueryAsync<Product>(sql, transaction: _dbSession.Transaction);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = @"
                SELECT id, category_id, name, price, stock_quantity, is_active, created_at, description
                FROM products
                WHERE id = @Id AND is_active = true;";

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id },
            transaction: _dbSession.Transaction);
    }
    
    public async Task<List<Product>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        const string sql = @"
            SELECT id, name, price, stock_quantity, is_active, created_at
            FROM products
            WHERE id = ANY(@Ids) AND is_active = true;";

        var result = await _dbSession.Connection.QueryAsync<Product>(sql, new {Ids = idList},
            transaction: _dbSession.Transaction);
        return result.ToList();
    }
    public async Task<int> CreateAsync(Product product)
    {
        const string sql = @"
                INSERT INTO products (category_id, name, price, stock_quantity, description) 
                VALUES(@CategoryId, @Name, @Price, @StockQuantity, @Description)
                RETURNING id;
                ";

        return await _dbSession.Connection.ExecuteScalarAsync<int>(sql, product, transaction: _dbSession.Transaction);
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        const string sql = @"
                UPDATE products
                SET category_id = @CategoryId = @Name, price = @Price, stock_quantity = @StockQuantity
                WHERE id = @Id
                RETURNING *;
                ";

        return await _dbSession.Connection.QuerySingleAsync<Product>(sql, new {Id = id} ,
            transaction: _dbSession.Transaction);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
                Update products
                SET is_active = false
                WHERE Id = @Id;";

        var rowAffected = await _dbSession.Connection.ExecuteAsync(sql, new { Id = id }, transaction: _dbSession.Transaction);
        
        if (rowAffected == 0) throw new InvalidOperationException("Fail to delete product. Product not found.");

        return true;
    }

    public async Task<bool> DecreaseStockQuantityAsync(int productId, int quantity)
    {
        const string sql = @"
                UPDATE Products
                SET stock_quantity = stock_quantity - @Quantity
                WHERE Id = @Id AND stock_quantity >= @Quantity;";

        var rowAffected = await _dbSession.Connection.ExecuteAsync(sql, new { Id = productId, Quantity = quantity }, transaction: _dbSession.Transaction);
            if (rowAffected == 0) throw new InvalidOperationException("Fail to update product. Product not found.");
            
        return rowAffected > 0;
    }

    public async Task<bool> IncreaseStockQuantityAsync(int productId, int quantity)
    {
        const string sql = @"
             UPDATE products
             SET stock_quantity = stock_quantity + @Quantity
             WHERE id = @Id";

        var rowAffected =
            await _dbSession.Connection.ExecuteAsync(sql, new { Id = productId, Quantity = quantity }, transaction: _dbSession.Transaction);
        return rowAffected > 0;
    }
}