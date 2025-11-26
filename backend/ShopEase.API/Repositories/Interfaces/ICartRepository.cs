using ShopEase.API.Models;

namespace ShopEase.API.Repositories.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(int userId);
    Task<int> CreateCartAsync(int userId);
    Task<CartItem?> GetCartItemAsync(int cartId, int productId);
    Task<int> AddItemAsync(CartItem item);
    Task<bool> UpdateItemQuantityAsync(int itemId, int quantity);
    Task<bool> RemoveItemAsync(int itemId);
    Task<bool> ClearCartAsync(int cartId);
}
