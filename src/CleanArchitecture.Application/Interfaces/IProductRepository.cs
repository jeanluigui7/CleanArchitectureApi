using CleanArchitecture.Domain.Entities.Materials;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<int> CreateAsync(Material e, CancellationToken ct);
        Task<Material?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<Material>> GetPagedAsync(int page, int size, string? search, CancellationToken ct);
        Task<bool> UpdateAsync(Material e, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> UpdateImageAsync(int id, string fileName, string contentType, byte[] bytes, string publicUrl, CancellationToken ct);
    }
}
