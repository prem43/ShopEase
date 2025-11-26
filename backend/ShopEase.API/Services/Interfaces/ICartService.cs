using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface ICartService
{
    Task<CartDTO?> GetCartAsync(int userId);
    Task<CartDTO> AddItemAsync(int userId, AddToCartDTO dto);
    Task<CartDTO> UpdateItemQuantityAsync(int userId, int itemId, UpdateCartItemDTO dto);
    Task<CartDTO> RemoveItemAsync(int userId, int itemId);
    Task<bool> ClearCartAsync(int userId);
}
