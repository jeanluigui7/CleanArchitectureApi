using CleanArchitecture.Application.Features.Materials.Commands.DeleteProduct;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Materials.Validators
{
    public sealed class DeleteProductValidator : AbstractValidator<DeleteProductCommand>
    { public DeleteProductValidator() => RuleFor(x => x.Id).GreaterThan(0); }
}
