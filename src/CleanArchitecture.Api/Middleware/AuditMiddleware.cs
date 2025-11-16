using CleanArchitecture.Application.Interfaces;
using Polly;
using System.Diagnostics;
using System.Security.Claims;

namespace CleanArchitecture.Api.Middleware;

public sealed class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditMiddleware> _logger;
    public AuditMiddleware(RequestDelegate next, ILogger<AuditMiddleware> logger){ _next=next; _logger=logger; }

    public async Task Invoke(HttpContext ctx, IAuditRepository auditRepo)
    {
        var sw = Stopwatch.StartNew();
        string? respBody = null; string? errorMsg = null; string? errorStack = null;
        var user = ctx.User?.Identity?.Name ?? ctx.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        var roles = string.Join(",", ctx.User?.FindAll(ClaimTypes.Role).Select(r=>r.Value) ?? Array.Empty<string>());

        // Capture response
        var originalBody = ctx.Response.Body;
        using var memStream = new MemoryStream();
        ctx.Response.Body = memStream;

        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            errorMsg = ex.Message; errorStack = ex.ToString();
            ctx.Response.StatusCode = 500;
            _logger.LogError(ex, "Unhandled error on {Path}", ctx.Request.Path);
        }
        finally
        {
            sw.Stop();
            memStream.Seek(0, SeekOrigin.Begin);
            using var reader = new StreamReader(memStream);
            respBody = await reader.ReadToEndAsync();
            memStream.Seek(0, SeekOrigin.Begin);
            await memStream.CopyToAsync(originalBody);
            ctx.Response.Body = originalBody;

            if (!string.IsNullOrWhiteSpace(respBody) && respBody.Length > 2048) respBody = respBody[..2048];

            var entry = new ApiAuditEntry(
                ctx.TraceIdentifier, ctx.Request.Path, ctx.Request.Method, ctx.Response.StatusCode,
                user, roles, null, respBody, errorMsg, errorStack, sw.ElapsedMilliseconds);

            var retry = Policy.Handle<Exception>().WaitAndRetryAsync(3, i => TimeSpan.FromMilliseconds(200*i));
            await retry.ExecuteAsync(ct => auditRepo.LogAsync(entry, ct), ctx.RequestAborted);
        }
    }
}
