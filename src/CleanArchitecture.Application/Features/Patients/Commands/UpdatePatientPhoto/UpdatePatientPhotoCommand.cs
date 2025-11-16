using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Commands.UpdatePatientPhoto
{
    public sealed record UpdatePatientPhotoCommand(
        int PatientId,
        string FileName,
        string Url,
        byte[]? Content,
        string? ContentType
    ) : IRequest<SecResponse>;
}
