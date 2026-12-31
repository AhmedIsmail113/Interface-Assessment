using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Configurations
{
    public class EmployeeAllowanceConfiguration : IEntityTypeConfiguration<EmployeeAllowance>
    {
        public void Configure(EntityTypeBuilder<EmployeeAllowance> builder)
        {
            builder.Property(allowance => allowance.Id).ValueGeneratedNever();
            builder.Property(allowance => allowance.Name).HasMaxLength(EmployeeAllowance.NameMaxLength);
            builder.HasQueryFilter(allowance => !allowance.IsDeleted);
        }
    }
}
