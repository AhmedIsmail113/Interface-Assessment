using MediatR;
using Payroll.Dtos.Users;

namespace Payroll.Application.Features.Users.Commands.RefreshTokens
{
    public class RefreshTokenCommand(string? refreshToken) : IRequest<UserTokenDto>
    {
        public string? RefreshToken { get; } = refreshToken;
    }
}
