using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Payroll.Api.OData;
using Payroll.Application.Constants;
using Payroll.Application.Contracts;
using Payroll.Domain.Entities;
using Payroll.Dtos.Employees;

namespace Payroll.Api.Controllers
{
    [Authorize(Policy = RoleNames.Hr)]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesQueryController(IRepository<Employee> employeeRepository, ILogger<EmployeesQueryController> logger)
        : ModifiableEntityODataController<Employee, EmployeeDto>(employeeRepository, logger)
    {
    }
}
