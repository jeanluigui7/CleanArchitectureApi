using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.DeleteProduct
{
    public sealed record DeleteProductCommand(int Id) : IRequest<bool>;
}
