
using Dapper;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Repository;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbSession _dbSession;

    public CustomerRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        const string sql = @"
                SELECT id, full_name, phone, email, address
                FROM customers
                ORDER BY id DESC";

        return await _dbSession.Connection.QueryAsync<Customer>(sql, transaction: _dbSession.Transaction);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        const string sql = @"
                SELECT id, full_name, phone, email, address FROM customers
                WHERE id = @Id";

        return await _dbSession.Connection.QuerySingleOrDefaultAsync<Customer>(sql, new { Id = id }, transaction: _dbSession.Transaction);
    }

    public async Task<int> CreateAsync(Customer customer)
    {
        const string sql = @"
                INSERT INTO customers (full_name, phone, email, address)
                VALUES (@Full_Name, @Phone, @Email, @Address)
                RETURNING id";

        return await _dbSession.Connection.ExecuteScalarAsync<int>(sql, customer, transaction: _dbSession.Transaction);
    }

    public async Task<Customer?> UpdateAsync(int id, Customer customer)
    {
        const string sql = @"
                UPDATE customers
                SET full_name = @Full_Name, phone = @Phone, email = @Email, address = @Address
                WHERE Id = @Id";

        var rowAffected = await _dbSession.Connection.ExecuteAsync(sql, customer, transaction: _dbSession.Transaction);
        if (rowAffected == 0) return null;
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return false;
    }
}