using CleanArchitecture.Application.Features.Materials.Queries.GetProduct;
using CleanArchitecture.Application.Features.Materials.Queries.GetProductsPaged;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Materials.Validators
{
    public sealed class GetProductByIdValidator : AbstractValidator<GetProductByIdQuery> { public GetProductByIdValidator() => RuleFor(x => x.Id).GreaterThan(0); }
    public sealed class GetProductsPagedValidator : AbstractValidator<GetProductsPagedQuery>
    { public GetProductsPagedValidator() { RuleFor(x => x.Page).GreaterThan(0); RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(200); } }

}
