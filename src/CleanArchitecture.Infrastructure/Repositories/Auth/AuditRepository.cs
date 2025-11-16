using CleanArchitecture.Application.Interfaces;
using Dapper;

namespace CleanArchitecture.Infrastructure.Repositories.Auth;
public sealed class AuditRepository : IAuditRepository
{
    private readonly IDbConnectionFactory _factory;
    public AuditRepository(IDbConnectionFactory factory)=>_factory=factory;

    public async Task LogAsync(ApiAuditEntry e, CancellationToken ct)
    {
        const string proc = "dbo.usp_ApiAudit_Insert";
        using var db = _factory.Create();
        await db.ExecuteAsync(new CommandDefinition(proc, new {
            e.TraceId, e.Path, e.Method, e.StatusCode, e.UserName, e.Roles, e.RequestBody, e.ResponseBody, e.ErrorMessage, e.ErrorStack, e.DurationMs
        }, commandType: System.Data.CommandType.StoredProcedure, cancellationToken: ct));
    }
}
