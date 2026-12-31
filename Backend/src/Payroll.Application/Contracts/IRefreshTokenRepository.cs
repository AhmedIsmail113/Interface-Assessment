using Payroll.Domain.Entities;

namespace Payroll.Application.Contracts
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken cancellationToken);

        void Add(RefreshToken refreshToken);

        Task RevokeAllForUserAsync(Guid userId, DateTimeOffset now, CancellationToken cancellationToken);

        /// <summary>Returns false when another request revoked the same token first.</summary>
        Task<bool> TrySaveChangesAsync(CancellationToken cancellationToken);
    }
}
