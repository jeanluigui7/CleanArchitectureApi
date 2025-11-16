using CleanArchitecture.Application.Features.Patients.Commands.UpdatePatients;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Patients.Validators
{
    public sealed class UpdatePatientValidator : AbstractValidator<UpdatePatientCommand>
    { public UpdatePatientValidator() { RuleFor(x => x.Id).GreaterThan(0); RuleFor(x => x.Dto.FirstName).NotEmpty(); RuleFor(x => x.Dto.LastName).NotEmpty(); } }
}
