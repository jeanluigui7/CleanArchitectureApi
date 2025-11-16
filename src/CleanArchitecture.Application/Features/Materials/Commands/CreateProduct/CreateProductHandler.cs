using AutoMapper;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.CreateProduct
{
    public sealed class CreateProductHandler : IRequestHandler<CreateProductCommand, int>
    {
        private readonly IProductRepository _repo; private readonly IMapper _mapper;
        public CreateProductHandler(IProductRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public Task<int> Handle(CreateProductCommand r, CancellationToken ct) => _repo.CreateAsync(_mapper.Map<Material>(r.Dto), ct);
    }
}
