using Microsoft.IdentityModel.Tokens;
using ShopEase.API.DTOs;
using ShopEase.API.Models;
using ShopEase.API.Repositories.Interfaces;
using ShopEase.API.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ShopEase.API.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO dto)
    {
        if (await _userRepository.EmailExistsAsync(dto.Email))
        {
            return new AuthResponseDTO
            {
                Success = false,
                Message = "Email already exists"
            };
        }

        var user = new User
        {
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Phone = dto.Phone,
            Role = "Customer",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var userId = await _userRepository.CreateAsync(user);
        user.Id = userId;

        var token = GenerateJwtToken(user.Id, user.Email, user.Role);

        return new AuthResponseDTO
        {
            Success = true,
            Message = "Registration successful",
            Token = token,
            User = MapToUserDTO(user)
        };
    }

    public async Task<AuthResponseDTO> LoginAsync(LoginDTO dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return new AuthResponseDTO
            {
                Success = false,
                Message = "Invalid email or password"
            };
        }

        if (!user.IsActive)
        {
            return new AuthResponseDTO
            {
                Success = false,
                Message = "Account is disabled"
            };
        }

        var token = GenerateJwtToken(user.Id, user.Email, user.Role);

        return new AuthResponseDTO
        {
            Success = true,
            Message = "Login successful",
            Token = token,
            User = MapToUserDTO(user)
        };
    }

    public async Task<AuthResponseDTO> RefreshTokenAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null || !user.IsActive)
        {
            return new AuthResponseDTO
            {
                Success = false,
                Message = "User not found or inactive"
            };
        }

        var token = GenerateJwtToken(user.Id, user.Email, user.Role);

        return new AuthResponseDTO
        {
            Success = true,
            Token = token,
            User = MapToUserDTO(user)
        };
    }

    public string GenerateJwtToken(int userId, string email, string role)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpirationInMinutes"] ?? "1440")),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserDTO MapToUserDTO(User user)
    {
        return new UserDTO
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Phone = user.Phone,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
