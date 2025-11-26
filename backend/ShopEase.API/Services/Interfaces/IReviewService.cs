using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewDTO?> GetByIdAsync(int id);
    Task<IEnumerable<ReviewDTO>> GetByProductIdAsync(int productId);
    Task<ReviewDTO> CreateAsync(int userId, CreateReviewDTO dto);
    Task<bool> UpdateAsync(int userId, int id, UpdateReviewDTO dto);
    Task<bool> DeleteAsync(int userId, int id);
}
