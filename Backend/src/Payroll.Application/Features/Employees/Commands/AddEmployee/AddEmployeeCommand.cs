using MediatR;
using Payroll.Domain.Enums;

namespace Payroll.Application.Features.Employees.Commands.AddEmployee
{
    public class AddEmployeeCommand(string fullName,
                                    string email,
                                    string jobTitle,
                                    string department,
                                    DateOnly hireDate,
                                    decimal baseMonthlySalary,
                                    EmployeeStatus? status) : IRequest<Guid>
    {
        public string FullName { get; } = fullName;
        public string Email { get; } = email;
        public string JobTitle { get; } = jobTitle;
        public string Department { get; } = department;
        public DateOnly HireDate { get; } = hireDate;
        public decimal BaseMonthlySalary { get; } = baseMonthlySalary;
        public EmployeeStatus? Status { get; } = status;
    }
}
