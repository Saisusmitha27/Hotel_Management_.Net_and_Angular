using Hotel_Webapi.Models;

namespace Hotel_Webapi.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
