using Microsoft.AspNetCore.Identity;

namespace Payroll.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public ApplicationUser(string email, Guid? employeeId = null)
        {
            Id = Guid.CreateVersion7();
            Email = email;
            UserName = email;
            EmployeeId = employeeId;
        }

        private ApplicationUser()
        {
        }

        /// <summary>The employee this login belongs to, or null for users who are not on the payroll.</summary>
        public Guid? EmployeeId { get; private set; }
    }
}
