namespace CleanArchitecture.Domain.Entities.Materials;
public sealed class Material
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? ImageFileName { get; set; }
    public string? ImageContentType { get; set; }
    public byte[]? ImageContent { get; set; }
    public string? ImageUrl { get; set; }
}
