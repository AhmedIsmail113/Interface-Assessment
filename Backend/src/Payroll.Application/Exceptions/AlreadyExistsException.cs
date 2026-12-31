namespace Payroll.Application.Exceptions
{
    public class AlreadyExistsException(string message) : Exception(message)
    {
    }
}
