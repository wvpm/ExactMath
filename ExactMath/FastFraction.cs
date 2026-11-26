using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;

namespace ExactMath;

public readonly struct FastFraction : IEquatable<FastFraction>, IComparable<FastFraction>, IComparisonOperators<FastFraction, FastFraction, bool> {
	public static readonly FastFraction Zero = new(0L, 1L), One = new(1L, 1L), MinusOne = new(-1L, 1L);
	public long Numerator { get; }
	/// <summary>
	/// Always positive
	/// </summary>
	public long Denominator { get; }

	[JsonConstructor]
	public FastFraction(long numerator, long denominator) : this(numerator, denominator, true) { }

	private FastFraction(long numerator, long denominator, bool shouldSimplify) {
		if (denominator == 0) {
			throw new DivideByZeroException();
		}

		if (long.IsNegative(denominator)) {
			numerator = -numerator;
			denominator = -denominator;
		}

		if (shouldSimplify) {
			long gcd = FindGreatestCommonDivisor(numerator, denominator);
			if (gcd > 1) {
				numerator /= gcd;
				denominator /= gcd;
			}
		}

		Numerator = numerator;
		Denominator = denominator;
	}

	private static long FindGreatestCommonDivisor(long a, long b) {
		a = long.Abs(a);
		b = long.Abs(b);
		while (a != 0 && b != 0) {
			if (a > b) {
				a %= b;
			}
			else {
				b %= a;
			}
		}

		return a | b;
	}

	[JsonIgnore]
	public bool IsZero { get => Numerator == 0; }
	[JsonIgnore]
	public int Sign { get => long.Sign(Numerator); }
	[JsonIgnore]
	public bool IsNegative { get => long.IsNegative(Numerator); }
	[JsonIgnore]
	public bool IsNull { get => Denominator == 0; }

	public FastFraction Invert() => new(Denominator, Numerator, false);

	public FastFraction RaiseTo(long exponent) {
		if (exponent == 0) {
			return One;
		}

		if (this == One) {
			return One;
		}

		if (this == MinusOne) {
			return long.IsEvenInteger(exponent) ? One : MinusOne;
		}

		long numeratorPower, denominatorPower;
		if (long.IsNegative(exponent)) {
			numeratorPower = checked((long)Math.Pow(Denominator, -exponent));
			denominatorPower = checked((long)Math.Pow(Numerator, -exponent));
		}
		else {
			numeratorPower = checked((long)Math.Pow(Numerator, exponent));
			denominatorPower = checked((long)Math.Pow(Denominator, exponent));
		}

		return new(numeratorPower, denominatorPower);
	}

	public static FastFraction operator -(FastFraction a) => a * MinusOne;
	public static FastFraction operator +(FastFraction a, FastFraction b) => new(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
	public static FastFraction operator ++(FastFraction value) => value + One;
	public static FastFraction operator -(FastFraction a, FastFraction b) => a + -b;
	public static FastFraction operator --(FastFraction value) => value - One;
	public static FastFraction operator *(FastFraction a, FastFraction b) => new(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
	public static FastFraction operator /(long numerator, FastFraction denominator) => new(numerator * denominator.Denominator, denominator.Numerator);
	public static FastFraction operator /(FastFraction numerator, long denominator) => new(numerator.Numerator, numerator.Denominator * denominator);
	public static FastFraction operator /(FastFraction numerator, FastFraction denominator) => numerator * denominator.Invert();
	public static bool operator >(FastFraction a, FastFraction b) => a.CompareTo(b) > 0;
	public static bool operator >=(FastFraction a, FastFraction b) => a.CompareTo(b) >= 0;
	public static bool operator <(FastFraction a, FastFraction b) => a.CompareTo(b) < 0;
	public static bool operator <=(FastFraction a, FastFraction b) => a.CompareTo(b) <= 0;
	public static bool operator ==(FastFraction a, FastFraction b) => a.Numerator == b.Numerator && a.Denominator == b.Denominator;
	public static bool operator !=(FastFraction a, FastFraction b) => !(a == b);

	public bool TryCastInteger([NotNullWhen(true)] out long? integer) {
		integer = Denominator == 1L ? Numerator : null;
		return integer.HasValue;
	}
	public static explicit operator long(FastFraction value) => value.TryCastInteger(out long? integer) ? integer.Value : throw new InvalidCastException("Cannot cast " + nameof(FastFraction) + " to " + nameof(Int64) + " as the " + nameof(Denominator) + " is not 1.");

	public static implicit operator FastFraction(long numerator) => new(numerator, 1);
	public static explicit operator FastFraction(decimal value) {
		long denominator = (long)Math.Pow(10D, value.Scale);
		long numerator = checked((long)(value * denominator));
		return new(numerator, denominator);
	}

	public int CompareTo(FastFraction other) => ((Int128)Numerator * other.Denominator).CompareTo((Int128)other.Numerator * Denominator);

	public override bool Equals(object? obj) => obj is FastFraction fraction && Equals(fraction);
	public bool Equals(FastFraction other) => other == this;

	public override int GetHashCode() => HashCode.Combine(Numerator, Denominator);

	public override string ToString() => TryCastInteger(out long? integer) ? integer.Value.ToString() : Numerator.ToString() + '/' + Denominator.ToString();
	public long MultiplyTruncate(long value) => (long)((Int128)value * Numerator / Denominator);
	public long Truncate() => Numerator / Denominator;
	public long RoundAwayFromZero() => Truncate() + Sign * (Numerator % Denominator == 0 ? 0 : 1);
	public long TruncateToNearestMultiple(long value) {
		return (value / Numerator) * Numerator;
	}

	public static implicit operator Fraction(FastFraction fraction) {
		return new(fraction.Numerator, fraction.Denominator);
	}

	/// <summary>
	/// Approximation
	/// </summary>
	/// <returns></returns>
	public static explicit operator decimal(FastFraction fraction) {
		return (decimal)fraction.Numerator / fraction.Denominator;
	}
	public static explicit operator double(FastFraction fraction) {
		return (double)fraction.Numerator / fraction.Denominator;
	}
	public static explicit operator float(FastFraction fraction) {
		return (float)fraction.Numerator / fraction.Denominator;
	}

	public long DivideRemainder(out long remainder) {
		if (Denominator == 1L) {
			remainder = 0L;
			return Numerator;
		}

		if (Numerator == 0L) {
			remainder = 0L;
			return 0L;
		}

		if (long.IsNegative(Numerator)) {
			long whole = (-this).DivideRemainder(out remainder);
			remainder = -remainder;
			return -whole;
		}

		remainder = Numerator % Denominator;
		return Truncate();
	}

	public long DivideRemainder(out FastFraction remainder) {
		long whole = DivideRemainder(out long modulo);
		remainder = new(modulo, Denominator);
		return whole;
	}

	public static FastFraction Max(FastFraction lhs, FastFraction rhs) => rhs > lhs ? rhs : lhs;

	public static FastFraction Min(FastFraction lhs, FastFraction rhs) => rhs > lhs ? lhs : rhs;
}