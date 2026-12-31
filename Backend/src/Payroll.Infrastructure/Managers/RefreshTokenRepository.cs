using Microsoft.EntityFrameworkCore;
using Payroll.Application.Contracts;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Managers
{
    public class RefreshTokenRepository(PayrollDbContext dbContext) : IRefreshTokenRepository
    {
        public Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken)
            => dbContext.RefreshTokens.FirstOrDefaultAsync(token => token.TokenHash == tokenHash, cancellationToken);

        public void Add(RefreshToken refreshToken) => dbContext.RefreshTokens.Add(refreshToken);

        public Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken)
            => dbContext.RefreshTokens
                .Where(token => token.UserId == userId && token.RevokedOn == null)
                .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedOn, now), cancellationToken);

        public async Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken)
        {
            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }
    }
}
