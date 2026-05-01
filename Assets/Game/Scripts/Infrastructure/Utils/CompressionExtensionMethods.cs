using System.Runtime.CompilerServices;

namespace Infrastructure.Utils
{
    public static class CompressionExtensionMethods
    {
        /// <summary>
        /// Compresses float value up to 1 with high precision
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static short CompressOne(this float value)
        {
            return (short)(value * short.MaxValue);
        }

        /// <summary>
        /// Decomresses one float from short
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static float DecompressFloatOne(this short value)
        {
            return value / (float)short.MaxValue;
        }
    }
}