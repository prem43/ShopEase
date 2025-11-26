using Dapper;
using ShopEase.API.Data;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class WishlistRepository : IWishlistRepository
{
    private readonly DapperContext _context;

    public WishlistRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WishlistItem>> GetByUserIdAsync(int userId)
    {
        const string sql = @"
            SELECT w.*, p.Name as ProductName, p.ImageUrl as ProductImage, p.Price, p.Stock
            FROM Wishlist w
            INNER JOIN Products p ON w.ProductId = p.Id
            WHERE w.UserId = @UserId
            ORDER BY w.CreatedAt DESC";
        
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<WishlistItem>(sql, new { UserId = userId });
    }

    public async Task<bool> ExistsAsync(int userId, int productId)
    {
        const string sql = "SELECT COUNT(1) FROM Wishlist WHERE UserId = @UserId AND ProductId = @ProductId";
        using var connection = _context.CreateConnection();
        var count = await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, ProductId = productId });
        return count > 0;
    }

    public async Task<int> AddAsync(int userId, int productId)
    {
        const string sql = @"
            INSERT INTO Wishlist (UserId, ProductId, CreatedAt)
            VALUES (@UserId, @ProductId, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, ProductId = productId, CreatedAt = DateTime.UtcNow });
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        const string sql = "DELETE FROM Wishlist WHERE UserId = @UserId AND ProductId = @ProductId";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { UserId = userId, ProductId = productId });
        return affected > 0;
    }

    public async Task<bool> ClearAsync(int userId)
    {
        const string sql = "DELETE FROM Wishlist WHERE UserId = @UserId";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { UserId = userId });
        return affected >= 0;
    }
}
