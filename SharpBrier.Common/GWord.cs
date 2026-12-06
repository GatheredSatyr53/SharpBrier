namespace SharpBrier.Common
{
    public abstract class GWord<BL, BH> : IGenericCVMarker<short>, IGenericCVMarker<int>
        where BL : IGenericCVMarker<byte>
        where BH : IGenericCVMarker<byte>
    {
        private static readonly int value = (BH.Value << 8) | BL.Value;

        private GWord()
        {
        }
        
        public static short Value { get; } = (short)value;

        static int IGenericCVMarker<int>.Value => value;
    }
}
