using BasicMath.Core.Abstractions;
using BasicMath.Core.Engine;
using BasicMath.Core.Enums;
using BasicMath.Core.Exceptions;
using BasicMath.Core.Services;
using Xunit;

namespace BasicMath.Core.Tests;

public class BasicMathServiceTests
{
    private const int Precision = 10;

    private readonly IBasicMathService _sut = new BasicMathService(new BasicMathEngine());

    // --------------------------------------------------------- Constructor

    [Fact]
    public void Constructor_NullEngine_ThrowsArgumentNullException()
        => Assert.Throws<ArgumentNullException>(() => new BasicMathService(null!));

    // ------------------------------------------------------- Happy results

    [Fact]
    public void Add_ValidInputs_ReturnsSuccess()
    {
        var result = _sut.Add(2, 3);

        Assert.True(result.IsSuccess);
        Assert.Equal(5d, result.Value, Precision);
        Assert.Null(result.Error);
        Assert.Null(result.Code);
    }

    [Fact]
    public void Subtract_ValidInputs_ReturnsSuccess()
        => Assert.Equal(2d, _sut.Subtract(5, 3).Value, Precision);

    [Fact]
    public void Multiply_ValidInputs_ReturnsSuccess()
        => Assert.Equal(12d, _sut.Multiply(3, 4).Value, Precision);

    [Fact]
    public void Divide_ValidInputs_ReturnsSuccess()
        => Assert.Equal(2.5d, _sut.Divide(10, 4).Value, Precision);

    [Fact]
    public void Sin_Degrees_ReturnsSuccess()
        => Assert.Equal(0.5d, _sut.Sin(30, AngleUnit.Degree).Value, Precision);

    [Fact]
    public void Cos_Degrees_ReturnsSuccess()
        => Assert.Equal(0.5d, _sut.Cos(60, AngleUnit.Degree).Value, Precision);

    [Fact]
    public void Tan_Degrees_ReturnsSuccess()
        => Assert.Equal(1d, _sut.Tan(45, AngleUnit.Degree).Value, Precision);

    [Fact]
    public void Log_ExplicitBase_ReturnsSuccess()
        => Assert.Equal(3d, _sut.Log(8, 2).Value, Precision);

    [Fact]
    public void Pow_ValidInputs_ReturnsSuccess()
        => Assert.Equal(1024d, _sut.Pow(2, 10).Value, Precision);

    [Fact]
    public void Sqrt_ValidInput_ReturnsSuccess()
        => Assert.Equal(3d, _sut.Sqrt(9).Value, Precision);

    // ------------------------------------------------- Failures, no throws

    [Fact]
    public void Divide_ByZero_ReturnsFailureWithoutThrowing()
    {
        var result = _sut.Divide(1, 0);

        Assert.True(result.IsFailure);
        Assert.Equal(MathErrorCodes.DivideByZero, result.Code);
        Assert.Equal("b", result.ParamName);
        Assert.False(string.IsNullOrWhiteSpace(result.Error));
    }

    [Fact]
    public void Sqrt_NegativeInput_ReturnsFailure()
    {
        var result = _sut.Sqrt(-1);

        Assert.True(result.IsFailure);
        Assert.Equal(MathErrorCodes.OutOfDomain, result.Code);
    }

    [Fact]
    public void Log_NonPositiveValue_ReturnsFailure()
        => Assert.True(_sut.Log(0).IsFailure);

    [Fact]
    public void Tan_AtSingularity_ReturnsFailure()
        => Assert.True(_sut.Tan(90, AngleUnit.Degree).IsFailure);

    [Fact]
    public void Pow_ZeroToNegativeExponent_ReturnsFailure()
        => Assert.True(_sut.Pow(0, -1).IsFailure);

    [Fact]
    public void Add_NaNInput_ReturnsFailure()
    {
        var result = _sut.Add(double.NaN, 1);

        Assert.True(result.IsFailure);
        Assert.Equal(MathErrorCodes.NotFinite, result.Code);
    }

    [Fact]
    public void FailedResult_AccessingValue_Throws()
    {
        var result = _sut.Divide(1, 0);

        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void FailedResult_GetValueOrDefault_ReturnsFallback()
        => Assert.Equal(-1d, _sut.Divide(1, 0).GetValueOrDefault(-1));

    // ------------------------------------------------------------ Calculate

    [Theory]
    [InlineData(MathOperation.Add, 2, 3, 5)]
    [InlineData(MathOperation.Subtract, 5, 3, 2)]
    [InlineData(MathOperation.Multiply, 3, 4, 12)]
    [InlineData(MathOperation.Divide, 10, 4, 2.5)]
    [InlineData(MathOperation.Pow, 2, 10, 1024)]
    [InlineData(MathOperation.Log, 8, 2, 3)]
    public void Calculate_BinaryOperations_ReturnsExpected(
        MathOperation operation, double a, double b, double expected)
    {
        var result = _sut.Calculate(operation, a, b);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value, Precision);
    }

    [Theory]
    [InlineData(MathOperation.Sqrt, 9, 3)]
    [InlineData(MathOperation.Sin, 0, 0)]
    [InlineData(MathOperation.Cos, 0, 1)]
    [InlineData(MathOperation.Tan, 0, 0)]
    public void Calculate_UnaryOperations_IgnoreSecondOperand(
        MathOperation operation, double a, double expected)
    {
        var result = _sut.Calculate(operation, a);

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value, Precision);
    }

    [Fact]
    public void Calculate_LogWithoutBase_UsesNaturalLog()
        => Assert.Equal(1d, _sut.Calculate(MathOperation.Log, Math.E).Value, Precision);

    [Theory]
    [InlineData(MathOperation.Add)]
    [InlineData(MathOperation.Subtract)]
    [InlineData(MathOperation.Multiply)]
    [InlineData(MathOperation.Divide)]
    [InlineData(MathOperation.Pow)]
    public void Calculate_BinaryOperationWithoutSecondOperand_ReturnsFailure(MathOperation operation)
    {
        var result = _sut.Calculate(operation, 1);

        Assert.True(result.IsFailure);
        Assert.Equal(MathErrorCodes.Validation, result.Code);
    }

    [Fact]
    public void Calculate_UnknownOperation_ReturnsUnsupported()
    {
        var result = _sut.Calculate((MathOperation)999, 1, 2);

        Assert.True(result.IsFailure);
        Assert.Equal(MathErrorCodes.Unsupported, result.Code);
    }
}
