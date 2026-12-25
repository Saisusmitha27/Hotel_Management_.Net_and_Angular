using HotelManagement.DTOs.Auth;

namespace HotelManagement.Interfaces;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    Task<UserResponseDto?> GetCurrentUserAsync(int userId);
}
