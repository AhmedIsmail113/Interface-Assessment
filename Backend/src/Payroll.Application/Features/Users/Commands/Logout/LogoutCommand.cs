using MediatR;

namespace Payroll.Application.Features.Users.Commands.Logout
{
    public class LogoutCommand(string? refreshToken) : IRequest
    {
        public string? RefreshToken { get; } = refreshToken;
    }
}
