using Dapper;
using System.Data;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Auth;

namespace CleanArchitecture.Infrastructure.Repositories.Auth;
public sealed class UserRepository : IUserRepository
{
    private readonly IDbConnectionFactory _factory;
    public UserRepository(IDbConnectionFactory factory)=>_factory=factory;

    public async Task<int> CreateAsync(User e, CancellationToken ct)
    {
        using var db=_factory.Create();
        return await db.ExecuteScalarAsync<int>(new CommandDefinition("dbo.usp_Users_Create",
            new { e.Username, e.PasswordHash, e.PasswordSalt, e.Iterations, e.Algorithm, e.IsActive },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct)
    {
        using var db=_factory.Create();
        return await db.QueryFirstOrDefaultAsync<User>(new CommandDefinition("dbo.usp_Users_GetByUsername", new { Username=username }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
    public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
    {
        using var db=_factory.Create();
        return await db.QueryFirstOrDefaultAsync<User>(new CommandDefinition("dbo.usp_Users_GetById", new { Id=id }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
    public async Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken ct)
    {
        using var db=_factory.Create();
        var roles= await db.QueryAsync<string>(new CommandDefinition("dbo.usp_UserRoles_GetByUserId", new { UserId=userId }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return roles.ToList();
    }
    public async Task AssignRoleAsync(int userId, string roleName, CancellationToken ct)
    {
        using var db=_factory.Create();
        await db.ExecuteAsync(new CommandDefinition("dbo.usp_UserRoles_Assign", new { UserId=userId, RoleName=roleName }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
}
