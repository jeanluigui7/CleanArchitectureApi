using CleanArchitecture.Domain.Entities.Auth;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IJwtTokenService
    {
        (string accessToken, DateTime expires) CreateAccessToken(User user, IReadOnlyList<string> roles);
        (string refreshToken, DateTime expires) CreateRefreshToken();
    }

}
