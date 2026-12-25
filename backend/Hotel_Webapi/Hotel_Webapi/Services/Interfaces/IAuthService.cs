using Hotel_Webapi.DTOs.Auth;

namespace Hotel_Webapi.Services.Interfaces;

public interface IAuthService
{
    Task<UserResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<LoginResponseDto> LoginAsync(LoginRequestDto request);

    Task<UserResponseDto?> GetCurrentUserAsync(int userId);
}
