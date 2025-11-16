using CleanArchitecture.Application.DTOs.Materials;
using MediatR;

namespace CleanArchitecture.Application.Features.Materials.Commands.CreateProduct;

public sealed record CreateProductCommand(MaterialsCreateDto Dto) : IRequest<int>;


