namespace CleanArchitecture.Application.DTOs.Materials
{
    public sealed record MaterialsCreateDto(string Name, string? Description, decimal Price, int Stock, bool IsActive = true);

}
