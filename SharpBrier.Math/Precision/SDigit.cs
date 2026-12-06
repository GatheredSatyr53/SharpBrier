using SharpBrier.Common;

namespace SharpBrier.Math.Precision
{
    public abstract class SDigit<T> : IGenericCVMarker<uint> where T : IGenericCVMarker<int>
    {
        private SDigit()
        {

        }

        public static uint Value { get; } = T.Value <= 9 && T.Value >= 0 ? MathStatics.IntPow(10u, T.Value) : throw new ArgumentOutOfRangeException(nameof(T.Value));
    }
}
