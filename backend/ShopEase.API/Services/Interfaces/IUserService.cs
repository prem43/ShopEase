using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IUserService
{
    Task<UserDTO?> GetByIdAsync(int id);
    Task<IEnumerable<UserDTO>> GetAllAsync();
    Task<bool> UpdateAsync(int id, UpdateUserDTO dto);
    Task<bool> ChangePasswordAsync(int id, ChangePasswordDTO dto);
    Task<bool> DeleteAsync(int id);
}
