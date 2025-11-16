using CleanArchitecture.Application.DTOs.Patient;
using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Commands.CreatePatients
{
    public sealed record CreatePatientCommand(PatientCreateDto Dto) : IRequest<SecResponse>;

    public sealed record CreatedPatientVm(int Id, string? PhotoFileName, string? PhotoUrl);


}
