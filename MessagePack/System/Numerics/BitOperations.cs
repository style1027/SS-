using System;
using System.Runtime.CompilerServices;

namespace System.Numerics
{
	/// <summary>
	/// Utility methods for intrinsic bit-twiddling operations.
	/// The methods use hardware intrinsics when available on the underlying platform,
	/// otherwise they use optimized software fallbacks.
	/// </summary>
	// Token: 0x0200000C RID: 12
	internal static class BitOperations
	{
		/// <summary>
		/// Rotates the specified value left by the specified number of bits.
		/// Similar in behavior to the x86 instruction ROL.
		/// </summary>
		/// <param name="value">The value to rotate.</param>
		/// <param name="offset">The number of bits to rotate by.
		/// Any value outside the range [0..31] is treated as congruent mod 32.</param>
		/// <returns>The rotated value.</returns>
		// Token: 0x06000041 RID: 65 RVA: 0x00002FD0 File Offset: 0x000011D0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static uint RotateLeft(uint value, int offset)
		{
			return value << offset | value >> checked(32 - offset);
		}
	}
}
