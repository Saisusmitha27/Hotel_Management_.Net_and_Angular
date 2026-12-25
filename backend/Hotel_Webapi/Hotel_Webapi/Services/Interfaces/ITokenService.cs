using HotelManagement.Entities;

namespace HotelManagement.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
