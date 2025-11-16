using CleanArchitecture.Application.DTOs.Patient;
using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Commands.UpdatePatients
{
    public sealed record UpdatePatientCommand(int Id, PatientUpdateDto Dto) : IRequest<SecResponse>;
}
