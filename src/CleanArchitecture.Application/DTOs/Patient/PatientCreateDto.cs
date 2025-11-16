using Microsoft.AspNetCore.Http;

namespace CleanArchitecture.Application.DTOs.Patient
{
    public sealed record PatientCreateDto(IFormFile? PhotoFile, string Photo, string FirstName, string LastName, string? DocumentNumber, DateTime BirthDate, string? Phone, string? Email, bool IsActive = true);

}
