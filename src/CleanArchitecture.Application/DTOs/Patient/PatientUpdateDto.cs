namespace CleanArchitecture.Application.DTOs.Patient
{
    public sealed record PatientUpdateDto(string FirstName, string LastName, string? DocumentNumber, DateTime BirthDate, string? Phone, string? Email, bool IsActive = true);

}
