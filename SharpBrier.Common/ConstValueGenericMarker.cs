namespace SharpBrier.Common
{
    public interface IConstValueGenericMarker<T>
    {
        static abstract T Value { get; }
    }

    public interface IIntGenericMarker : IConstValueGenericMarker<int>
    {
    }

    public abstract class Bit0 : IIntGenericMarker
    {
        private Bit0()
        {

        }

        public static int Value => 0;
    }

    public abstract class Bit0<T> : IIntGenericMarker where T : IIntGenericMarker
    {
        private Bit0()
        {

        }

        public static int Value { get; } = 2 * T.Value;
    }

    public abstract class Bit1 : IIntGenericMarker
    {
        private Bit1()
        {

        }

        public static int Value => 1;
    }

    public abstract class Bit1<T> : IIntGenericMarker where T : IIntGenericMarker
    {
        private Bit1()
        {

        }

        public static int Value { get; } = 2 * T.Value + 1;
    }
}
