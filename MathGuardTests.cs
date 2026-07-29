using BasicMath.Core.Enums;
using BasicMath.Core.Exceptions;
using BasicMath.Core.Validation;
using Xunit;

namespace BasicMath.Core.Tests;

public class MathGuardTests
{
    private const int Precision = 10;

    [Theory]
    [InlineData(0)]
    [InlineData(-1.5)]
    [InlineData(double.MaxValue)]
    public void EnsureFinite_FiniteValue_DoesNotThrow(double value)
    {
        var exception = Record.Exception(() => MathGuard.EnsureFinite(value, "x"));
        Assert.Null(exception);
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void EnsureFinite_NonFiniteValue_Throws(double value)
    {
        var ex = Assert.Throws<MathValidationException>(() => MathGuard.EnsureFinite(value, "x"));
        Assert.Equal(MathErrorCodes.NotFinite, ex.Code);
        Assert.Equal("x", ex.ParamName);
    }

    [Fact]
    public void EnsureNonZero_Zero_Throws()
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsureNonZero(0, "x"));

    [Fact]
    public void EnsureNonNegative_Negative_Throws()
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsureNonNegative(-0.1, "x"));

    [Fact]
    public void EnsureNonNegative_Zero_DoesNotThrow()
        => Assert.Null(Record.Exception(() => MathGuard.EnsureNonNegative(0, "x")));

    [Fact]
    public void EnsurePositive_Zero_Throws()
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsurePositive(0, "x"));

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(1)]
    public void EnsureValidLogBase_InvalidBase_Throws(double logBase)
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsureValidLogBase(logBase, "logBase"));

    [Theory]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(0.5)]
    public void EnsureValidLogBase_ValidBase_DoesNotThrow(double logBase)
        => Assert.Null(Record.Exception(() => MathGuard.EnsureValidLogBase(logBase, "logBase")));

    [Fact]
    public void EnsureNotTangentSingularity_AtHalfPi_Throws()
        => Assert.Throws<MathValidationException>(
            () => MathGuard.EnsureNotTangentSingularity(Math.PI / 2, "angle"));

    [Fact]
    public void EnsureNotTangentSingularity_AtZero_DoesNotThrow()
        => Assert.Null(Record.Exception(() => MathGuard.EnsureNotTangentSingularity(0, "angle")));

    [Fact]
    public void EnsureValidPower_ZeroToNegative_Throws()
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsureValidPower(0, -1, "value", "exponent"));

    [Fact]
    public void EnsureValidPower_NegativeBaseFractionalExponent_Throws()
        => Assert.Throws<MathValidationException>(() => MathGuard.EnsureValidPower(-8, 0.5, "value", "exponent"));

    [Fact]
    public void EnsureValidPower_NegativeBaseIntegerExponent_DoesNotThrow()
        => Assert.Null(Record.Exception(() => MathGuard.EnsureValidPower(-8, 3, "value", "exponent")));

    [Fact]
    public void EnsureFiniteResult_FiniteValue_ReturnsSameValue()
        => Assert.Equal(42d, MathGuard.EnsureFiniteResult(42, "Op"), Precision);

    [Fact]
    public void EnsureFiniteResult_Infinity_ThrowsOverflow()
    {
        var ex = Assert.Throws<MathValidationException>(
            () => MathGuard.EnsureFiniteResult(double.PositiveInfinity, "Op"));
        Assert.Equal(MathErrorCodes.Overflow, ex.Code);
    }

    [Fact]
    public void EnsureFiniteResult_NaN_ThrowsUndefined()
    {
        var ex = Assert.Throws<MathValidationException>(
            () => MathGuard.EnsureFiniteResult(double.NaN, "Op"));
        Assert.Equal(MathErrorCodes.Undefined, ex.Code);
    }

    [Theory]
    [InlineData(0, AngleUnit.Degree, 0)]
    [InlineData(180, AngleUnit.Degree, Math.PI)]
    [InlineData(90, AngleUnit.Degree, Math.PI / 2)]
    [InlineData(1.23, AngleUnit.Radian, 1.23)]
    public void ToRadians_ConvertsCorrectly(double angle, AngleUnit unit, double expected)
        => Assert.Equal(expected, MathGuard.ToRadians(angle, unit), Precision);
}
