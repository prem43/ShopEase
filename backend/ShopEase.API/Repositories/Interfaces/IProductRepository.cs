using ShopEase.API.DTOs;
using ShopEase.API.Models;

namespace ShopEase.API.Repositories.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetBySlugAsync(string slug);
    Task<PagedResult<Product>> GetAllAsync(ProductFilterDTO filter);
    Task<IEnumerable<Product>> GetFeaturedAsync(int count = 8);
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<Product>> GetRelatedAsync(int productId, int count = 4);
    Task<int> CreateAsync(Product product);
    Task<bool> UpdateAsync(Product product);
    Task<bool> DeleteAsync(int id);
    Task<bool> UpdateStockAsync(int id, int quantity);
    Task<int> GetTotalCountAsync();
    Task<IEnumerable<string>> GetBrandsAsync();
}
