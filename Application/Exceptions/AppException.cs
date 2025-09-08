using Domain.Common;

namespace Application.Exceptions;

public class AppException(int code, string message, string details) : Exception
{
    public Error ErrorDetails { get; } = new(code, message, details);
}