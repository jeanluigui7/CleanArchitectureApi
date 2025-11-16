using CleanArchitecture.Application.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.DeleteProduct
{
    public sealed class DeleteProductHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IProductRepository _repo; public DeleteProductHandler(IProductRepository repo) => _repo = repo;
        public Task<bool> Handle(DeleteProductCommand r, CancellationToken ct) => _repo.DeleteAsync(r.Id, ct);
    }
}
