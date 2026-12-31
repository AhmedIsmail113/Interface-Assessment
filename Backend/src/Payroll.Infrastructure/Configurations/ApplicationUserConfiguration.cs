using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasOne<Employee>()
                .WithOne()
                .HasForeignKey<ApplicationUser>(user => user.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
