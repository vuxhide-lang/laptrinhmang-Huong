using BasicMath.Core.Abstractions;
using BasicMath.Core.Enums;
using BasicMath.Core.Validation;

namespace BasicMath.Core.Engine;

/// <summary>
/// Stateless, thread-safe implementation of <see cref="IBasicMathEngine"/>.
/// Pattern per method: validate inputs -> compute -> validate result.
/// </summary>
public sealed class BasicMathEngine : IBasicMathEngine
{
    public double Add(double a, double b)
    {
        MathGuard.EnsureFinite(a, nameof(a));
        MathGuard.EnsureFinite(b, nameof(b));

        return MathGuard.EnsureFiniteResult(a + b, nameof(Add));
    }

    public double Subtract(double a, double b)
    {
        MathGuard.EnsureFinite(a, nameof(a));
        MathGuard.EnsureFinite(b, nameof(b));

        return MathGuard.EnsureFiniteResult(a - b, nameof(Subtract));
    }

    public double Multiply(double a, double b)
    {
        MathGuard.EnsureFinite(a, nameof(a));
        MathGuard.EnsureFinite(b, nameof(b));

        return MathGuard.EnsureFiniteResult(a * b, nameof(Multiply));
    }

    public double Divide(double a, double b)
    {
        MathGuard.EnsureFinite(a, nameof(a));
        MathGuard.EnsureFinite(b, nameof(b));
        MathGuard.EnsureNonZero(b, nameof(b));

        // Still guard the result: a very small divisor can overflow to Infinity.
        return MathGuard.EnsureFiniteResult(a / b, nameof(Divide));
    }

    public double Sin(double angle, AngleUnit unit = AngleUnit.Radian)
    {
        MathGuard.EnsureFinite(angle, nameof(angle));

        return MathGuard.EnsureFiniteResult(
            Math.Sin(MathGuard.ToRadians(angle, unit)), nameof(Sin));
    }

    public double Cos(double angle, AngleUnit unit = AngleUnit.Radian)
    {
        MathGuard.EnsureFinite(angle, nameof(angle));

        return MathGuard.EnsureFiniteResult(
            Math.Cos(MathGuard.ToRadians(angle, unit)), nameof(Cos));
    }

    public double Tan(double angle, AngleUnit unit = AngleUnit.Radian)
    {
        MathGuard.EnsureFinite(angle, nameof(angle));

        var radians = MathGuard.ToRadians(angle, unit);
        MathGuard.EnsureNotTangentSingularity(radians, nameof(angle));

        return MathGuard.EnsureFiniteResult(Math.Tan(radians), nameof(Tan));
    }

    public double Log(double value, double logBase = Math.E)
    {
        MathGuard.EnsureFinite(value, nameof(value));
        MathGuard.EnsurePositive(value, nameof(value));
        MathGuard.EnsureValidLogBase(logBase, nameof(logBase));

        return MathGuard.EnsureFiniteResult(Math.Log(value, logBase), nameof(Log));
    }

    public double Pow(double value, double exponent)
    {
        MathGuard.EnsureFinite(value, nameof(value));
        MathGuard.EnsureFinite(exponent, nameof(exponent));
        MathGuard.EnsureValidPower(value, exponent, nameof(value), nameof(exponent));

        return MathGuard.EnsureFiniteResult(Math.Pow(value, exponent), nameof(Pow));
    }

    public double Sqrt(double value)
    {
        MathGuard.EnsureFinite(value, nameof(value));
        MathGuard.EnsureNonNegative(value, nameof(value));

        return MathGuard.EnsureFiniteResult(Math.Sqrt(value), nameof(Sqrt));
    }
}
