namespace SharpBrier.Common
{
    public interface IGenericCVMarker<T>
    {
        static abstract T Value { get; }
    }

    public abstract class BitF : IGenericCVMarker<bool>
    {
        private BitF()
        {

        }

        public static bool Value => false;
    }

    public abstract class Bit0<T> : IGenericCVMarker<int> where T : IGenericCVMarker<int>
    {
        private Bit0()
        {

        }

        public static int Value { get; } = checked(2 * T.Value);
    }

    public abstract class BitT : IGenericCVMarker<bool>
    {
        private BitT()
        {

        }

        public static bool Value => true;
    }

    public abstract class Bit1<T> : IGenericCVMarker<int> where T : IGenericCVMarker<int>
    {
        private Bit1()
        {

        }

        public static int Value { get; } = checked(2 * T.Value + 1);
    }

    public abstract class BitS : IGenericCVMarker<int>
    {
        public static int Value => 0;
    }
}
