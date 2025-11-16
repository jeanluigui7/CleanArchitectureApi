using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Commands.DeletePatients
{
    public sealed record DeletePatientCommand(int Id) : IRequest<SecResponse>;
}
