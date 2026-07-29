using BasicMath.Core.Enums;
using BasicMath.Core.Models;

namespace BasicMath.Core.Abstractions;

/// <summary>
/// Application-facing layer. Wraps <see cref="IBasicMathEngine"/> and converts
/// domain exceptions into <see cref="MathResult{T}"/>; it never throws for
/// invalid input.
/// </summary>
public interface IBasicMathService
{
    MathResult<double> Add(double a, double b);

    MathResult<double> Subtract(double a, double b);

    MathResult<double> Multiply(double a, double b);

    MathResult<double> Divide(double a, double b);

    MathResult<double> Sin(double angle, AngleUnit unit = AngleUnit.Radian);

    MathResult<double> Cos(double angle, AngleUnit unit = AngleUnit.Radian);

    MathResult<double> Tan(double angle, AngleUnit unit = AngleUnit.Radian);

    MathResult<double> Log(double value, double logBase = Math.E);

    MathResult<double> Pow(double value, double exponent);

    MathResult<double> Sqrt(double value);

    /// <summary>
    /// Dispatches by operation. <paramref name="operand2"/> is ignored by the
    /// unary operations (Sin/Cos/Tan/Sqrt) and acts as the logarithm base for
    /// <see cref="MathOperation.Log"/> when supplied.
    /// </summary>
    MathResult<double> Calculate(MathOperation operation, double operand1, double? operand2 = null);
}
