using SharpBrier.Common;

namespace SharpBrier.Math.Generic
{
    public abstract class Mult<T1, T2> : IIntGenericMarker
        where T1 : IIntGenericMarker
        where T2 : IIntGenericMarker
    {
        public static int Value => checked(T1.Value * T2.Value);
    }
}
