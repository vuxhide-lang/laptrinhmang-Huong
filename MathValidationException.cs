namespace BasicMath.Core.Exceptions;

/// <summary>
/// Thrown when an input (or a computed result) violates a mathematical
/// pre-condition: NaN/Infinity, division by zero, sqrt of a negative number, etc.
/// This is a domain exception, not a bug: the service layer converts it into a
/// failed <c>MathResult</c> instead of letting it bubble up.
/// </summary>
public sealed class MathValidationException : Exception
{
    /// <summary>Name of the offending parameter, when applicable.</summary>
    public string? ParamName { get; }

    /// <summary>Stable, machine-readable error code.</summary>
    public string Code { get; }

    public MathValidationException(string message, string? paramName = null, string code = MathErrorCodes.Validation)
        : base(message)
    {
        ParamName = paramName;
        Code = code;
    }
}

/// <summary>Stable error codes so callers can branch without parsing messages.</summary>
public static class MathErrorCodes
{
    public const string Validation = "MATH_VALIDATION";
    public const string NotFinite = "MATH_NOT_FINITE";
    public const string DivideByZero = "MATH_DIVIDE_BY_ZERO";
    public const string Overflow = "MATH_OVERFLOW";
    public const string OutOfDomain = "MATH_OUT_OF_DOMAIN";
    public const string Undefined = "MATH_UNDEFINED";
    public const string Unsupported = "MATH_UNSUPPORTED_OPERATION";
}
