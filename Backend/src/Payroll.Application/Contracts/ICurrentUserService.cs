namespace Payroll.Application.Contracts
{
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        Guid UserId { get; }
        string Email { get; }
        string Role { get; }

        /// <summary>Null when the user is not linked to an employee.</summary>
        Guid? EmployeeId { get; }
    }
}
