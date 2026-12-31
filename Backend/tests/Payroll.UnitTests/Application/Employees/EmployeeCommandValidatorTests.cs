using System.Globalization;
using FluentValidation.Results;
using Payroll.Application.Features.Employees.Commands.AddEmployee;
using Payroll.Application.Features.Employees.Commands.UpdateEmployee;
using Payroll.Domain.Enums;
using Payroll.UnitTests.TestSupport;

namespace Payroll.UnitTests.Application.Employees
{
    /// <summary>Add and update have the same field rules, so every case is checked against both.</summary>
    public class EmployeeCommandValidatorTests
    {
        private static readonly DateOnly Today = new(2026, 3, 10);

        private readonly AddEmployeeCommandValidator addValidator;
        private readonly UpdateEmployeeCommandValidator updateValidator;

        public EmployeeCommandValidatorTests()
        {
            var timeProvider = new FixedTimeProvider(new DateTimeOffset(Today, new TimeOnly(9, 0), TimeSpan.Zero));
            addValidator = new AddEmployeeCommandValidator(timeProvider);
            updateValidator = new UpdateEmployeeCommandValidator(timeProvider);
        }

        [Fact]
        public void Valid_employee_is_accepted() => AssertValid();

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Required_text_cannot_be_empty(string? value)
        {
            AssertError("Full name is required.", fullName: value);
            AssertError("Email is required.", email: value);
            AssertError("Job title is required.", jobTitle: value);
            AssertError("Department is required.", department: value);
        }

        [Fact]
        public void Full_name_can_have_100_characters_but_not_101()
        {
            AssertValid(fullName: new string('a', 100));
            AssertError("Full name cannot exceed 100 characters.", fullName: new string('a', 101));
        }

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("sara@example")]
        [InlineData("@example.com")]
        [InlineData("sara ali@example.com")]
        public void Email_must_have_a_valid_format(string email) => AssertError("Email is not in a valid format.", email: email);

        [Fact]
        public void Hire_date_can_be_today_but_not_tomorrow()
        {
            AssertValid(hireDate: Today);
            AssertError("Hire date cannot be in the future.", hireDate: Today.AddDays(1));
        }

        [Fact]
        public void Hire_date_is_required() => AssertError("Hire date is required.", hireDate: default(DateOnly));

        [Theory]
        [InlineData("0")]
        [InlineData("-0.01")]
        public void Salary_must_be_greater_than_zero(string salary)
            => AssertError("Base monthly salary must be greater than 0.", salary: ParseMoney(salary));

        [Fact]
        public void Salary_can_have_two_decimals_but_not_three()
        {
            AssertValid(salary: 0.01m);
            AssertError("Base monthly salary cannot have more than 2 decimal places or 16 whole digits.", salary: 100.001m);
        }

        [Fact]
        public void Status_must_be_active_or_inactive()
        {
            AssertValid(status: EmployeeStatus.Inactive);
            AssertError("Status must be Active or Inactive.", status: (EmployeeStatus)99);
        }

        [Fact]
        public void Status_is_required()
        {
            var command = new AddEmployeeCommand("Sara Ali", "sara@example.com", "Developer", "IT", Today, 5000m, null);

            Assert.Equal("Status is required.", Assert.Single(addValidator.Validate(command).Errors).ErrorMessage);
        }

        private void AssertValid(string? fullName = "Sara Ali", DateOnly? hireDate = null, decimal salary = 5000m, EmployeeStatus status = EmployeeStatus.Active)
            => Assert.All(Validate(fullName, "sara@example.com", "Developer", "IT", hireDate ?? Today, salary, status), result => Assert.True(result.IsValid));

        private void AssertError(string expectedMessage,
                                 string? fullName = "Sara Ali",
                                 string? email = "sara@example.com",
                                 string? jobTitle = "Developer",
                                 string? department = "IT",
                                 DateOnly? hireDate = null,
                                 decimal salary = 5000m,
                                 EmployeeStatus status = EmployeeStatus.Active)
            => Assert.All(Validate(fullName, email, jobTitle, department, hireDate ?? Today, salary, status),
                          result => Assert.Equal(expectedMessage, Assert.Single(result.Errors).ErrorMessage));

        private ValidationResult[] Validate(string? fullName, string? email, string? jobTitle, string? department, DateOnly hireDate, decimal salary, EmployeeStatus status)
            =>
            [
                addValidator.Validate(new AddEmployeeCommand(fullName!, email!, jobTitle!, department!, hireDate, salary, status)),
                updateValidator.Validate(new UpdateEmployeeCommand(Guid.NewGuid(), fullName!, email!, jobTitle!, department!, hireDate, salary, status))
            ];

        private static decimal ParseMoney(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
    }
}
