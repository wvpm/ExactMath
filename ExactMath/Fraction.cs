using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;

namespace ExactMath;

public readonly struct Fraction : IEquatable<Fraction>, IComparable<Fraction>, IComparisonOperators<Fraction, Fraction, bool> {
	public static readonly Fraction Zero = new(Integer.Zero, Integer.One), One = new(Integer.One, Integer.One), MinusOne = new(Integer.MinusOne, Integer.One);
	public Integer Numerator { get; }
	/// <summary>
	/// Always positive
	/// </summary>
	public Integer Denominator { get; }

	[JsonConstructor]
	public Fraction(Integer numerator, Integer denominator) : this(numerator, denominator, true) { }

	private Fraction(Integer numerator, Integer denominator, bool shouldSimplify) {
		if (denominator.IsZero) {
			throw new DivideByZeroException();
		}

		if (shouldSimplify) {
			if (denominator.IsNegative) {
				numerator = -numerator;
				denominator = -denominator;
			}

			BigInteger gcd = numerator.FindGreatestCommonDivisor(denominator);
			if (gcd > 1) {
				numerator = new(numerator.Value / gcd);
				denominator = new(denominator.Value / gcd);
			}
		}

		Numerator = numerator;
		Denominator = denominator;
	}

	[JsonIgnore]
	public bool IsZero { get => Numerator.IsZero; }
	[JsonIgnore]
	public Integer Sign { get => Numerator.Sign; }
	[JsonIgnore]
	public bool IsNegative { get => Numerator.IsNegative; }
	[JsonIgnore]
	public bool IsNull { get => Denominator == 0; }

	public Fraction Invert() => new(Denominator, Numerator, false);

	public Fraction RaiseTo(Integer exponent) {
		if (exponent.IsZero) {
			return One;
		}

		if (this == One) {
			return One;
		}

		if (this == MinusOne) {
			return exponent.IsEven ? One : MinusOne;
		}

		Integer numeratorPower = (Integer)Numerator.RaiseTo(exponent);
		Integer denominatorPower = (Integer)Denominator.RaiseTo(exponent);
		return exponent.IsNegative
			? new(denominatorPower, numeratorPower)
			: new(numeratorPower, denominatorPower);
	}

	public Root RaiseTo(Fraction exponent) => exponent.TryCastInteger(out Integer? integer)
		? RaiseTo(integer.Value)
		: new Root(exponent.Denominator, RaiseTo(exponent.Numerator));

	public static Fraction operator -(Fraction a) => a * MinusOne;
	public static Fraction operator +(Fraction a, Fraction b) => new(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
	public static Fraction operator ++(Fraction value) => value + One;
	public static Fraction operator -(Fraction a, Fraction b) => a + -b;
	public static Fraction operator --(Fraction value) => value - One;
	public static Fraction operator *(Fraction a, Fraction b) => new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
	public static Fraction operator /(Integer numerator, Fraction denominator) => new(numerator * denominator.Denominator, denominator.Numerator);
	public static Fraction operator /(Fraction numerator, Integer denominator) => new(numerator.Numerator, numerator.Denominator * denominator);
	public static Fraction operator /(Fraction numerator, Fraction denominator) => numerator * denominator.Invert();
	public static bool operator >(Fraction a, Fraction b) => a.CompareTo(b) > 0;
	public static bool operator >=(Fraction a, Fraction b) => a.CompareTo(b) >= 0;
	public static bool operator <(Fraction a, Fraction b) => a.CompareTo(b) < 0;
	public static bool operator <=(Fraction a, Fraction b) => a.CompareTo(b) <= 0;
	public static bool operator ==(Fraction a, Fraction b) => a.Numerator == b.Numerator && a.Denominator == b.Denominator;
	public static bool operator !=(Fraction a, Fraction b) => !(a == b);

	public bool TryCastInteger([NotNullWhen(true)] out Integer? integer) {
		integer = Denominator == Integer.One ? Numerator : null;
		return integer.HasValue;
	}
	public static explicit operator Integer(Fraction value) => value.TryCastInteger(out Integer? integer) ? integer.Value : throw new InvalidCastException("Cannot cast " + nameof(Fraction) + " to " + nameof(Integer) + " as the " + nameof(Denominator) + " is not 1.");
	public static implicit operator Root(Fraction value) => new(Integer.One, value);

	public bool TryCastFastFraction([NotNullWhen(true)] out FastFraction? fastFraction) {
		if (Denominator.TryCastLong(out long? denominator) && Numerator.TryCastLong(out long? numerator)) {
			fastFraction = new(numerator.Value, denominator.Value);
		}
		else {
			fastFraction = null;
		}
		return fastFraction.HasValue;
	}

	public static implicit operator Fraction(decimal value) {
		long denominator = (long)Math.Pow(10D, value.Scale);
		long numerator = checked((long)(value * denominator));
		return new(new(numerator), new(denominator));
	}

	public int CompareTo(Fraction other) => (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);

	public override bool Equals(object? obj) => obj is Fraction fraction && Equals(fraction);
	public bool Equals(Fraction other) => other == this;

	public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

	public override string ToString() => TryCastInteger(out Integer? integer) ? integer.Value.ToString() : Numerator.ToString() + '/' + Denominator.ToString();
	public Integer Truncate() => Numerator.Value / Denominator.Value;
	public Integer RoundAwayFromZero() => Truncate() + Sign * (Numerator.Value % Denominator.Value == 0 ? 0 : 1);
	/// <summary>
	/// Approximation
	/// </summary>
	/// <returns></returns>
	public bool TryCastDecimal([NotNullWhen(true)] out decimal? decimalValue) {
		Integer quotientBig = DivideRemainder(out Fraction remainder);
		if (!quotientBig.TryCastDecimal(out var quotient)
			|| !remainder.Numerator.TryCastDecimal(out var numerator)
			|| !remainder.Denominator.TryCastDecimal(out var denominator)) {
			decimalValue = null;
			return false;
		}
		decimalValue = quotient + numerator / denominator;
		return true;
	}

	/// <summary>
	/// Approximation
	/// </summary>
	/// <returns></returns>
	public bool TryCastDouble([NotNullWhen(true)] out double? doubleValue) {
		Integer quotientBig = DivideRemainder(out Fraction remainder);
		if (!quotientBig.TryCastDouble(out var quotient)
			|| !remainder.Numerator.TryCastDouble(out var numerator)
			|| !remainder.Denominator.TryCastDouble(out var denominator)) {
			doubleValue = null;
			return false;
		}
		doubleValue = quotient + numerator / denominator;
		return true;
	}
	public static explicit operator double(Fraction fraction) {
		return fraction.TryCastDouble(out double? d) ? d.Value : double.NaN;
	}
	public static explicit operator float(Fraction fraction) {
		return fraction.TryCastDouble(out double? d) ? (float)d.Value : float.NaN;
	}

	public Integer DivideRemainder(out Integer remainder) {
		if (Denominator == Integer.One) {
			remainder = Integer.Zero;
			return Numerator;
		}

		if (Numerator.IsZero) {
			remainder = Integer.Zero;
			return Integer.Zero;
		}

		if (Numerator.IsNegative) {
			Integer whole = (-this).DivideRemainder(out remainder);
			remainder = -remainder;
			return -whole;
		}

		remainder = Numerator % Denominator;
		return Truncate();
	}

	public Integer DivideRemainder(out Fraction remainder) {
		Integer whole = DivideRemainder(out Integer modulo);
		remainder = new(modulo, Denominator);
		return whole;
	}

	public static Fraction Max(Fraction lhs, Fraction rhs) => rhs > lhs ? rhs : lhs;

	public static Fraction Min(Fraction lhs, Fraction rhs) => rhs > lhs ? lhs : rhs;
}