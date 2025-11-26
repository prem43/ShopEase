using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface ICategoryService
{
    Task<CategoryDTO?> GetByIdAsync(int id);
    Task<CategoryDTO?> GetBySlugAsync(string slug);
    Task<IEnumerable<CategoryDTO>> GetAllAsync();
    Task<IEnumerable<CategoryDTO>> GetActiveAsync();
    Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto);
    Task<bool> UpdateAsync(int id, UpdateCategoryDTO dto);
    Task<bool> DeleteAsync(int id);
}
