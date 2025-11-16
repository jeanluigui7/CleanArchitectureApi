namespace CleanArchitecture.Application.DTOs.Auth
{
    public sealed record AuthRegisterDto(string Username, string Password, string[]? Roles);

}
