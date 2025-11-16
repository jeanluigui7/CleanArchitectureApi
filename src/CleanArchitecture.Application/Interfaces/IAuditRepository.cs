namespace CleanArchitecture.Application.Interfaces
{
    public interface IAuditRepository
    {
        Task LogAsync(ApiAuditEntry entry, CancellationToken ct);
    }
    public sealed record ApiAuditEntry(string TraceId, string Path, string Method, int StatusCode, string? UserName, string? Roles, string? RequestBody, string? ResponseBody, string? ErrorMessage, string? ErrorStack, long DurationMs);

}
