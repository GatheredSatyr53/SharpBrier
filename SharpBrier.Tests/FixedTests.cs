using Tenths = SharpBrier.Math.Fixed<int, SharpBrier.Math.Precision.SDigit<SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>>;
using LongTenths = SharpBrier.Math.Fixed<long, SharpBrier.Math.Precision.SDigit<SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>>;
using ByteHundredths = SharpBrier.Math.Fixed<sbyte, SharpBrier.Math.Precision.SDigit<SharpBrier.Common.Bit0<SharpBrier.Common.Bit1<SharpBrier.Common.BitS>>>>;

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
    }
}
