using System.Data;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Materials;
using Dapper;

namespace CleanArchitecture.Infrastructure.Repositories.Materials
{
    public sealed class MaterialRepository : IProductRepository
    {
        private readonly IDbConnectionFactory _factory;
        public MaterialRepository(IDbConnectionFactory factory) => _factory = factory;

        public async Task<int> CreateAsync(Material e, CancellationToken ct)
        {
            using var db = _factory.Create();
            return await db.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "dbo.usp_Products_Create",
                    new
                    {
                        e.Name,
                        e.Description,
                        e.Price,
                        e.Stock,
                        e.IsActive
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
        }

        public async Task<Material?> GetByIdAsync(int id, CancellationToken ct)
        {
            using var db = _factory.Create();
            return await db.QueryFirstOrDefaultAsync<Material>(
                new CommandDefinition(
                    "dbo.usp_Products_GetById",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
        }

        // Nota: si tu interfaz devuelve lista simple, dejamos lista simple. 
        // Si quieres total para paginación, ver SP más abajo (devuelve 2 resultsets).
        public async Task<IReadOnlyList<Material>> GetPagedAsync(int page, int size, string? search, CancellationToken ct)
        {
            using var db = _factory.Create();
            // Usamos solo el primer resultset (items). El SP también devuelve TotalCount por si luego cambias la firma.
            using var multi = await db.QueryMultipleAsync(
                new CommandDefinition(
                    "dbo.usp_Products_GetPaged",
                    new { Page = page, PageSize = size, Search = search },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));

            var items = (await multi.ReadAsync<Material>()).ToList();
            // var total = await multi.ReadFirstAsync<int>(); // si cambias la firma a PagedResult, úsalo
            return items;
        }

        public async Task<bool> UpdateAsync(Material e, CancellationToken ct)
        {
            using var db = _factory.Create();
            var rows = await db.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_Products_Update",
                    new
                    {
                        e.Id,
                        e.Name,
                        e.Description,
                        e.Price,
                        e.Stock,
                        e.IsActive
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            using var db = _factory.Create();
            var rows = await db.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_Products_Delete",
                    new { Id = id },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
            return rows > 0;
        }

        public async Task<bool> UpdateImageAsync(int id, string fileName, string contentType, byte[] bytes, string publicUrl, CancellationToken ct)
        {
            using var db = _factory.Create();
            var rows = await db.ExecuteAsync(
                new CommandDefinition(
                    "dbo.usp_Products_UpdateImage",
                    new
                    {
                        Id = id,
                        FileName = fileName,
                        ContentType = contentType,
                        Content = bytes,
                        Url = publicUrl
                    },
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: ct));
            return rows > 0;
        }
    }
}
