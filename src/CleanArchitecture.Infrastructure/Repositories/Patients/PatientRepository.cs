using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Patient;
using Dapper;
using System;
using System.Data;

namespace CleanArchitecture.Infrastructure.Repositories.Patients;
public sealed class PatientRepository : IPatientRepository
{
    private readonly IDbConnectionFactory _factory;
    public PatientRepository(IDbConnectionFactory factory)=>_factory=factory;

    public async Task<int> CreateAsync(Patient e, CancellationToken ct)
    {
        using var db = _factory.Create();
        return await db.ExecuteScalarAsync<int>(new CommandDefinition("dbo.usp_Patients_Create",
            new { e.FirstName, e.LastName, e.DocumentNumber, e.BirthDate, e.Phone, e.Email, e.IsActive },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
    public async Task<Patient?> GetByIdAsync(int id, CancellationToken ct)
    {
        using var db = _factory.Create();
        return await db.QueryFirstOrDefaultAsync<Patient>(new CommandDefinition("dbo.usp_Patients_GetById", new { Id=id }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
    }
    public async Task<IReadOnlyList<Patient>> GetPagedAsync(int page, int size, string? search, CancellationToken ct)
    {
        using var db = _factory.Create();
        var list = await db.QueryAsync<Patient>(new CommandDefinition("dbo.usp_Patients_GetPaged", new { Page=page, PageSize=size, Search=search }, commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return list.ToList();
    }
    public async Task<bool> UpdateAsync(Patient e, CancellationToken ct)
    {
        using var db = _factory.Create();
        var rows = await db.ExecuteScalarAsync<int>(new CommandDefinition("dbo.usp_Patients_Update",
            new { e.Id, e.FirstName, e.LastName, e.DocumentNumber, e.BirthDate, e.Phone, e.Email, e.IsActive },
            commandType: CommandType.StoredProcedure, cancellationToken: ct));
        return rows>0;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        using var db = _factory.Create();
        var rows = await db.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "dbo.usp_Patients_Delete",
                new { Id = id },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));
        return rows>0;
    }
    public async Task<bool> UpdatePhotoAsync(int id, string fileName, string url, byte[]? content, string? contentType, CancellationToken ct)
    {
        using var db = _factory.Create();
        var affected = await db.ExecuteScalarAsync<int>(
            new CommandDefinition(
                "dbo.usp_Patients_UpdatePhoto",
                new { Id = id, FileName = fileName, Url = url, Content = content, ContentType = contentType },
                commandType: CommandType.StoredProcedure,
                cancellationToken: ct));

        return affected > 0;
    }


}
