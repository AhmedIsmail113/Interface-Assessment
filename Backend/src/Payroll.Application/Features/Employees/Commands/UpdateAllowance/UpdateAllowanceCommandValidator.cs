using FluentValidation;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.UpdateAllowance
{
    public class UpdateAllowanceCommandValidator : AbstractValidator<UpdateAllowanceCommand>
    {
        public UpdateAllowanceCommandValidator()
        {
            RuleFor(command => command.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(EmployeeAllowance.NameMaxLength).WithMessage("Name cannot exceed {MaxLength} characters.");

            RuleFor(command => command.Amount)
                .GreaterThan(0).WithMessage("Amount must be greater than 0.")
                .PrecisionScale(18, 2, true).WithMessage("Amount cannot have more than 2 decimal places or 16 whole digits.");

            RuleFor(command => command.EffectiveFrom)
                .NotEmpty().WithMessage("Effective from is required.");

            RuleFor(command => command.EffectiveTo)
                .GreaterThanOrEqualTo(command => command.EffectiveFrom).WithMessage("Effective to cannot be before effective from.");
        }
    }
}
