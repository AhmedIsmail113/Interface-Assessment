using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Application.Constants;
using Payroll.Application.Features.Employees.Commands.AddAllowance;
using Payroll.Application.Features.Employees.Commands.AddDeduction;
using Payroll.Application.Features.Employees.Commands.AddEmployee;
using Payroll.Application.Features.Employees.Commands.DeleteAllowance;
using Payroll.Application.Features.Employees.Commands.DeleteDeduction;
using Payroll.Application.Features.Employees.Commands.DeleteEmployee;
using Payroll.Application.Features.Employees.Commands.UpdateAllowance;
using Payroll.Application.Features.Employees.Commands.UpdateDeduction;
using Payroll.Application.Features.Employees.Commands.UpdateEmployee;

namespace Payroll.Api.Controllers
{
    [Authorize(Policy = RoleNames.Hr)]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeCommandController(IMediator mediator) : ControllerBase
    {
        [HttpPost("AddEmployee")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddEmployee([FromBody] AddEmployeeCommand command)
        {
            return Ok(await mediator.Send(command));
        }

        [HttpPost("UpdateEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateEmployee([FromBody] UpdateEmployeeCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("DeleteEmployee")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteEmployee([FromBody] DeleteEmployeeCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("AddAllowance")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddAllowance([FromBody] AddAllowanceCommand command)
        {
            return Ok(await mediator.Send(command));
        }

        [HttpPost("UpdateAllowance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAllowance([FromBody] UpdateAllowanceCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("DeleteAllowance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteAllowance([FromBody] DeleteAllowanceCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("AddDeduction")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<IActionResult> AddDeduction([FromBody] AddDeductionCommand command)
        {
            return Ok(await mediator.Send(command));
        }

        [HttpPost("UpdateDeduction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateDeduction([FromBody] UpdateDeductionCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }

        [HttpPost("DeleteDeduction")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> DeleteDeduction([FromBody] DeleteDeductionCommand command)
        {
            await mediator.Send(command);
            return Ok();
        }
    }
}
