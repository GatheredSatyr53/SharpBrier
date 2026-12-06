namespace SharpBrier.Common
{
    public interface IGenericCVMarker<T>
    {
        static abstract T Value { get; }
    }

    public abstract class Bit0 : IGenericCVMarker<int>, IGenericCVMarker<bool>
    {
        private Bit0()
        {

        }

        public static bool Value => false;

        static int IGenericCVMarker<int>.Value => 0;
    }

    public abstract class Bit0<T> : IGenericCVMarker<int> where T : IGenericCVMarker<int>
    {
        private Bit0()
        {

        }

        public static int Value { get; } = 2 * T.Value;
    }

    public abstract class Bit1 : IGenericCVMarker<int>, IGenericCVMarker<bool>
    {
        private Bit1()
        {

        }

        public static bool Value => true;

        static int IGenericCVMarker<int>.Value => 1;
    }

    public abstract class Bit1<T> : IGenericCVMarker<int> where T : IGenericCVMarker<int>
    {
        private Bit1()
        {

        }

        public static int Value { get; } = 2 * T.Value + 1;
    }
}
