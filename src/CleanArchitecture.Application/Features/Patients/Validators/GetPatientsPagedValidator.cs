using CleanArchitecture.Application.Features.Patients.Queries.GetPatientsPaged;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Patients.Validators
{
    public sealed class GetPatientsPagedValidator : AbstractValidator<GetPatientsPagedQuery> { public GetPatientsPagedValidator() { RuleFor(x => x.Page).GreaterThan(0); RuleFor(x => x.PageSize).GreaterThan(0).LessThanOrEqualTo(200); } }

}
