using CleanArchitecture.Application.Features.Patients.Queries.GetPatients;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Patients.Validators
{
    public sealed class GetPatientByIdValidator : AbstractValidator<GetPatientByIdQuery> { public GetPatientByIdValidator() => RuleFor(x => x.Id).GreaterThan(0); }

}
