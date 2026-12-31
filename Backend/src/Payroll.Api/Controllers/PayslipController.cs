using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Application.Features.Payslips.Queries.GetPayslip;
using Payroll.Dtos.Payslips;

namespace Payroll.Api.Controllers
{
    // Open to employees too. The handler checks that they only ask for their own payslip.
    [Authorize]
    [Route("api/employees")]
    [ApiController]
    public class PayslipController(IMediator mediator) : ControllerBase
    {
        [HttpGet("{id:guid}/payslip")]
        [ProducesResponseType<PayslipDto>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> GetPayslip(Guid id, [FromQuery] string month, CancellationToken cancellationToken)
            => Ok(await mediator.Send(new GetPayslipQuery(id, month), cancellationToken));
    }
}
