using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Application.Features.Users.Commands.Login;
using Payroll.Application.Features.Users.Commands.Logout;
using Payroll.Application.Features.Users.Commands.RefreshTokens;
using Payroll.Dtos.Users;

namespace Payroll.Api.Controllers
{
    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("login")]
        [ProducesResponseType<UserTokenDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
            => Ok(await mediator.Send(command, cancellationToken));

        [HttpPost("refresh")]
        [ProducesResponseType<UserTokenDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(RefreshTokenCommand command, CancellationToken cancellationToken)
            => Ok(await mediator.Send(command, cancellationToken));

        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(LogoutCommand command, CancellationToken cancellationToken)
        {
            await mediator.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
