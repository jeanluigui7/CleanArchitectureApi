using Microsoft.AspNetCore.Http;

namespace CleanArchitecture.Domain.Entities.Patient;
public sealed class Patient
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public DateTime BirthDate { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public IFormFile? PhotoFile { get; set; }
    public string? PhotoFileName { get; set; }
    public string? PhotoUrl { get; set; }
    public string? PhotoContentType { get; set; }
}
