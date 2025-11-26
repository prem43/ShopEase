using Dapper;
using ShopEase.API.Data;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;

namespace ShopEase.API.Repositories;

public class CartRepository : ICartRepository
{
    private readonly DapperContext _context;

    public CartRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<Cart?> GetByUserIdAsync(int userId)
    {
        const string cartSql = "SELECT * FROM Carts WHERE UserId = @UserId";
        const string itemsSql = @"
            SELECT ci.*, p.Name as ProductName, p.ImageUrl as ProductImage, p.Price, p.Stock
            FROM CartItems ci
            INNER JOIN Products p ON ci.ProductId = p.Id
            WHERE ci.CartId = @CartId";
        
        using var connection = _context.CreateConnection();
        var cart = await connection.QueryFirstOrDefaultAsync<Cart>(cartSql, new { UserId = userId });
        
        if (cart != null)
        {
            var items = await connection.QueryAsync<CartItem>(itemsSql, new { CartId = cart.Id });
            cart.Items = items.ToList();
        }

        return cart;
    }

    public async Task<int> CreateCartAsync(int userId)
    {
        const string sql = @"
            INSERT INTO Carts (UserId, CreatedAt)
            VALUES (@UserId, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, new { UserId = userId, CreatedAt = DateTime.UtcNow });
    }

    public async Task<CartItem?> GetCartItemAsync(int cartId, int productId)
    {
        const string sql = "SELECT * FROM CartItems WHERE CartId = @CartId AND ProductId = @ProductId";
        using var connection = _context.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<CartItem>(sql, new { CartId = cartId, ProductId = productId });
    }

    public async Task<int> AddItemAsync(CartItem item)
    {
        const string sql = @"
            INSERT INTO CartItems (CartId, ProductId, Quantity, CreatedAt)
            VALUES (@CartId, @ProductId, @Quantity, @CreatedAt);
            SELECT CAST(SCOPE_IDENTITY() as int)";
        
        item.CreatedAt = DateTime.UtcNow;
        using var connection = _context.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, item);
    }

    public async Task<bool> UpdateItemQuantityAsync(int itemId, int quantity)
    {
        const string sql = "UPDATE CartItems SET Quantity = @Quantity, UpdatedAt = @UpdatedAt WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = itemId, Quantity = quantity, UpdatedAt = DateTime.UtcNow });
        return affected > 0;
    }

    public async Task<bool> RemoveItemAsync(int itemId)
    {
        const string sql = "DELETE FROM CartItems WHERE Id = @Id";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { Id = itemId });
        return affected > 0;
    }

    public async Task<bool> ClearCartAsync(int cartId)
    {
        const string sql = "DELETE FROM CartItems WHERE CartId = @CartId";
        using var connection = _context.CreateConnection();
        var affected = await connection.ExecuteAsync(sql, new { CartId = cartId });
        return affected >= 0;
    }
}
