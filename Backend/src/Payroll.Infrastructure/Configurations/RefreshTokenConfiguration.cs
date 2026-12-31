using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        private const int Sha256HexLength = 64;

        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(token => token.Id).ValueGeneratedNever();
            builder.Property(token => token.TokenHash).HasMaxLength(Sha256HexLength);
            builder.HasIndex(token => token.TokenHash).IsUnique();

            // Makes the second of two simultaneous refreshes fail instead of creating two sessions.
            builder.Property(token => token.RevokedOn).IsConcurrencyToken();

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(token => token.UserId);
        }
    }
}
