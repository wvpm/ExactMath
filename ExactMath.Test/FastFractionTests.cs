using System;
using Xunit;

namespace ExactMath.Test;

public class FastFractionTests {
	// -------------------------------------------------------------
	// Construction & Normalization
	// -------------------------------------------------------------

	[Fact]
	public void Constructor_SimplifiesFraction() {
		FastFraction f = new(10, 20);
		Assert.Equal(1, f.Numerator);
		Assert.Equal(2, f.Denominator);
	}

	[Fact]
	public void Constructor_NormalizesNegativeDenominator() {
		FastFraction f = new(1, -3);
		Assert.Equal(-1, f.Numerator);
		Assert.Equal(3, f.Denominator);
	}

	[Fact]
	public void Constructor_ThrowsOnZeroDenominator() {
		Assert.Throws<DivideByZeroException>(() => new FastFraction(1, 0));
	}

	// -------------------------------------------------------------
	// Properties
	// -------------------------------------------------------------

	[Fact]
	public void IsZero_Works() {
		Assert.True(FastFraction.Zero.IsZero);
		Assert.False(FastFraction.One.IsZero);
	}

	[Fact]
	public void Sign_Works() {
		Assert.Equal(0, FastFraction.Zero.Sign);
		Assert.Equal(1, FastFraction.One.Sign);
		Assert.Equal(-1, FastFraction.MinusOne.Sign);
	}

	[Fact]
	public void IsNegative_Works() {
		Assert.True(FastFraction.MinusOne.IsNegative);
		Assert.False(FastFraction.One.IsNegative);
	}

	// -------------------------------------------------------------
	// Arithmetic
	// -------------------------------------------------------------

	[Fact]
	public void Addition_Works() {
		FastFraction a = new(1, 3);
		FastFraction b = new(1, 6);
		Assert.Equal(new FastFraction(1, 2), a + b);
	}

	[Fact]
	public void Subtraction_Works() {
		FastFraction a = new(1, 2);
		FastFraction b = new(1, 6);
		Assert.Equal(new FastFraction(1, 3), a - b);
	}

	[Fact]
	public void Multiplication_Works() {
		FastFraction a = new(2, 3);
		FastFraction b = new(3, 5);
		Assert.Equal(new FastFraction(2, 5), a * b);
	}

	[Fact]
	public void Division_Works() {
		FastFraction a = new(2, 3);
		FastFraction b = new(3, 4);
		Assert.Equal(new FastFraction(8, 9), a / b);
	}

	[Fact]
	public void UnaryNegation_Works() {
		FastFraction a = new(2, 3);
		Assert.Equal(new FastFraction(-2, 3), -a);
	}

	[Fact]
	public void Increment_Works() {
		FastFraction a = new(2, 3);
		Assert.Equal(new FastFraction(5, 3), ++a);
	}

	[Fact]
	public void Decrement_Works() {
		FastFraction a = new(5, 3);
		Assert.Equal(new FastFraction(2, 3), --a);
	}

	// -------------------------------------------------------------
	// Exponentiation
	// -------------------------------------------------------------

	[Fact]
	public void RaiseTo_ZeroExponent_ReturnsOne() {
		FastFraction a = new(5, 7);
		Assert.Equal(FastFraction.One, a.RaiseTo(0));
	}

	[Fact]
	public void RaiseTo_PositiveExponent_Works() {
		FastFraction a = new(2, 3);
		Assert.Equal(new FastFraction(8, 27), a.RaiseTo(3));
	}

	[Fact]
	public void RaiseTo_NegativeExponent_Works() {
		FastFraction a = new(2, 3);
		Assert.Equal(new FastFraction(27, 8), a.RaiseTo(-3));
	}

	[Fact]
	public void RaiseTo_MinusOne_Works() {
		Assert.Equal(FastFraction.MinusOne, FastFraction.MinusOne.RaiseTo(1));
		Assert.Equal(FastFraction.One, FastFraction.MinusOne.RaiseTo(2));
	}

	// -------------------------------------------------------------
	// Comparison & Equality
	// -------------------------------------------------------------

	[Fact]
	public void Comparison_Works() {
		FastFraction a = new(1, 3);
		FastFraction b = new(2, 3);
		FastFraction c = new(4, 6);

		Assert.True(a < b);
		Assert.True(b > a);
		Assert.True(c == b);
		Assert.True(b == c);
		Assert.True(b <= c);
		Assert.True(b >= c);
	}

	[Fact]
	public void Equality_Works() {
		Assert.True(new FastFraction(2, 4) == new FastFraction(1, 2));
		Assert.True(new FastFraction(2, 4) != new FastFraction(3, 4));
	}

	// -------------------------------------------------------------
	// Casting
	// -------------------------------------------------------------

	[Fact]
	public void TryCastInteger_Works() {
		FastFraction f = new(5, 1);
		Assert.True(f.TryCastInteger(out long? value));
		Assert.Equal(5, value);
	}

	[Fact]
	public void ExplicitCastToLong_ThrowsWhenNotInteger() {
		FastFraction f = new(3, 2);
		Assert.Throws<InvalidCastException>(() => (long)f);
	}

	[Fact]
	public void ExplicitCastToDecimal_Works() {
		FastFraction f = new(1, 4);
		Assert.Equal(0.25m, (decimal)f);
	}

	[Fact]
	public void ExplicitCastToDouble_Works() {
		FastFraction f = new(1, 4);
		Assert.Equal(0.25, (double)f, 10);
	}

	// -------------------------------------------------------------
	// Rounding & Truncation
	// -------------------------------------------------------------

	[Fact]
	public void Truncate_Works() {
		FastFraction f = new(7, 3);
		Assert.Equal(2, f.Truncate());
	}

	[Fact]
	public void RoundAwayFromZero_Positive() {
		FastFraction f = new(7, 3);
		Assert.Equal(3, f.RoundAwayFromZero());
	}

	[Fact]
	public void RoundAwayFromZero_Negative() {
		FastFraction f = new(-7, 3);
		Assert.Equal(-3, f.RoundAwayFromZero());
	}

	// -------------------------------------------------------------
	// DivideRemainder
	// -------------------------------------------------------------

	[Fact]
	public void DivideRemainder_Works() {
		FastFraction f = new(7, 3);
		long whole = f.DivideRemainder(out FastFraction remainder);

		Assert.Equal(2, whole);
		Assert.Equal(new FastFraction(1, 3), remainder);
	}

	[Fact]
	public void DivideRemainder_Negative_Works() {
		FastFraction f = new(-7, 3);
		long whole = f.DivideRemainder(out FastFraction remainder);

		Assert.Equal(-2, whole);
		Assert.Equal(new FastFraction(-1, 3), remainder);
	}

	// -------------------------------------------------------------
	// Min / Max
	// -------------------------------------------------------------

	[Fact]
	public void Max_Works() {
		FastFraction a = new(1, 3);
		FastFraction b = new(2, 3);
		Assert.Equal(b, FastFraction.Max(a, b));
	}

	[Fact]
	public void Min_Works() {
		FastFraction a = new(1, 3);
		FastFraction b = new(2, 3);
		Assert.Equal(a, FastFraction.Min(a, b));
	}
}