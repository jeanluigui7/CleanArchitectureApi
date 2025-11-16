using CleanArchitecture.Application.DTOs.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.UpdateProduct
{
    public sealed record UpdateProductCommand(int Id, MaterialsUpdateDto Dto) : IRequest<bool>;
}
