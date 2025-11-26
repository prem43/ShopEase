using ShopEase.API.DTOs;

namespace ShopEase.API.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto);
    Task<AuthResponseDTO> LoginAsync(LoginDTO dto);
    Task<AuthResponseDTO> RefreshTokenAsync(int userId);
    string GenerateJwtToken(int userId, string email, string role);
}
