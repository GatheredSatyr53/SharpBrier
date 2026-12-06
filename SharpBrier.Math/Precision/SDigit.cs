using SharpBrier.Common;

namespace SharpBrier.Math.Precision
{
    public abstract class SDigit<T> : IIntGenericMarker where T : IIntGenericMarker
    {
        public static int Value { get; } = 10 * T.Value;
    }
}
