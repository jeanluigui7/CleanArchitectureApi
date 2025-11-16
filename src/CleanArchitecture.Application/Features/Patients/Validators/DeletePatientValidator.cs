using CleanArchitecture.Application.Features.Patients.Commands.DeletePatients;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Patients.Validators
{
    public sealed class DeletePatientValidator : AbstractValidator<DeletePatientCommand>
    { public DeletePatientValidator() => RuleFor(x => x.Id).GreaterThan(0); }

}
