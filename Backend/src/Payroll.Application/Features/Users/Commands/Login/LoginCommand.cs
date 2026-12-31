using MediatR;
using Payroll.Dtos.Users;

namespace Payroll.Application.Features.Users.Commands.Login
{
    public class LoginCommand(string email, string password) : IRequest<UserTokenDto>
    {
        public string Email { get; } = email;
        public string Password { get; } = password;
    }
}
