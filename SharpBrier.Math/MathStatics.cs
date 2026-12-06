using System.Numerics;

namespace SharpBrier.Math
{
    internal static class MathStatics
    {
        public static T IntPow<T>(this T number, int pow) where T : INumber<T>
        {
            if (pow > 1 || pow < -1)
            {
                T s = IntPow(number, pow / 2);
                T r = (pow % 2) switch
                {
                    1 => number,
                    -1 => T.One / number,
                    _ => T.One
                };
                return s * s * r;
            }
            else if (pow == 1)
            {
                return number;
            }
            else if (pow == -1)
            {
                return T.One / number;
            }
            else
            {
                return T.One;
            }
        }
    }
}
