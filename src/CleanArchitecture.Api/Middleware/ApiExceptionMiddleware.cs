using CleanArchitecture.Domain.Entities.Base;
using FluentValidation;
using System.Net;
using System.Text.Json;

namespace CleanArchitecture.Api.Middleware
{
    public sealed class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;

        public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException vex)
            {
                _logger.LogWarning(vex, "Validation error on {Path}", context.Request.Path);

                var errors = vex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).ToArray());

                var baseRes = new BaseResponse<object>
                {
                    Code = 400,
                    Message = "Validación fallida.",
                    Payload = new { errors },
                    TypeMessage = MessageType.Error
                };

                var sec = new SecResponse(HttpStatusCode.BadRequest, baseRes);

                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(sec));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception on {Path}", context.Request.Path);

                var baseRes = new BaseResponse<object>
                {
                    Code = 500,
                    Message = "Ocurrió un error inesperado.",
                    TypeMessage = MessageType.Error
                };

                var sec = new SecResponse(HttpStatusCode.InternalServerError, baseRes);

                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(sec));
            }
        }
    }
}
