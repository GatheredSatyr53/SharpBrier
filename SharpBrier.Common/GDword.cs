namespace SharpBrier.Common
{
    public abstract class GDword<WL, WH> : IGenericCVMarker<int>
        where WL : IGenericCVMarker<short>
        where WH : IGenericCVMarker<short>
    {
        private GDword()
        {
        }

        public static int Value { get; } = (WH.Value << 16) | (ushort)WL.Value;
    }
}
