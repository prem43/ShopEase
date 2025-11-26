using ShopEase.API.DTOs;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class WishlistService : IWishlistService
{
    private readonly IWishlistRepository _wishlistRepository;

    public WishlistService(IWishlistRepository wishlistRepository)
    {
        _wishlistRepository = wishlistRepository;
    }

    public async Task<IEnumerable<WishlistItemDTO>> GetByUserIdAsync(int userId)
    {
        var items = await _wishlistRepository.GetByUserIdAsync(userId);
        return items.Select(i => new WishlistItemDTO
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            ProductImage = i.ProductImage,
            Price = i.Price,
            InStock = i.Stock > 0,
            CreatedAt = i.CreatedAt
        });
    }

    public async Task<bool> AddAsync(int userId, int productId)
    {
        if (await _wishlistRepository.ExistsAsync(userId, productId))
            return true; // Already in wishlist

        await _wishlistRepository.AddAsync(userId, productId);
        return true;
    }

    public async Task<bool> RemoveAsync(int userId, int productId)
    {
        return await _wishlistRepository.RemoveAsync(userId, productId);
    }

    public async Task<bool> ClearAsync(int userId)
    {
        return await _wishlistRepository.ClearAsync(userId);
    }

    public async Task<bool> IsInWishlistAsync(int userId, int productId)
    {
        return await _wishlistRepository.ExistsAsync(userId, productId);
    }
}
