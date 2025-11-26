using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;

namespace ShopEase.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<CategoryDTO?> GetByIdAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        return category != null ? MapToDTO(category) : null;
    }

    public async Task<CategoryDTO?> GetBySlugAsync(string slug)
    {
        var category = await _categoryRepository.GetBySlugAsync(slug);
        return category != null ? MapToDTO(category) : null;
    }

    public async Task<IEnumerable<CategoryDTO>> GetAllAsync()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return categories.Select(MapToDTO);
    }

    public async Task<IEnumerable<CategoryDTO>> GetActiveAsync()
    {
        var categories = await _categoryRepository.GetActiveAsync();
        return categories.Select(MapToDTO);
    }

    public async Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            ParentId = dto.ParentId,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder
        };

        var id = await _categoryRepository.CreateAsync(category);
        category.Id = id;

        return MapToDTO(category);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDTO dto)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null) return false;

        if (!string.IsNullOrEmpty(dto.Name))
            category.Name = dto.Name;
        if (dto.Description != null)
            category.Description = dto.Description;
        if (dto.ImageUrl != null)
            category.ImageUrl = dto.ImageUrl;
        if (dto.ParentId.HasValue)
            category.ParentId = dto.ParentId;
        if (dto.IsActive.HasValue)
            category.IsActive = dto.IsActive.Value;
        if (dto.SortOrder.HasValue)
            category.SortOrder = dto.SortOrder.Value;

        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }

    private static CategoryDTO MapToDTO(Category category)
    {
        return new CategoryDTO
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            ParentId = category.ParentId,
            IsActive = category.IsActive,
            SortOrder = category.SortOrder,
            ProductCount = category.ProductCount
        };
    }
}
