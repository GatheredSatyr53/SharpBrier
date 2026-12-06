using SharpBrier.Common;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharpBrier.Math
{
    public readonly struct Fixed<TInner, TPrecision> : INumber<Fixed<TInner, TPrecision>>, ISignedNumber<Fixed<TInner, TPrecision>>, IMinMaxValue<Fixed<TInner, TPrecision>>
        where TInner : IBinaryInteger<TInner>, ISignedNumber<TInner>, IMinMaxValue<TInner>
        where TPrecision : IGenericCVMarker<int>
    {
        private static readonly TInner scale = CreateScale(TPrecision.Value);

        private readonly static Fixed<TInner, TPrecision> one = new(scale);
        private readonly static Fixed<TInner, TPrecision> zero = new(TInner.Zero);
        private readonly static Fixed<TInner, TPrecision> negativeOne = new(-scale);
        private readonly static Fixed<TInner, TPrecision> maxValue = new(TInner.MaxValue);
        private readonly static Fixed<TInner, TPrecision> minValue = new(TInner.MinValue);

        private readonly TInner inner;

        private Fixed(TInner inner)
        {
            this.inner = inner;
        }

        public static Fixed<TInner, TPrecision> One => one;

        public static int Radix => 10;

        public static Fixed<TInner, TPrecision> Zero => zero;

        public static Fixed<TInner, TPrecision> AdditiveIdentity => zero;

        public static Fixed<TInner, TPrecision> MultiplicativeIdentity => one;

        public static Fixed<TInner, TPrecision> NegativeOne => negativeOne;

        public static Fixed<TInner, TPrecision> MaxValue => maxValue;

        public static Fixed<TInner, TPrecision> MinValue => minValue;

        private static TInner CreateScale(int digits)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(digits);

            TInner result = TInner.One;
            if (digits == 0)
                return result;

            TInner ten = TInner.CreateChecked(10);
            TInner limit = TInner.MaxValue / ten;

            for (int i = 0; i < digits; i++)
            {
                if (result > limit)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(digits), digits,
                        $"Масштаб 10^{digits} не помещается в {typeof(TInner).Name}.");
                }

                result *= ten;
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Fixed<TInner, TPrecision> Abs(Fixed<TInner, TPrecision> value)
        {
            return new Fixed<TInner, TPrecision>(TInner.Abs(value.inner));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Fixed<TInner, TPrecision> CreateChecked<TOther>(TOther value) where TOther : INumberBase<TOther>
        {
            if (TOther.IsInteger(value))
            {
                BigInteger scaled = BigInteger.CreateChecked(value) * BigInteger.CreateChecked(scale);
                return new(TInner.CreateChecked(scaled));
            }

            TOther scaledFraction = checked(value * TOther.CreateChecked(scale));
            return new(TInner.CreateChecked(scaledFraction));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsCanonical(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsCanonical(value.inner);
        }

        public static bool IsComplexNumber(Fixed<TInner, TPrecision> value)
        {
            return false;
        }

        public static bool IsEvenInteger(Fixed<TInner, TPrecision> value)
        {
            return IsInteger(value) && TInner.IsEvenInteger(value.inner / scale);
        }

        public static bool IsFinite(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsFinite(value.inner);
        }

        public static bool IsImaginaryNumber(Fixed<TInner, TPrecision> value)
        {
            return false;
        }

        public static bool IsInfinity(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsInfinity(value.inner);
        }

        public static bool IsInteger(Fixed<TInner, TPrecision> value)
        {
            return value.inner % scale == TInner.Zero;
        }

        public static bool IsNaN(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsNaN(value.inner);
        }

        public static bool IsNegative(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsNegative(value.inner);
        }

        public static bool IsNegativeInfinity(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsNegativeInfinity(value.inner);
        }

        public static bool IsNormal(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsNormal(value.inner);
        }

        public static bool IsOddInteger(Fixed<TInner, TPrecision> value)
        {
            return IsInteger(value) && !IsEvenInteger(value);
        }

        public static bool IsPositive(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsPositive(value.inner);
        }

        public static bool IsPositiveInfinity(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsPositiveInfinity(value.inner);
        }

        public static bool IsRealNumber(Fixed<TInner, TPrecision> value)
        {
            return true;
        }

        public static bool IsSubnormal(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsSubnormal(value.inner);
        }

        public static bool IsZero(Fixed<TInner, TPrecision> value)
        {
            return TInner.IsZero(value.inner);
        }

        public static Fixed<TInner, TPrecision> MaxMagnitude(Fixed<TInner, TPrecision> x, Fixed<TInner, TPrecision> y)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> MaxMagnitudeNumber(Fixed<TInner, TPrecision> x, Fixed<TInner, TPrecision> y)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> MinMagnitude(Fixed<TInner, TPrecision> x, Fixed<TInner, TPrecision> y)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> MinMagnitudeNumber(Fixed<TInner, TPrecision> x, Fixed<TInner, TPrecision> y)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> Parse(string s, NumberStyles style, IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> Parse(ReadOnlySpan<char> s, IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> Parse(string s, IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertFromChecked<TOther>(TOther value, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertFromSaturating<TOther>(TOther value, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertFromTruncating<TOther>(TOther value, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertToChecked<TOther>(Fixed<TInner, TPrecision> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertToSaturating<TOther>(Fixed<TInner, TPrecision> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryConvertToTruncating<TOther>(Fixed<TInner, TPrecision> value, [MaybeNullWhen(false)] out TOther result) where TOther : INumberBase<TOther>
        {
            throw new NotImplementedException();
        }

        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result)
        {
            throw new NotImplementedException();
        }

        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result)
        {
            throw new NotImplementedException();
        }

        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result)
        {
            throw new NotImplementedException();
        }

        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out Fixed<TInner, TPrecision> result)
        {
            throw new NotImplementedException();
        }

        public int CompareTo(object? obj)
        {
            throw new NotImplementedException();
        }

        public int CompareTo(Fixed<TInner, TPrecision> other)
        {
            throw new NotImplementedException();
        }

        public bool Equals(Fixed<TInner, TPrecision> other)
        {
            throw new NotImplementedException();
        }

        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            throw new NotImplementedException();
        }

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            throw new NotImplementedException();
        }

        public static Fixed<TInner, TPrecision> operator +(Fixed<TInner, TPrecision> value)
        {
            return value;
        }

        public static Fixed<TInner, TPrecision> operator +(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return new Fixed<TInner, TPrecision>(left.inner + right.inner);
        }

        public static Fixed<TInner, TPrecision> operator -(Fixed<TInner, TPrecision> value)
        {
            return new Fixed<TInner, TPrecision>(-value.inner);
        }

        public static Fixed<TInner, TPrecision> operator -(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left + (-right);
        }

        public static Fixed<TInner, TPrecision> operator ++(Fixed<TInner, TPrecision> value)
        {
            return value + one;
        }

        public static Fixed<TInner, TPrecision> operator --(Fixed<TInner, TPrecision> value)
        {
            return value - one;
        }

        public static Fixed<TInner, TPrecision> operator *(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            BigInteger product = BigInteger.CreateChecked(left.inner)
                   * BigInteger.CreateChecked(right.inner);
            BigInteger scaled = product / BigInteger.CreateChecked(scale);
            return new Fixed<TInner, TPrecision>(TInner.CreateChecked(scaled));
        }

        public static Fixed<TInner, TPrecision> operator /(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            BigInteger product = BigInteger.CreateChecked(left.inner)
                   * BigInteger.CreateChecked(scale);
            BigInteger scaled = product / BigInteger.CreateChecked(right.inner);
            return new Fixed<TInner, TPrecision>(TInner.CreateChecked(scaled));
        }

        public static Fixed<TInner, TPrecision> operator %(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return new Fixed<TInner, TPrecision>(left.inner % right.inner);
        }

        public static bool operator ==(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner == right.inner;
        }

        public static bool operator !=(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner != right.inner;
        }

        public static bool operator <(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner < right.inner;
        }

        public static bool operator >(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner > right.inner;
        }

        public static bool operator <=(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner <= right.inner;
        }

        public static bool operator >=(Fixed<TInner, TPrecision> left, Fixed<TInner, TPrecision> right)
        {
            return left.inner >= right.inner;
        }

        public override bool Equals(object obj)
        {
            throw new NotImplementedException();
        }

        public override int GetHashCode()
        {
            throw new NotImplementedException();
        }
    }
}
