using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDTO?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product != null ? MapToDTO(product) : null;
    }

    public async Task<ProductDTO?> GetBySlugAsync(string slug)
    {
        var product = await _productRepository.GetBySlugAsync(slug);
        return product != null ? MapToDTO(product) : null;
    }

    public async Task<PagedResult<ProductDTO>> GetAllAsync(ProductFilterDTO filter)
    {
        var result = await _productRepository.GetAllAsync(filter);
        return new PagedResult<ProductDTO>
        {
            Items = result.Items.Select(MapToDTO).ToList(),
            TotalCount = result.TotalCount,
            Page = result.Page,
            PageSize = result.PageSize
        };
    }

    public async Task<IEnumerable<ProductDTO>> GetFeaturedAsync(int count = 8)
    {
        var products = await _productRepository.GetFeaturedAsync(count);
        return products.Select(MapToDTO);
    }

    public async Task<IEnumerable<ProductDTO>> GetByCategoryAsync(int categoryId)
    {
        var products = await _productRepository.GetByCategoryAsync(categoryId);
        return products.Select(MapToDTO);
    }

    public async Task<IEnumerable<ProductDTO>> GetRelatedAsync(int productId, int count = 4)
    {
        var products = await _productRepository.GetRelatedAsync(productId, count);
        return products.Select(MapToDTO);
    }

    public async Task<ProductDTO> CreateAsync(CreateProductDTO dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            CompareAtPrice = dto.CompareAtPrice,
            SKU = dto.SKU,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            Brand = dto.Brand,
            ImageUrl = dto.ImageUrl,
            Images = dto.Images != null ? string.Join(",", dto.Images) : null,
            IsActive = dto.IsActive,
            IsFeatured = dto.IsFeatured
        };

        var id = await _productRepository.CreateAsync(product);
        product.Id = id;

        return MapToDTO(product);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDTO dto)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null) return false;

        if (!string.IsNullOrEmpty(dto.Name))
            product.Name = dto.Name;
        if (!string.IsNullOrEmpty(dto.Description))
            product.Description = dto.Description;
        if (dto.Price.HasValue)
            product.Price = dto.Price.Value;
        if (dto.CompareAtPrice.HasValue)
            product.CompareAtPrice = dto.CompareAtPrice;
        if (!string.IsNullOrEmpty(dto.SKU))
            product.SKU = dto.SKU;
        if (dto.Stock.HasValue)
            product.Stock = dto.Stock.Value;
        if (dto.CategoryId.HasValue)
            product.CategoryId = dto.CategoryId.Value;
        if (dto.Brand != null)
            product.Brand = dto.Brand;
        if (!string.IsNullOrEmpty(dto.ImageUrl))
            product.ImageUrl = dto.ImageUrl;
        if (dto.Images != null)
            product.Images = string.Join(",", dto.Images);
        if (dto.IsActive.HasValue)
            product.IsActive = dto.IsActive.Value;
        if (dto.IsFeatured.HasValue)
            product.IsFeatured = dto.IsFeatured.Value;

        return await _productRepository.UpdateAsync(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _productRepository.DeleteAsync(id);
    }

    public async Task<IEnumerable<string>> GetBrandsAsync()
    {
        return await _productRepository.GetBrandsAsync();
    }

    private static ProductDTO MapToDTO(Product product)
    {
        return new ProductDTO
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            Price = product.Price,
            CompareAtPrice = product.CompareAtPrice,
            SKU = product.SKU,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            CategoryName = product.CategoryName,
            Brand = product.Brand,
            ImageUrl = product.ImageUrl,
            Images = product.Images?.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>(),
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            Rating = product.Rating,
            ReviewCount = product.ReviewCount,
            CreatedAt = product.CreatedAt
        };
    }
}
