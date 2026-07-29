using BasicMath.Core.Abstractions;
using BasicMath.Core.Engine;
using BasicMath.Core.Enums;
using BasicMath.Core.Exceptions;
using Xunit;

namespace BasicMath.Core.Tests;

public class BasicMathEngineTests
{
    private const int Precision = 10;

    private readonly IBasicMathEngine _sut = new BasicMathEngine();

    // ---------------------------------------------------------------- Add

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-2, 3, 1)]
    [InlineData(-2, -3, -5)]
    [InlineData(0, 0, 0)]
    [InlineData(0.1, 0.2, 0.3)]
    [InlineData(1.5, -1.5, 0)]
    public void Add_ValidInputs_ReturnsSum(double a, double b, double expected)
        => Assert.Equal(expected, _sut.Add(a, b), Precision);

    [Fact]
    public void Add_Overflow_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Add(double.MaxValue, double.MaxValue));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    // ----------------------------------------------------------- Subtract

    [Theory]
    [InlineData(5, 3, 2)]
    [InlineData(3, 5, -2)]
    [InlineData(-3, -5, 2)]
    [InlineData(0.3, 0.1, 0.2)]
    public void Subtract_ValidInputs_ReturnsDifference(double a, double b, double expected)
        => Assert.Equal(expected, _sut.Subtract(a, b), Precision);

    [Fact]
    public void Subtract_Underflow_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Subtract(double.MinValue, double.MaxValue));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    // ----------------------------------------------------------- Multiply

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-3, 4, -12)]
    [InlineData(-3, -4, 12)]
    [InlineData(5, 0, 0)]
    [InlineData(2.5, 4, 10)]
    public void Multiply_ValidInputs_ReturnsProduct(double a, double b, double expected)
        => Assert.Equal(expected, _sut.Multiply(a, b), Precision);

    [Fact]
    public void Multiply_Overflow_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Multiply(double.MaxValue, 2));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    // ------------------------------------------------------------- Divide

    [Theory]
    [InlineData(10, 4, 2.5)]
    [InlineData(-10, 4, -2.5)]
    [InlineData(0, 5, 0)]
    [InlineData(7, 7, 1)]
    public void Divide_ValidInputs_ReturnsQuotient(double a, double b, double expected)
        => Assert.Equal(expected, _sut.Divide(a, b), Precision);

    [Theory]
    [InlineData(1, 0)]
    [InlineData(0, 0)]
    [InlineData(-5, 0)]
    public void Divide_ByZero_ThrowsDivideByZero(double a, double b)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Divide(a, b));
        Assert.Equal(MathErrorCodes.DivideByZero, ex.Code);
        Assert.Equal("b", ex.ParamName);
    }

    [Fact]
    public void Divide_ResultOverflows_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Divide(double.MaxValue, double.Epsilon));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    // ---------------------------------------------------- Non-finite input

    public static TheoryData<double> NonFiniteValues => new()
    {
        double.NaN,
        double.PositiveInfinity,
        double.NegativeInfinity
    };

    [Theory]
    [MemberData(nameof(NonFiniteValues))]
    public void Add_NonFiniteInput_ThrowsNotFinite(double value)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Add(value, 1));
        Assert.Equal(MathErrorCodes.NotFinite, ex.Code);
    }

    [Theory]
    [MemberData(nameof(NonFiniteValues))]
    public void Sqrt_NonFiniteInput_ThrowsNotFinite(double value)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Sqrt(value));
        Assert.Equal(MathErrorCodes.NotFinite, ex.Code);
    }

    // ---------------------------------------------------------------- Sin

    [Theory]
    [InlineData(0, 0)]
    [InlineData(Math.PI / 2, 1)]
    [InlineData(Math.PI, 0)]
    [InlineData(-Math.PI / 2, -1)]
    public void Sin_Radians_ReturnsExpected(double angle, double expected)
        => Assert.Equal(expected, _sut.Sin(angle), Precision);

    [Theory]
    [InlineData(0, 0)]
    [InlineData(30, 0.5)]
    [InlineData(90, 1)]
    [InlineData(180, 0)]
    public void Sin_Degrees_ReturnsExpected(double angle, double expected)
        => Assert.Equal(expected, _sut.Sin(angle, AngleUnit.Degree), Precision);

    // ---------------------------------------------------------------- Cos

    [Theory]
    [InlineData(0, 1)]
    [InlineData(Math.PI / 2, 0)]
    [InlineData(Math.PI, -1)]
    public void Cos_Radians_ReturnsExpected(double angle, double expected)
        => Assert.Equal(expected, _sut.Cos(angle), Precision);

    [Theory]
    [InlineData(0, 1)]
    [InlineData(60, 0.5)]
    [InlineData(180, -1)]
    public void Cos_Degrees_ReturnsExpected(double angle, double expected)
        => Assert.Equal(expected, _sut.Cos(angle, AngleUnit.Degree), Precision);

    // ---------------------------------------------------------------- Tan

    [Theory]
    [InlineData(0, 0)]
    [InlineData(Math.PI / 4, 1)]
    [InlineData(-Math.PI / 4, -1)]
    public void Tan_Radians_ReturnsExpected(double angle, double expected)
        => Assert.Equal(expected, _sut.Tan(angle), Precision);

    [Fact]
    public void Tan_45Degrees_ReturnsOne()
        => Assert.Equal(1d, _sut.Tan(45, AngleUnit.Degree), Precision);

    [Theory]
    [InlineData(Math.PI / 2)]
    [InlineData(-Math.PI / 2)]
    [InlineData(3 * Math.PI / 2)]
    public void Tan_AtSingularity_ThrowsUndefined(double angle)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Tan(angle));
        Assert.Equal(MathErrorCodes.Undefined, ex.Code);
    }

    [Theory]
    [InlineData(90)]
    [InlineData(270)]
    public void Tan_AtSingularityInDegrees_ThrowsUndefined(double angle)
        => Assert.Throws<MathValidationException>(() => _sut.Tan(angle, AngleUnit.Degree));

    // ---------------------------------------------------------------- Log

    [Fact]
    public void Log_DefaultBase_ReturnsNaturalLog()
        => Assert.Equal(1d, _sut.Log(Math.E), Precision);

    [Theory]
    [InlineData(8, 2, 3)]
    [InlineData(100, 10, 2)]
    [InlineData(1, 10, 0)]
    [InlineData(0.5, 2, -1)]
    public void Log_ExplicitBase_ReturnsExpected(double value, double logBase, double expected)
        => Assert.Equal(expected, _sut.Log(value, logBase), Precision);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-0.0001)]
    public void Log_NonPositiveValue_ThrowsOutOfDomain(double value)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Log(value));
        Assert.Equal(MathErrorCodes.OutOfDomain, ex.Code);
        Assert.Equal("value", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void Log_InvalidBase_ThrowsOutOfDomain(double logBase)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Log(8, logBase));
        Assert.Equal(MathErrorCodes.OutOfDomain, ex.Code);
        Assert.Equal("logBase", ex.ParamName);
    }

    [Fact]
    public void Log_BaseOne_ThrowsUndefined()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Log(8, 1));
        Assert.Equal(MathErrorCodes.Undefined, ex.Code);
    }

    // ---------------------------------------------------------------- Pow

    [Theory]
    [InlineData(2, 10, 1024)]
    [InlineData(2, 0, 1)]
    [InlineData(2, -1, 0.5)]
    [InlineData(9, 0.5, 3)]
    [InlineData(-2, 3, -8)]
    [InlineData(-2, 2, 4)]
    [InlineData(0, 5, 0)]
    public void Pow_ValidInputs_ReturnsExpected(double value, double exponent, double expected)
        => Assert.Equal(expected, _sut.Pow(value, exponent), Precision);

    [Fact]
    public void Pow_ZeroToNegativeExponent_ThrowsUndefined()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Pow(0, -2));
        Assert.Equal(MathErrorCodes.Undefined, ex.Code);
    }

    [Theory]
    [InlineData(-8, 1.0 / 3.0)]
    [InlineData(-4, 0.5)]
    public void Pow_NegativeBaseWithFractionalExponent_ThrowsOutOfDomain(double value, double exponent)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Pow(value, exponent));
        Assert.Equal(MathErrorCodes.OutOfDomain, ex.Code);
    }

    [Fact]
    public void Pow_Overflow_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Pow(10, 400));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    // --------------------------------------------------------------- Sqrt

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(9, 3)]
    [InlineData(2, 1.4142135623730951)]
    [InlineData(0.25, 0.5)]
    public void Sqrt_NonNegativeInput_ReturnsRoot(double value, double expected)
        => Assert.Equal(expected, _sut.Sqrt(value), Precision);

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.0001)]
    public void Sqrt_NegativeInput_ThrowsOutOfDomain(double value)
    {
        var ex = Assert.Throws<MathValidationException>(() => _sut.Sqrt(value));
        Assert.Equal(MathErrorCodes.OutOfDomain, ex.Code);
        Assert.Equal("value", ex.ParamName);
    }

    // --------------------------------------------------------- Consistency

    [Fact]
    public void Sqrt_IsConsistentWithPowOneHalf()
        => Assert.Equal(_sut.Pow(7, 0.5), _sut.Sqrt(7), Precision);

    [Fact]
    public void SinSquaredPlusCosSquared_EqualsOne()
    {
        const double angle = 1.234;
        var result = _sut.Add(_sut.Pow(_sut.Sin(angle), 2), _sut.Pow(_sut.Cos(angle), 2));
        Assert.Equal(1d, result, Precision);
    }
}
