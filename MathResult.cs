using BasicMath.Core.Exceptions;

namespace BasicMath.Core.Models;

/// <summary>
/// Result-object returned by <c>IBasicMathService</c>. The service never throws
/// for invalid input — callers inspect <see cref="IsSuccess"/> instead.
/// </summary>
public sealed class MathResult<T>
{
    private readonly T? _value;

    private MathResult(bool isSuccess, T? value, string? error, string? paramName, string? code)
    {
        IsSuccess = isSuccess;
        _value = value;
        Error = error;
        ParamName = paramName;
        Code = code;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    /// <summary>The computed value. Throws if the result is a failure.</summary>
    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException($"Cannot read Value of a failed result. Error: {Error}");

    public string? Error { get; }

    public string? ParamName { get; }

    public string? Code { get; }

    public static MathResult<T> Ok(T value) => new(true, value, null, null, null);

    public static MathResult<T> Fail(string error, string? paramName = null, string? code = MathErrorCodes.Validation)
        => new(false, default, error, paramName, code);

    public static MathResult<T> Fail(MathValidationException exception)
        => new(false, default, exception.Message, exception.ParamName, exception.Code);

    /// <summary>Returns <paramref name="fallback"/> when the result is a failure.</summary>
    public T GetValueOrDefault(T fallback) => IsSuccess ? _value! : fallback;

    public override string ToString()
        => IsSuccess ? $"Ok({_value})" : $"Fail({Code}: {Error})";
}
