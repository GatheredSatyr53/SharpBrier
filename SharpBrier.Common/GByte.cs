namespace SharpBrier.Common
{
    public abstract class GByte<B0, B1, B2, B3, B4, B5, B6, B7> : IGenericCVMarker<byte>, IGenericCVMarker<int>
        where B0 : IGenericCVMarker<bool>
        where B1 : IGenericCVMarker<bool>
        where B2 : IGenericCVMarker<bool>
        where B3 : IGenericCVMarker<bool>
        where B4 : IGenericCVMarker<bool>
        where B5 : IGenericCVMarker<bool>
        where B6 : IGenericCVMarker<bool>
        where B7 : IGenericCVMarker<bool>
    {
        private static readonly int value = GetValue();

        private GByte()
        {
        }

        public static byte Value { get; } = (byte)value;

        static int IGenericCVMarker<int>.Value => value;

        private static int GetValue()
        {
            bool[] buffer = [B7.Value, B6.Value, B5.Value, B4.Value, B3.Value, B2.Value, B1.Value, B0.Value];
            int result = 0;
            for (int i = 0; i < buffer.Length; i++)
            {
                if (buffer[i])
                {
                    result |= 1 << i;
                }
            }
            return result;
        }
    }
}
