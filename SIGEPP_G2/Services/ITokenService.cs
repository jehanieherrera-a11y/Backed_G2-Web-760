using SIGEPP_G2.Models;

namespace SIGEPP_G2.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(AppUser user);
}