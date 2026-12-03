using Npgsql;
using Dapper;
using ShopOrder.DAL.Interface;
using ShopOrder.Models.Models;

namespace ShopOrder.DAL.Repository;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbSession _dbSession;

    public CategoryRepository(IDbSession dbSession)
    {
        _dbSession = dbSession;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        const string sql = @"
                SELECT id, name FROM categories";

        return await _dbSession.Connection.QueryAsync<Category>(sql, transaction: _dbSession.Transaction);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        const string sql = @"
                SELECT id, name FROM categories
                WHERE id = @Id";
        var category = await _dbSession.Connection.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
        if (category == null) return null;
        return category;
    }

    public async Task<int> CreateAsync(Category newCategory)
    {
        const string sql = @"
                INSERT INTO categories (name)
                VALUES (@name)
                RETURNING *;";

        var categoryId = await _dbSession.Connection.ExecuteScalarAsync<int>(sql, newCategory, transaction: _dbSession.Transaction);
        return categoryId;
    }

    public async Task<Category?> UpdateAsync(int id, Category category)
    {
        const string sql = @"
                UPDATE categories
                SET name = @Name
                WHERE id = @Id
                RETURNING *";

       var updatedCategory =  await _dbSession.Connection.ExecuteScalarAsync<Category>(sql, category);
       if (updatedCategory == null) return null;
       return updatedCategory;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
                DELETE FROM categories
                WHERE categories.id = @Id";

        var rowsAffected = await _dbSession.Connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }

    public async Task<bool> CheckCategoryExisting(int id)
    {
        const string sql = @"
        SELECT CASE WHEN EXISTS (SELECT id FROM categories
            WHERE id = @Id) THEN true ELSE false END";
        
        var idCategory = await _dbSession.Connection.ExecuteScalarAsync<bool>(sql, new { Id = id }, transaction: _dbSession.Transaction);
        return idCategory;
    }
}