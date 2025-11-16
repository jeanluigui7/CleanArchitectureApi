using CleanArchitecture.Domain.Entities.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Queries.GetProductsPaged
{
    public sealed record GetProductsPagedQuery(int Page, int PageSize, string? Search) : IRequest<IReadOnlyList<Material>>;
}
