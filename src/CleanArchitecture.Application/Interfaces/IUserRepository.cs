using CleanArchitecture.Domain.Entities.Auth;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<int> CreateAsync(User entity, CancellationToken ct);
        Task<User?> GetByUsernameAsync(string username, CancellationToken ct);
        Task<User?> GetByIdAsync(int id, CancellationToken ct);
        Task<IReadOnlyList<string>> GetRolesAsync(int userId, CancellationToken ct);
        Task AssignRoleAsync(int userId, string roleName, CancellationToken ct);
    }

}
