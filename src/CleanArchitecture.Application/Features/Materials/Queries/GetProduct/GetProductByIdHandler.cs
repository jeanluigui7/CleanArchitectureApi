using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Queries.GetProduct
{
    public sealed class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Material?>
    { private readonly IProductRepository _r; public GetProductByIdHandler(IProductRepository r) => _r = r; public Task<Material?> Handle(GetProductByIdQuery q, CancellationToken ct) => _r.GetByIdAsync(q.Id, ct); }

}
