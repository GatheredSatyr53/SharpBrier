using SharpBrier.Common;

namespace SharpBrier.Math.Precision
{
    public abstract class SDigit<T> : IGenericCVMarker<int> where T : IGenericCVMarker<int>
    {
        private SDigit()
        {

        }

        public static int Value { get; } = MathStatics.IntPow(10, T.Value);
    }
}
