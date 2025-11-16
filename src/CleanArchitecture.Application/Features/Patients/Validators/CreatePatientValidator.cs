using CleanArchitecture.Application.Features.Patients.Commands.CreatePatients;
using FluentValidation;

namespace CleanArchitecture.Application.Features.Patients.Validators
{
    public sealed class CreatePatientValidator : AbstractValidator<CreatePatientCommand>
    {
        public CreatePatientValidator()
        {
            RuleFor(x => x.Dto.FirstName)
                .NotEmpty().WithMessage("El nombre es obligatorio.")
                .MaximumLength(80).WithMessage("El nombre debe tener como máximo 80 caracteres.")
                .WithName("Nombre");

            RuleFor(x => x.Dto.LastName)
                .NotEmpty().WithMessage("El apellido es obligatorio.")
                .MaximumLength(120).WithMessage("El apellido debe tener como máximo 120 caracteres.")
                .WithName("Apellido");

            RuleFor(x => x.Dto.BirthDate)
                .LessThan(DateTime.Today)
                .WithMessage("La fecha de nacimiento debe ser menor a {ComparisonValue:dd/MM/yyyy}.")
                .WithName("Fecha de Nacimiento");

            RuleFor(x => x.Dto.Email)
                .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Dto.Email))
                .WithMessage("El email no tiene un formato válido.")
                .WithName("Email");
        }
    }
}
