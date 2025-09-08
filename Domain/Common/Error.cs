using System.Collections;

namespace Domain.Common;

public class Error(int code, string message, string details, IDictionary data)
{
    public static readonly Error None = new(0, string.Empty, string.Empty);

    public Error(int code, string message, string details) : this(code, message, details, null)
    {
    }

    public int Code { get; set; } = code;
    public string Message { get; set; } = message;
    public string Details { get; set; } = details;
    public IDictionary Data { get; set; } = data;
}