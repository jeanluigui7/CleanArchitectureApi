using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Queries.GetPatients
{
    public sealed record GetPatientByIdQuery(int Id) : IRequest<SecResponse>;
}
