using Dapper;
using ShopEase.API.Data;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly DapperContext _context;

    public CategoryRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT c.*, 
                   (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id AND p.IsActive = 1) as ProductCount
            FROM Categories c 
            WHERE c.Id = @Id";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
    }

    public async Task<Category?> GetBySlugAsync(string slug)
    {
        const string sql = @"
            SELECT c.*, 
                   (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id AND p.IsActive = 1) as ProductCount
            FROM Categories c 
            WHERE c.Slug = @Slug";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Slug = slug });
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        const string sql = @"
            SELECT c.*, 
                   (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id AND p.IsActive = 1) as ProductCount
            FROM Categories c 
            ORDER BY c.SortOrder, c.Name";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Category>(sql);
    }

    public async Task<IEnumerable<Category>> GetActiveAsync()
    {
        const string sql = @"
            SELECT c.*, 
                   (SELECT COUNT(*) FROM Products p WHERE p.CategoryId = c.Id AND p.IsActive = 1) as ProductCount
            FROM Categories c 
            WHERE c.IsActive = 1 
            ORDER BY c.SortOrder, c.Name";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Category>(sql);
    }

    public async Task<int> CreateAsync(Category category)
    {
        const string sql = @"
            INSERT INTO Categories (Name, Slug, Description, ImageUrl, ParentId, IsActive, SortOrder, CreatedAt)
            VALUES (@Name, @Slug, @Description, @ImageUrl, @ParentId, @IsActive, @SortOrder, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        category.Slug = GenerateSlug(category.Name);
        category.CreatedAt = DateTime.UtcNow;
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, category);
    }

    public async Task<bool> UpdateAsync(Category category)
    {
        const string sql = @"
            UPDATE Categories 
            SET Name = @Name, Slug = @Slug, Description = @Description, ImageUrl = @ImageUrl,
                ParentId = @ParentId, IsActive = @IsActive, SortOrder = @SortOrder, UpdatedAt = @UpdatedAt
            WHERE Id = @Id";
        
        category.Slug = GenerateSlug(category.Name);
        category.UpdatedAt = DateTime.UtcNow;
        
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, category);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "UPDATE Categories SET IsActive = 0, UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = id, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    private static string GenerateSlug(string name)
    {
        return name.ToLower()
            .Replace(" ", "-")
            .Replace("&", "and")
            .Replace("'", "")
            .Replace("\"", "");
    }
}
