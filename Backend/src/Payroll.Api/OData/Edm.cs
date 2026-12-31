using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Payroll.Dtos.Employees;

namespace Payroll.Api.OData
{
    public static class Edm
    {
        public static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            builder.EntitySet<EmployeeDto>("Employees");
            return builder.GetEdmModel();
        }
    }
}
