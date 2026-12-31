using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Dtos.Common;
using Payroll.Domain.Entities;

namespace Payroll.Infrastructure.Managers
{
    public class JwtAccessTokenGenerator(IOptions<JwtSettings> jwtSettings) : IAccessTokenGenerator
    {
        private readonly JwtSettings _jwtSettings = jwtSettings.Value;

        public string Generate(ApplicationUser user, string role, DateTimeOffset issuedAt, DateTimeOffset expiresAt)
        {
            var claims = new List<Claim>
            {
                new(ClaimNames.UserId, user.Id.ToString()),
                new(ClaimNames.Email, user.Email!),
                new(ClaimNames.Role, role)
            };
            if (user.EmployeeId is Guid employeeId)
            {
                claims.Add(new Claim(ClaimNames.EmployeeId, employeeId.ToString()));
            }

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SigningKey));
            return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                IssuedAt = issuedAt.UtcDateTime,
                NotBefore = issuedAt.UtcDateTime,
                Expires = expiresAt.UtcDateTime,
                SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
            });
        }
    }
}
