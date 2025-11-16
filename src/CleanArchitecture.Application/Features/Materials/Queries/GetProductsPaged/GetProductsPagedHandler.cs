using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Queries.GetProductsPaged
{
    public sealed class GetProductsPagedHandler : IRequestHandler<GetProductsPagedQuery, IReadOnlyList<Material>>
    { private readonly IProductRepository _r; public GetProductsPagedHandler(IProductRepository r) => _r = r; public Task<IReadOnlyList<Material>> Handle(GetProductsPagedQuery q, CancellationToken ct) => _r.GetPagedAsync(q.Page, q.PageSize, q.Search, ct); }

}
