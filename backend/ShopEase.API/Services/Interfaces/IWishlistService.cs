using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IWishlistService
{
    Task<IEnumerable<WishlistItemDTO>> GetByUserIdAsync(int userId);
    Task<bool> AddAsync(int userId, int productId);
    Task<bool> RemoveAsync(int userId, int productId);
    Task<bool> ClearAsync(int userId);
    Task<bool> IsInWishlistAsync(int userId, int productId);
}
