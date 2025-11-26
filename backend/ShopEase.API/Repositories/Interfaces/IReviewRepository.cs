using ShopEase.API.Models;

namespace ShopEase.API.Repositories.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task<IEnumerable<Review>> GetByProductIdAsync(int productId);
    Task<IEnumerable<Review>> GetByUserIdAsync(int userId);
    Task<int> CreateAsync(Review review);
    Task<bool> UpdateAsync(Review review);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasUserReviewedProductAsync(int userId, int productId);
}
