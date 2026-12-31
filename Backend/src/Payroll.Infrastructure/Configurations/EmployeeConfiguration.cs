using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        private const int StatusMaxLength = 20;

        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // Ids are created by the domain. Without this, EF Core would treat new child items as existing rows.
            builder.Property(employee => employee.Id).ValueGeneratedNever();

            builder.Property(employee => employee.FullName).HasMaxLength(Employee.FullNameMaxLength);
            builder.Property(employee => employee.Email).HasMaxLength(Employee.EmailMaxLength);
            builder.Property(employee => employee.JobTitle).HasMaxLength(Employee.JobTitleMaxLength);
            builder.Property(employee => employee.Department).HasMaxLength(Employee.DepartmentMaxLength);
            builder.Property(employee => employee.Status).HasConversion<string>().HasMaxLength(StatusMaxLength);

            builder.HasIndex(employee => employee.Email)
                .IsUnique()
                .HasFilter($"\"{nameof(Employee.IsDeleted)}\" = false");

            builder.HasMany(employee => employee.Allowances)
                .WithOne()
                .HasForeignKey(allowance => allowance.EmployeeId);

            builder.HasMany(employee => employee.Deductions)
                .WithOne()
                .HasForeignKey(deduction => deduction.EmployeeId);

            builder.HasQueryFilter(employee => !employee.IsDeleted);
        }
    }
}
