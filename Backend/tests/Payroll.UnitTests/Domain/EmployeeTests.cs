using Payroll.Domain.Entities;
using Payroll.Domain.Enums;

namespace Payroll.UnitTests.Domain
{
    public class EmployeeTests
    {
        private static readonly Guid UserId = Guid.NewGuid();

        [Fact]
        public void New_employee_stores_trimmed_text_and_lowercase_email()
        {
            Employee employee = CreateEmployee(fullName: "  Sara Ali ", email: " Sara.Ali@Example.COM ");

            Assert.Equal("Sara Ali", employee.FullName);
            Assert.Equal("sara.ali@example.com", employee.Email);
            Assert.Equal(UserId, employee.CreatorUserId);
            Assert.Equal(EmployeeStatus.Active, employee.Status);
        }

        [Fact]
        public void Update_changes_details_and_records_the_modifier()
        {
            Employee employee = CreateEmployee();
            Guid modifierId = Guid.NewGuid();

            employee.Update(modifierId, "New Name", "new@x.com", "Lead", "HR", new DateOnly(2025, 2, 1), 9000m, EmployeeStatus.Inactive);

            Assert.Equal("New Name", employee.FullName);
            Assert.Equal(9000m, employee.BaseMonthlySalary);
            Assert.Equal(EmployeeStatus.Inactive, employee.Status);
            Assert.Equal(modifierId, employee.ModifierUserId);
            Assert.NotNull(employee.ModifiedOn);
        }

        [Fact]
        public void Delete_is_recorded_once()
        {
            Employee employee = CreateEmployee();

            Assert.True(employee.Delete(UserId));
            Assert.False(employee.Delete(Guid.NewGuid()));
            Assert.Equal(UserId, employee.DeletingUserId);
        }

        private static Employee CreateEmployee(string fullName = "Sara Ali", string email = "sara@example.com")
            => new(UserId, fullName, email, "Developer", "IT", new DateOnly(2024, 1, 15), 5000m);
    }
}
