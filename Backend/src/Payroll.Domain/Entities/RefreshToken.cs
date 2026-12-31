using Payroll.Domain.Common;

namespace Payroll.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public RefreshToken(Guid userId, string tokenHash, DateTimeOffset createdOn, DateTimeOffset expiresOn)
        {
            UserId = userId;
            TokenHash = tokenHash;
            CreatedOn = createdOn;
            ExpiresOn = expiresOn;
        }

        private RefreshToken()
        {
        }

        public Guid UserId { get; private set; }

        /// <summary>Only the hash is stored, so a leaked database does not expose usable tokens.</summary>
        public string TokenHash { get; private set; } = null!;

        public DateTimeOffset CreatedOn { get; private set; }
        public DateTimeOffset ExpiresOn { get; private set; }
        public DateTimeOffset? RevokedOn { get; private set; }

        public bool IsRevoked => RevokedOn is not null;

        public bool IsExpired(DateTimeOffset now) => ExpiresOn <= now;

        public void Revoke(DateTimeOffset now) => RevokedOn ??= now;
    }
}
