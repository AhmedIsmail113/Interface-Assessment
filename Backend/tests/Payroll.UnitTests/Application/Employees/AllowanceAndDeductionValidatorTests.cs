using FluentValidation.Results;
using Payroll.Application.Features.Employees.Commands.AddAllowance;
using Payroll.Application.Features.Employees.Commands.AddDeduction;
using Payroll.Application.Features.Employees.Commands.UpdateAllowance;
using Payroll.Application.Features.Employees.Commands.UpdateDeduction;

namespace Payroll.UnitTests.Application.Employees
{
    /// <summary>The four commands have the same field rules, so every case is checked against all of them.</summary>
    public class AllowanceAndDeductionValidatorTests
    {
        private static readonly DateOnly March = new(2026, 3, 1);

        private readonly AddAllowanceCommandValidator addAllowanceValidator = new();
        private readonly UpdateAllowanceCommandValidator updateAllowanceValidator = new();
        private readonly AddDeductionCommandValidator addDeductionValidator = new();
        private readonly UpdateDeductionCommandValidator updateDeductionValidator = new();

        [Fact]
        public void Valid_values_are_accepted()
        {
            AssertValid(Validate("Housing", 0.01m, March, null));
            AssertValid(Validate(new string('a', 100), 2000m, March, March));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("  ")]
        public void Name_is_required(string? name) => AssertError("Name is required.", Validate(name, 100m, March, null));

        [Fact]
        public void Name_cannot_have_101_characters()
            => AssertError("Name cannot exceed 100 characters.", Validate(new string('a', 101), 100m, March, null));

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Amount_must_be_greater_than_zero(int amount)
            => AssertError("Amount must be greater than 0.", Validate("Housing", amount, March, null));

        [Fact]
        public void Amount_cannot_have_three_decimals()
            => AssertError("Amount cannot have more than 2 decimal places or 16 whole digits.", Validate("Housing", 1.001m, March, null));

        [Fact]
        public void Effective_from_is_required()
            => AssertError("Effective from is required.", Validate("Housing", 100m, default, null));

        [Fact]
        public void Effective_to_cannot_be_before_effective_from()
            => AssertError("Effective to cannot be before effective from.", Validate("Housing", 100m, March, March.AddMonths(-1)));

        private static void AssertValid(ValidationResult[] results) => Assert.All(results, result => Assert.True(result.IsValid));

        private static void AssertError(string expectedMessage, ValidationResult[] results)
            => Assert.All(results, result => Assert.Equal(expectedMessage, Assert.Single(result.Errors).ErrorMessage));

        private ValidationResult[] Validate(string? name, decimal amount, DateOnly effectiveFrom, DateOnly? effectiveTo)
            =>
            [
                addAllowanceValidator.Validate(new AddAllowanceCommand(Guid.NewGuid(), name!, amount, effectiveFrom, effectiveTo)),
                updateAllowanceValidator.Validate(new UpdateAllowanceCommand(Guid.NewGuid(), Guid.NewGuid(), name!, amount, effectiveFrom, effectiveTo)),
                addDeductionValidator.Validate(new AddDeductionCommand(Guid.NewGuid(), name!, amount, effectiveFrom, effectiveTo)),
                updateDeductionValidator.Validate(new UpdateDeductionCommand(Guid.NewGuid(), Guid.NewGuid(), name!, amount, effectiveFrom, effectiveTo))
            ];
    }
}
