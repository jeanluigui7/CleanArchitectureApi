using CleanArchitecture.Application.DTOs.Auth;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(AuthRegisterDto dto, CancellationToken ct);
        Task<AuthResultDto> LoginAsync(AuthLoginDto dto, CancellationToken ct);
        Task<AuthResultDto> RefreshAsync(RefreshRequestDto dto, CancellationToken ct);
    }
}
