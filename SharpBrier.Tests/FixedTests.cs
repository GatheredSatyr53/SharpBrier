using SharpBrier.Common;
using SharpBrier.Math;
using System.Numerics;
using Tenths = SharpBrier.Math.Fixed<int, SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>;
using LongTenths = SharpBrier.Math.Fixed<long, SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>;
using ByteHundredths = SharpBrier.Math.Fixed<sbyte, SharpBrier.Common.Bit0<SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>>;

namespace SharpBrier.Tests
{
    public class FixedTests
    {
        [Fact]
        public void CreateCheckedScalesIntegerBeforeCheckingStorageRange()
        {
            LongTenths fromInt = LongTenths.CreateChecked(int.MaxValue);
            LongTenths fromLong = LongTenths.CreateChecked((long)int.MaxValue);

            Assert.True(fromInt == fromLong);
            Assert.True(fromInt > LongTenths.Zero);
            Assert.Throws<OverflowException>(() => Tenths.CreateChecked(int.MaxValue));
        }

        [Fact]
        public void CreateCheckedPreservesRepresentableFractionalValues()
        {
            Tenths half = Tenths.One / Tenths.CreateChecked(2);

            Assert.True(Tenths.CreateChecked(0.5m) == half);
            Assert.True(Tenths.CreateChecked(1.5m) == Tenths.One + half);
            Assert.True(Tenths.CreateChecked(-0.5d) == -half);
        }

        [Fact]
        public void CreateCheckedTruncatesTowardZeroAfterScaling()
        {
            Assert.True(Tenths.CreateChecked(1.59m) == Tenths.CreateChecked(1.5m));
            Assert.True(Tenths.CreateChecked(-1.59m) == Tenths.CreateChecked(-1.5m));
        }

        [Fact]
        public void IncrementAndDecrementUseOneWholeUnit()
        {
            Tenths value = Tenths.CreateChecked(1.5m);

            Assert.True(Tenths.One == Tenths.CreateChecked(1));
            Assert.True(Tenths.NegativeOne == Tenths.CreateChecked(-1));
            Assert.True(++value == Tenths.CreateChecked(2.5m));
            Assert.True(--value == Tenths.CreateChecked(1.5m));
        }

        [Fact]
        public void BoundsUseTheFullStorageRange()
        {
            Assert.True(Tenths.MinValue == Tenths.CreateChecked(-214748364.8m));
            Assert.True(Tenths.MaxValue == Tenths.CreateChecked(214748364.7m));
        }

        [Fact]
        public void MultiplicationHandlesIntermediateOverflow()
        {
            Tenths result = Tenths.CreateChecked(100000) * Tenths.CreateChecked(1000);

            Assert.True(result == Tenths.CreateChecked(100000000));
        }

        [Fact]
        public void DivisionScalesTheResultAndTruncatesTowardZero()
        {
            Tenths two = Tenths.CreateChecked(2);

            Assert.True(Tenths.CreateChecked(3) / two == Tenths.CreateChecked(1.5m));
            Assert.True(Tenths.CreateChecked(-0.5m) / two == Tenths.CreateChecked(-0.2m));
        }

        [Fact]
        public void RemainderKeepsTheOperandScale()
        {
            Tenths result = Tenths.CreateChecked(5.5m) % Tenths.CreateChecked(2);

            Assert.True(result == Tenths.CreateChecked(1.5m));
        }

        [Fact]
        public void IntegerParityWorksWhenTwiceTheScaleDoesNotFitInStorage()
        {
            ByteHundredths half = ByteHundredths.CreateChecked(0.5m);

            Assert.True(ByteHundredths.IsEvenInteger(ByteHundredths.Zero));
            Assert.True(ByteHundredths.IsOddInteger(ByteHundredths.One));
            Assert.False(ByteHundredths.IsEvenInteger(half));
            Assert.False(ByteHundredths.IsOddInteger(half));
        }

        [Fact]
        public void ScaleFitsAtTheMaximumPrecisionForEachStorageType()
        {
            AssertUsableScale<sbyte, Digits2>();
            AssertUsableScale<long, Digits18>();
            AssertUsableScale<Int128, Digits38>();
        }

        [Fact]
        public void ScaleWithZeroFractionalDigitsRepresentsWholeNumbers()
        {
            AssertUsableScale<int, BitS>();
            Assert.True(Fixed<int, BitS>.CreateChecked(0.9m) == Fixed<int, BitS>.Zero);
        }

        [Fact]
        public void ScaleRejectsPrecisionBeyondTheStorageRange()
        {
            AssertInvalidPrecision<sbyte, Digits3>();
            AssertInvalidPrecision<long, Digits19>();
            AssertInvalidPrecision<Int128, Digits39>();
        }

        [Fact]
        public void ScaleRejectsExtremePrecision()
        {
            AssertInvalidPrecision<int, NegativeDigits>();
            AssertInvalidPrecision<int, MaximumDigits>();
        }

        private static void AssertUsableScale<TInner, TPrecision>()
            where TInner : IBinaryInteger<TInner>, ISignedNumber<TInner>, IMinMaxValue<TInner>
            where TPrecision : IGenericCVMarker<int>
        {
            Assert.True(Fixed<TInner, TPrecision>.One > Fixed<TInner, TPrecision>.Zero);
            Assert.True(Fixed<TInner, TPrecision>.CreateChecked(1) == Fixed<TInner, TPrecision>.One);
        }

        private static void AssertInvalidPrecision<TInner, TPrecision>()
            where TInner : IBinaryInteger<TInner>, ISignedNumber<TInner>, IMinMaxValue<TInner>
            where TPrecision : IGenericCVMarker<int>
        {
            var exception = Assert.Throws<TypeInitializationException>(() => Fixed<TInner, TPrecision>.One);
            Assert.IsType<ArgumentOutOfRangeException>(exception.InnerException);
        }

        private readonly struct Digits2 : IGenericCVMarker<int> { public static int Value => 2; }
        private readonly struct Digits3 : IGenericCVMarker<int> { public static int Value => 3; }
        private readonly struct Digits18 : IGenericCVMarker<int> { public static int Value => 18; }
        private readonly struct Digits19 : IGenericCVMarker<int> { public static int Value => 19; }
        private readonly struct Digits38 : IGenericCVMarker<int> { public static int Value => 38; }
        private readonly struct Digits39 : IGenericCVMarker<int> { public static int Value => 39; }
        private readonly struct NegativeDigits : IGenericCVMarker<int> { public static int Value => -1; }
        private readonly struct MaximumDigits : IGenericCVMarker<int> { public static int Value => int.MaxValue; }
    }
}
