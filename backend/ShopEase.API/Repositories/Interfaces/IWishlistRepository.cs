using ShopEase.API.Models;

namespace ShopEase.API.Repositories.Interfaces;

public interface IWishlistRepository
{
    Task<IEnumerable<WishlistItem>> GetByUserIdAsync(int userId);
    Task<bool> ExistsAsync(int userId, int productId);
    Task<int> AddAsync(int userId, int productId);
    Task<bool> RemoveAsync(int userId, int productId);
    Task<bool> ClearAsync(int userId);
}
