using Payroll.Domain.Entities;

namespace Payroll.UnitTests.Domain
{
    public class EmployeeAllowanceTests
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
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March, August);

            Assert.Equal(expected, allowance.IsEffectiveIn(new DateOnly(year, month, 1)));
        }

        [Fact]
        public void Without_an_end_month_it_is_ongoing()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March);

            Assert.True(allowance.IsEffectiveIn(new DateOnly(2040, 1, 1)));
        }

        [Fact]
        public void Days_are_ignored_so_it_covers_whole_months()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 1));

            Assert.Equal(March, allowance.EffectiveFrom);
            Assert.Equal(March, allowance.EffectiveTo);
            Assert.True(allowance.IsEffectiveIn(new DateOnly(2026, 3, 15)));
        }

        [Fact]
        public void Ending_before_it_starts_is_rejected_and_not_added()
        {
            Assert.Throws<ArgumentException>(() => employee.AddAllowance(UserId, "Test allowance", 200m, August, March));

            Assert.Empty(employee.Allowances);
        }

        [Fact]
        public void Cannot_be_ended_before_its_first_month()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March);

            Assert.Throws<ArgumentException>(() => employee.EndAllowance(UserId, allowance.Id, March.AddMonths(-1)));

            Assert.Null(allowance.EffectiveTo);
        }

        [Fact]
        public void Ending_it_keeps_it_for_earlier_months()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March);

            Assert.True(employee.EndAllowance(UserId, allowance.Id, August));

            Assert.True(allowance.IsEffectiveIn(August));
            Assert.False(allowance.IsEffectiveIn(August.AddMonths(1)));
            Assert.Equal(UserId, allowance.ModifierUserId);
        }

        [Fact]
        public void Updating_it_changes_its_details()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March);

            Assert.True(employee.UpdateAllowance(UserId, allowance.Id, "Renamed", 250m, March, August));

            Assert.Equal("Renamed", allowance.Name);
            Assert.Equal(250m, allowance.Amount);
            Assert.Equal(August, allowance.EffectiveTo);
        }

        [Fact]
        public void Once_removed_it_never_applies_and_cannot_be_changed()
        {
            EmployeeAllowance allowance = employee.AddAllowance(UserId, "Test allowance", 200m, March);

            Assert.True(employee.RemoveAllowance(UserId, allowance.Id));

            Assert.False(allowance.IsEffectiveIn(March));
            Assert.False(employee.EndAllowance(UserId, allowance.Id, August));
            Assert.False(employee.RemoveAllowance(UserId, allowance.Id));
        }

        [Fact]
        public void Unknown_id_is_reported_as_not_found()
        {
            Assert.False(employee.UpdateAllowance(UserId, Guid.NewGuid(), "Renamed", 250m, March, null));
        }
    }
}
