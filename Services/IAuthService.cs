using AddisEats.Api.Common;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;

namespace AddisEats.Api.Services;

public interface IAuthService
{
    Result<User> Register(RegisterRequest req);
    Result<TokenResponse> Login(LoginRequest req);
    Result<TokenResponse> Refresh(string refreshToken);
    void Logout(string refreshToken);
    User? GetById(int id);
}
