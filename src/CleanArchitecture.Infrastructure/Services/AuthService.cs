using CleanArchitecture.Application.DTOs.Auth;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Auth;
using Dapper;

namespace CleanArchitecture.Infrastructure.Services;
public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenService _tokens;
    private readonly IDbConnectionFactory _factory;
    public AuthService(IUserRepository users, IJwtTokenService tokens, IDbConnectionFactory factory){ _users=users; _tokens=tokens; _factory=factory; }

    public async Task<AuthResultDto> RegisterAsync(AuthRegisterDto dto, CancellationToken ct)
    {
        var existing = await _users.GetByUsernameAsync(dto.Username, ct);
        if (existing is not null) throw new InvalidOperationException("Username already exists.");
        var (hash, salt, iters) = CleanArchitecture.Infrastructure.Security.PasswordHasher.Hash(dto.Password);
        var user = new User { Username = dto.Username, PasswordHash = hash, PasswordSalt = salt, Iterations = iters };
        var id = await _users.CreateAsync(user, ct); user.Id = id;
        if (dto.Roles is not null) foreach (var r in dto.Roles.Distinct(StringComparer.OrdinalIgnoreCase)) await _users.AssignRoleAsync(id, r, ct);
        var roles = await _users.GetRolesAsync(id, ct);
        var (access, exp) = _tokens.CreateAccessToken(user, roles);
        var (refresh, refreshExp) = _tokens.CreateRefreshToken();
        using var db=_factory.Create();
        await db.ExecuteAsync(new Dapper.CommandDefinition("dbo.usp_RefreshTokens_Upsert", new { UserId=id, Token=refresh, ExpiresAt=refreshExp }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        return new AuthResultDto(access, refresh, exp);
    }
    public async Task<AuthResultDto> LoginAsync(AuthLoginDto dto, CancellationToken ct)
    {
        var user = await _users.GetByUsernameAsync(dto.Username, ct) ?? throw new InvalidOperationException("Invalid credentials.");
        var ok = CleanArchitecture.Infrastructure.Security.PasswordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt, user.Iterations);
        if(!ok) throw new InvalidOperationException("Invalid credentials.");
        var roles = await _users.GetRolesAsync(user.Id, ct);
        var (access, exp) = _tokens.CreateAccessToken(user, roles);
        var (refresh, refreshExp) = _tokens.CreateRefreshToken();
        using var db=_factory.Create();
        await db.ExecuteAsync(new Dapper.CommandDefinition("dbo.usp_RefreshTokens_Upsert", new { UserId=user.Id, Token=refresh, ExpiresAt=refreshExp }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        return new AuthResultDto(access, refresh, exp);
    }
    public async Task<AuthResultDto> RefreshAsync(RefreshRequestDto dto, CancellationToken ct)
    {
        using var db=_factory.Create();
        var data = await db.QueryFirstOrDefaultAsync<(int UserId, DateTime ExpiresAt, bool Revoked)>(
            new Dapper.CommandDefinition("dbo.usp_RefreshTokens_Get", new { Token=dto.RefreshToken }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        if(data.UserId==0 || data.Revoked || data.ExpiresAt < DateTime.UtcNow) throw new InvalidOperationException("Invalid refresh token.");
        var user = await _users.GetByIdAsync(data.UserId, ct) ?? throw new InvalidOperationException("User not found.");
        var roles = await _users.GetRolesAsync(user.Id, ct);
        var (access, exp) = _tokens.CreateAccessToken(user, roles);
        var (refresh, refreshExp) = _tokens.CreateRefreshToken();
        await db.ExecuteAsync(new Dapper.CommandDefinition("dbo.usp_RefreshTokens_Upsert", new { UserId=user.Id, Token=refresh, ExpiresAt=refreshExp }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        await db.ExecuteAsync(new Dapper.CommandDefinition("dbo.usp_RefreshTokens_Revoke", new { Token=dto.RefreshToken }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
        return new AuthResultDto(access, refresh, exp);
    }
}
