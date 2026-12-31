namespace Payroll.Application.Exceptions
{
    public class NotFoundException(string message) : Exception(message)
    {
    }
}
