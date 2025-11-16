using CleanArchitecture.Domain.Entities.Base;
using MediatR;

namespace CleanArchitecture.Application.Features.Patients.Queries.GetPatientsPaged
{
    public sealed record GetPatientsPagedQuery(int Page, int PageSize, string? Search) : IRequest<SecResponse>;

}
