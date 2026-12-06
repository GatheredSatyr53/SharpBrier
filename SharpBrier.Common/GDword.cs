namespace SharpBrier.Common
{
    public abstract class GDword<WL, WH> : IGenericCVMarker<int>
        where WL : IGenericCVMarker<short>
        where WH : IGenericCVMarker<short>
    {
        private GDword()
        {
        }

        public static int Value { get; } = WL.Value << 16 + WH.Value;
    }
}
