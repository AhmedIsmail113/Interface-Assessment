namespace Payroll.Application.Exceptions
{
    /// <summary>The request is well formed, but a business rule does not allow it.</summary>
    public class BusinessRuleException(string message) : Exception(message)
    {
    }
}
