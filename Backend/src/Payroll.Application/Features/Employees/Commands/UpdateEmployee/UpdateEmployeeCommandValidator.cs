using FluentValidation;
using Payroll.Domain.Entities;

namespace Payroll.Application.Features.Employees.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
    {
        public UpdateEmployeeCommandValidator(TimeProvider timeProvider)
        {
            RuleFor(command => command.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(Employee.FullNameMaxLength).WithMessage("Full name cannot exceed {MaxLength} characters.");

            RuleFor(command => command.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Email is required.")
                .MaximumLength(Employee.EmailMaxLength).WithMessage("Email cannot exceed {MaxLength} characters.")
                .Matches(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$").WithMessage("Email is not in a valid format.");

            RuleFor(command => command.JobTitle)
                .NotEmpty().WithMessage("Job title is required.")
                .MaximumLength(Employee.JobTitleMaxLength).WithMessage("Job title cannot exceed {MaxLength} characters.");

            RuleFor(command => command.Department)
                .NotEmpty().WithMessage("Department is required.")
                .MaximumLength(Employee.DepartmentMaxLength).WithMessage("Department cannot exceed {MaxLength} characters.");

            RuleFor(command => command.HireDate)
                .NotEmpty().WithMessage("Hire date is required.")
                .Must(hireDate => hireDate <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime)).WithMessage("Hire date cannot be in the future.");

            RuleFor(command => command.BaseMonthlySalary)
                .GreaterThan(0).WithMessage("Base monthly salary must be greater than 0.")
                .PrecisionScale(18, 2, true).WithMessage("Base monthly salary cannot have more than 2 decimal places or 16 whole digits.");

            RuleFor(command => command.Status)
                .NotNull().WithMessage("Status is required.")
                .IsInEnum().WithMessage("Status must be Active or Inactive.");
        }
    }
}
