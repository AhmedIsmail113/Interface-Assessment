using Payroll.Domain.Entities;

namespace Payroll.UnitTests.Domain
{
    public class EmployeeDeductionTests
    {
        private static readonly Guid UserId = Guid.NewGuid();
        private static readonly DateOnly March = new(2026, 3, 1);
        private static readonly DateOnly August = new(2026, 8, 1);

        private readonly Employee employee = new(UserId, "Sara Ali", "sara@example.com", "Developer", "IT", new DateOnly(2024, 1, 15), 5000m);

        [Theory]
        [InlineData(2026, 2, false)]
        [InlineData(2026, 3, true)]
        [InlineData(2026, 8, true)]
        [InlineData(2026, 9, false)]
        public void Applies_from_first_to_last_month_inclusive(int year, int month, bool expected)
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March, August);

            Assert.Equal(expected, deduction.IsEffectiveIn(new DateOnly(year, month, 1)));
        }

        [Fact]
        public void Without_an_end_month_it_is_ongoing()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March);

            Assert.True(deduction.IsEffectiveIn(new DateOnly(2040, 1, 1)));
        }

        [Fact]
        public void Days_are_ignored_so_it_covers_whole_months()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 1));

            Assert.Equal(March, deduction.EffectiveFrom);
            Assert.Equal(March, deduction.EffectiveTo);
            Assert.True(deduction.IsEffectiveIn(new DateOnly(2026, 3, 15)));
        }

        [Fact]
        public void Ending_before_it_starts_is_rejected_and_not_added()
        {
            Assert.Throws<ArgumentException>(() => employee.AddDeduction(UserId, "Test deduction", 200m, August, March));

            Assert.Empty(employee.Deductions);
        }

        [Fact]
        public void Cannot_be_ended_before_its_first_month()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March);

            Assert.Throws<ArgumentException>(() => employee.EndDeduction(UserId, deduction.Id, March.AddMonths(-1)));

            Assert.Null(deduction.EffectiveTo);
        }

        [Fact]
        public void Ending_it_keeps_it_for_earlier_months()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March);

            Assert.True(employee.EndDeduction(UserId, deduction.Id, August));

            Assert.True(deduction.IsEffectiveIn(August));
            Assert.False(deduction.IsEffectiveIn(August.AddMonths(1)));
            Assert.Equal(UserId, deduction.ModifierUserId);
        }

        [Fact]
        public void Updating_it_changes_its_details()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March);

            Assert.True(employee.UpdateDeduction(UserId, deduction.Id, "Renamed", 250m, March, August));

            Assert.Equal("Renamed", deduction.Name);
            Assert.Equal(250m, deduction.Amount);
            Assert.Equal(August, deduction.EffectiveTo);
        }

        [Fact]
        public void Once_removed_it_never_applies_and_cannot_be_changed()
        {
            EmployeeDeduction deduction = employee.AddDeduction(UserId, "Test deduction", 200m, March);

            Assert.True(employee.RemoveDeduction(UserId, deduction.Id));

            Assert.False(deduction.IsEffectiveIn(March));
            Assert.False(employee.EndDeduction(UserId, deduction.Id, August));
            Assert.False(employee.RemoveDeduction(UserId, deduction.Id));
        }

        [Fact]
        public void Unknown_id_is_reported_as_not_found()
        {
            Assert.False(employee.UpdateDeduction(UserId, Guid.NewGuid(), "Renamed", 250m, March, null));
        }
    }
}
