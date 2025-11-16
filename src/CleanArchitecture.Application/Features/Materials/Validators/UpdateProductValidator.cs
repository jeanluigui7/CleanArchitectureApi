using CleanArchitecture.Application.Features.Materials.Commands.UpdateProduct;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Materials.Validators
{
    public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductValidator() { RuleFor(x => x.Id).GreaterThan(0); RuleFor(x => x.Dto.Name).NotEmpty().MaximumLength(120); RuleFor(x => x.Dto.Price).GreaterThanOrEqualTo(0); RuleFor(x => x.Dto.Stock).GreaterThanOrEqualTo(0); }
    }

}
