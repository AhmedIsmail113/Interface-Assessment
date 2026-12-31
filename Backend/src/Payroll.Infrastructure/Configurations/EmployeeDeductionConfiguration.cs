using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Configurations
{
    public class EmployeeDeductionConfiguration : IEntityTypeConfiguration<EmployeeDeduction>
    {
        public void Configure(EntityTypeBuilder<EmployeeDeduction> builder)
        {
            builder.Property(deduction => deduction.Id).ValueGeneratedNever();
            builder.Property(deduction => deduction.Name).HasMaxLength(EmployeeDeduction.NameMaxLength);
            builder.HasQueryFilter(deduction => !deduction.IsDeleted);
        }
    }
}
