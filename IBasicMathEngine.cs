using BasicMath.Core.Enums;
using BasicMath.Core.Exceptions;

namespace BasicMath.Core.Abstractions;

/// <summary>
/// Pure computation layer. Every method validates its own pre-conditions and
/// throws <see cref="MathValidationException"/> when they are violated.
/// </summary>
public interface IBasicMathEngine
{
    double Add(double a, double b);

    double Subtract(double a, double b);

    double Multiply(double a, double b);

    /// <exception cref="MathValidationException">When <paramref name="b"/> is zero.</exception>
    double Divide(double a, double b);

    double Sin(double angle, AngleUnit unit = AngleUnit.Radian);

    double Cos(double angle, AngleUnit unit = AngleUnit.Radian);

    /// <exception cref="MathValidationException">At π/2 + kπ.</exception>
    double Tan(double angle, AngleUnit unit = AngleUnit.Radian);

    /// <param name="value">The value to take the logarithm of. Must be greater than zero.</param>
    /// <param name="logBase">The logarithm base. Must be greater than zero and not equal to 1.</param>
    /// <exception cref="MathValidationException">When the domain is violated.</exception>
    double Log(double value, double logBase = Math.E);

    /// <exception cref="MathValidationException">0^negative, or negative base with a fractional exponent.</exception>
    double Pow(double value, double exponent);

    /// <exception cref="MathValidationException">When <paramref name="value"/> is negative.</exception>
    double Sqrt(double value);
}
