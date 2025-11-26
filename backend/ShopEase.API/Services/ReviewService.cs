using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IOrderRepository _orderRepository;

    public ReviewService(IReviewRepository reviewRepository, IOrderRepository orderRepository)
    {
        _reviewRepository = reviewRepository;
        _orderRepository = orderRepository;
    }

    public async Task<ReviewDTO?> GetByIdAsync(int id)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        return review != null ? MapToDTO(review) : null;
    }

    public async Task<IEnumerable<ReviewDTO>> GetByProductIdAsync(int productId)
    {
        var reviews = await _reviewRepository.GetByProductIdAsync(productId);
        return reviews.Select(MapToDTO);
    }

    public async Task<ReviewDTO> CreateAsync(int userId, CreateReviewDTO dto)
    {
        if (await _reviewRepository.HasUserReviewedProductAsync(userId, dto.ProductId))
            throw new InvalidOperationException("You have already reviewed this product");

        var review = new Review
        {
            ProductId = dto.ProductId,
            UserId = userId,
            Rating = dto.Rating,
            Title = dto.Title,
            Comment = dto.Comment,
            IsVerifiedPurchase = false, // Check if user has purchased the product
            IsApproved = true
        };

        var id = await _reviewRepository.CreateAsync(review);
        review.Id = id;

        return (await GetByIdAsync(id))!;
    }

    public async Task<bool> UpdateAsync(int userId, int id, UpdateReviewDTO dto)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        if (review == null || review.UserId != userId)
            return false;

        if (dto.Rating.HasValue)
            review.Rating = dto.Rating.Value;
        if (dto.Title != null)
            review.Title = dto.Title;
        if (dto.Comment != null)
            review.Comment = dto.Comment;

        return await _reviewRepository.UpdateAsync(review);
    }

    public async Task<bool> DeleteAsync(int userId, int id)
    {
        var review = await _reviewRepository.GetByIdAsync(id);
        if (review == null || review.UserId != userId)
            return false;

        return await _reviewRepository.DeleteAsync(id);
    }

    private static ReviewDTO MapToDTO(Review review)
    {
        return new ReviewDTO
        {
            Id = review.Id,
            ProductId = review.ProductId,
            UserId = review.UserId,
            UserName = review.UserName ?? "Anonymous",
            Rating = review.Rating,
            Title = review.Title,
            Comment = review.Comment,
            IsVerifiedPurchase = review.IsVerifiedPurchase,
            CreatedAt = review.CreatedAt
        };
    }
}
