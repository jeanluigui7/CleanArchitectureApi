using CleanArchitecture.Domain.Entities.Patient;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IPatientRepository
    {
        Task<int> CreateAsync(Patient e, CancellationToken ct);
        Task<Patient?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<Patient>> GetPagedAsync(int page, int size, string? search, CancellationToken ct);
        Task<bool> UpdateAsync(Patient e, CancellationToken ct);
        Task<bool> DeleteAsync(int id, CancellationToken ct);
        Task<bool> UpdatePhotoAsync(int id, string fileName, string url, byte[]? content, string? contentType, CancellationToken ct);

    }
}
