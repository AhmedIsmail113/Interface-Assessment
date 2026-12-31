using Payroll.Domain.Entities;

namespace Payroll.Application.Contracts
{
    public interface IAccessTokenGenerator
    {
        string Generate(ApplicationUser user, string role, DateTimeOffset issuedAt, DateTimeOffset expiresAt);
    }
}
