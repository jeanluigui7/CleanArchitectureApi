using System.Text.Json.Serialization;

namespace CleanArchitecture.Application.DTOs.Auth
{
    public sealed record AuthResultDto(
         [property: JsonPropertyName("accessToken")] string AccessToken,
         [property: JsonPropertyName("refreshToken")] string RefreshToken,
         [property: JsonPropertyName("expiresAt")] DateTime ExpiresAt
     );
}
