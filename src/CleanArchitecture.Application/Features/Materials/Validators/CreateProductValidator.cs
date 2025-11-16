using CleanArchitecture.Application.Features.Materials.Commands.CreateProduct;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Materials.Validators
{
    public sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductValidator() { RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(120); RuleFor(x => x.Dto.Price).GreaterThanOrEqualTo(0); RuleFor(x => x.Dto.Stock).GreaterThanOrEqualTo(0); }
    }
}
