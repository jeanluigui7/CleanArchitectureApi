using CleanArchitecture.Domain.Entities.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Queries.GetProduct
{
    public sealed record GetProductByIdQuery(int Id) : IRequest<Material?>;
}
