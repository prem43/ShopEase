using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IProductService
{
    Task<ProductDTO?> GetByIdAsync(int id);
    Task<ProductDTO?> GetBySlugAsync(string slug);
    Task<PagedResult<ProductDTO>> GetAllAsync(ProductFilterDTO filter);
    Task<IEnumerable<ProductDTO>> GetFeaturedAsync(int count = 8);
    Task<IEnumerable<ProductDTO>> GetByCategoryAsync(int categoryId);
    Task<IEnumerable<ProductDTO>> GetRelatedAsync(int productId, int count = 4);
    Task<ProductDTO> CreateAsync(CreateProductDTO dto);
    Task<bool> UpdateAsync(int id, UpdateProductDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<string>> GetBrandsAsync();
}
