using AutoMapper;
using CleanArchitecture.Application.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.UpdateProduct
{
    public sealed class UpdateProductHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IProductRepository _repo; private readonly IMapper _mapper;
        public UpdateProductHandler(IProductRepository repo, IMapper mapper) { _repo = repo; _mapper = mapper; }
        public async Task<bool> Handle(UpdateProductCommand r, CancellationToken ct)
        {
            var current = await _repo.GetByIdAsync(r.Id, ct);
            if (current is null) return false;
            _mapper.Map(r.Dto, current);
            return await _repo.UpdateAsync(current, ct);
        }
    }
}
