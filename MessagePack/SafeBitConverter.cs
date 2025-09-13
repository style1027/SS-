using System;
using System.Runtime.InteropServices;

namespace MessagePack
{
	// Token: 0x02000027 RID: 39
	internal static class SafeBitConverter
	{
		// Token: 0x06000186 RID: 390 RVA: 0x0000961C File Offset: 0x0000781C
		internal unsafe static long ToInt64(ReadOnlySpan<byte> value)
		{
			return *MemoryMarshal.Cast<byte, long>(value)[0];
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00009639 File Offset: 0x00007839
		internal static ulong ToUInt64(ReadOnlySpan<byte> value)
		{
			return (ulong)SafeBitConverter.ToInt64(value);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009644 File Offset: 0x00007844
		internal unsafe static ushort ToUInt16(ReadOnlySpan<byte> value)
		{
			return *MemoryMarshal.Cast<byte, ushort>(value)[0];
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009664 File Offset: 0x00007864
		internal unsafe static uint ToUInt32(ReadOnlySpan<byte> value)
		{
			return *MemoryMarshal.Cast<byte, uint>(value)[0];
		}
	}
}
