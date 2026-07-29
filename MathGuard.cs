using BasicMath.Core.Exceptions;

namespace BasicMath.Core.Validation;

/// <summary>
/// Centralised guard clauses. Every validation rule lives here so the engine
/// stays readable and the rules can be unit-tested in isolation.
/// </summary>
public static class MathGuard
{
    /// <summary>Tolerance used to detect trig singularities (cos x ≈ 0).</summary>
    public const double SingularityTolerance = 1e-10;

    /// <summary>Tolerance used to detect a logarithm base too close to 1.</summary>
    public const double BaseOneTolerance = 1e-12;

    /// <summary>Rejects NaN and ±Infinity inputs.</summary>
    public static void EnsureFinite(double value, string paramName)
    {
        if (double.IsNaN(value))
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' is NaN.", paramName, MathErrorCodes.NotFinite);
        }

        if (double.IsInfinity(value))
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' must be a finite number.", paramName, MathErrorCodes.NotFinite);
        }
    }

    /// <summary>Rejects a zero divisor.</summary>
    public static void EnsureNonZero(double value, string paramName)
    {
        if (value == 0d)
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' must not be zero (division by zero).",
                paramName, MathErrorCodes.DivideByZero);
        }
    }

    /// <summary>Rejects negative values (domain of Sqrt).</summary>
    public static void EnsureNonNegative(double value, string paramName)
    {
        if (value < 0d)
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' must be greater than or equal to zero.",
                paramName, MathErrorCodes.OutOfDomain);
        }
    }

    /// <summary>Rejects values &lt;= 0 (domain of Log).</summary>
    public static void EnsurePositive(double value, string paramName)
    {
        if (value <= 0d)
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' must be strictly greater than zero.",
                paramName, MathErrorCodes.OutOfDomain);
        }
    }

    /// <summary>A logarithm base must be positive and different from 1.</summary>
    public static void EnsureValidLogBase(double logBase, string paramName)
    {
        EnsureFinite(logBase, paramName);
        EnsurePositive(logBase, paramName);

        if (Math.Abs(logBase - 1d) < BaseOneTolerance)
        {
            throw new MathValidationException(
                $"Parameter '{paramName}' must not be 1: log base 1 is undefined.",
                paramName, MathErrorCodes.Undefined);
        }
    }

    /// <summary>Tan is undefined at π/2 + kπ, where cos x = 0.</summary>
    public static void EnsureNotTangentSingularity(double radians, string paramName)
    {
        if (Math.Abs(Math.Cos(radians)) < SingularityTolerance)
        {
            throw new MathValidationException(
                $"Tan is undefined at π/2 + kπ (parameter '{paramName}').",
                paramName, MathErrorCodes.Undefined);
        }
    }

    /// <summary>Validates the exponentiation domain over the reals.</summary>
    public static void EnsureValidPower(double value, double exponent, string valueParamName, string exponentParamName)
    {
        if (value == 0d && exponent < 0d)
        {
            throw new MathValidationException(
                "Zero raised to a negative exponent is undefined.",
                exponentParamName, MathErrorCodes.Undefined);
        }

        if (value < 0d && Math.Abs(exponent % 1d) > double.Epsilon)
        {
            throw new MathValidationException(
                $"A negative '{valueParamName}' requires an integer '{exponentParamName}' " +
                "(the result would not be a real number).",
                exponentParamName, MathErrorCodes.OutOfDomain);
        }
    }

    /// <summary>
    /// Guards against overflow/underflow-to-NaN in the computed result.
    /// Inputs are already validated, so a non-finite result means the operation overflowed.
    /// </summary>
    public static double EnsureFiniteResult(double result, string operationName)
    {
        if (double.IsNaN(result))
        {
            throw new MathValidationException(
                $"Operation '{operationName}' produced an undefined result (NaN).",
                null, MathErrorCodes.Undefined);
        }

        if (double.IsInfinity(result))
        {
            throw new MathValidationException(
                $"Operation '{operationName}' overflowed the range of System.Double.",
                null, MathErrorCodes.Overflow);
        }

        return result;
    }

    /// <summary>Converts an angle to radians according to <paramref name="unit"/>.</summary>
    public static double ToRadians(double angle, Enums.AngleUnit unit)
        => unit == Enums.AngleUnit.Degree ? angle * Math.PI / 180d : angle;
}
