# Clinica
Solución **Clinica** (.NET 9) con **Startup.cs**, **CQRS/MediatR**, **Dapper** (sin EF), **JWT + Refresh**, **FluentValidation**, **AutoMapper**, **Rate limiting**, **Swagger**, **HealthChecks**, **Subida de imágenes**, y **Auditoría** con Polly a `dbo.ApiAudit`.

## Ejecutar
1) Crear DB: ejecutar `scripts/sql/create_schema.sql` en SQL Server.
2) Ajustar `src/Clinica.Api/appsettings.json` (cadena `SqlServer` y `Jwt:Key`).
3) Ejecutar:
```bash
dotnet build
dotnet run --project src/Clinica.Api
```
Swagger en `https://localhost:<puerto>/swagger` (usar header `x-api-version: 1.0`).
