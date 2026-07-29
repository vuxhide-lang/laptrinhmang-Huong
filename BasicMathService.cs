using BasicMath.Core.Abstractions;
using BasicMath.Core.Enums;
using BasicMath.Core.Exceptions;
using BasicMath.Core.Models;

namespace BasicMath.Core.Services;

/// <summary>
/// Thin orchestration layer over <see cref="IBasicMathEngine"/>. It turns
/// domain exceptions into failed results so callers (controllers, CLI, UI)
/// never have to catch.
/// </summary>
public sealed class BasicMathService : IBasicMathService
{
    private readonly IBasicMathEngine _engine;

    public BasicMathService(IBasicMathEngine engine)
        => _engine = engine ?? throw new ArgumentNullException(nameof(engine));

    public MathResult<double> Add(double a, double b) => Execute(() => _engine.Add(a, b));

    public MathResult<double> Subtract(double a, double b) => Execute(() => _engine.Subtract(a, b));

    public MathResult<double> Multiply(double a, double b) => Execute(() => _engine.Multiply(a, b));

    public MathResult<double> Divide(double a, double b) => Execute(() => _engine.Divide(a, b));

    public MathResult<double> Sin(double angle, AngleUnit unit = AngleUnit.Radian)
        => Execute(() => _engine.Sin(angle, unit));

    public MathResult<double> Cos(double angle, AngleUnit unit = AngleUnit.Radian)
        => Execute(() => _engine.Cos(angle, unit));

    public MathResult<double> Tan(double angle, AngleUnit unit = AngleUnit.Radian)
        => Execute(() => _engine.Tan(angle, unit));

    public MathResult<double> Log(double value, double logBase = Math.E)
        => Execute(() => _engine.Log(value, logBase));

    public MathResult<double> Pow(double value, double exponent)
        => Execute(() => _engine.Pow(value, exponent));

    public MathResult<double> Sqrt(double value) => Execute(() => _engine.Sqrt(value));

    public MathResult<double> Calculate(MathOperation operation, double operand1, double? operand2 = null)
    {
        return operation switch
        {
            MathOperation.Add => RequireSecond(operand2, x => Add(operand1, x)),
            MathOperation.Subtract => RequireSecond(operand2, x => Subtract(operand1, x)),
            MathOperation.Multiply => RequireSecond(operand2, x => Multiply(operand1, x)),
            MathOperation.Divide => RequireSecond(operand2, x => Divide(operand1, x)),
            MathOperation.Pow => RequireSecond(operand2, x => Pow(operand1, x)),
            MathOperation.Sin => Sin(operand1),
            MathOperation.Cos => Cos(operand1),
            MathOperation.Tan => Tan(operand1),
            MathOperation.Sqrt => Sqrt(operand1),
            MathOperation.Log => Log(operand1, operand2 ?? Math.E),
            _ => MathResult<double>.Fail(
                $"Operation '{operation}' is not supported.",
                nameof(operation),
                MathErrorCodes.Unsupported)
        };
    }

    private static MathResult<double> RequireSecond(double? operand2, Func<double, MathResult<double>> apply)
        => operand2.HasValue
            ? apply(operand2.Value)
            : MathResult<double>.Fail(
                "This operation requires a second operand.",
                nameof(operand2),
                MathErrorCodes.Validation);

    private static MathResult<double> Execute(Func<double> operation)
    {
        try
        {
            return MathResult<double>.Ok(operation());
        }
        catch (MathValidationException ex)
        {
            return MathResult<double>.Fail(ex);
        }
    }
}
