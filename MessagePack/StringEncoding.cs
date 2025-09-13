using System;
using System.Text;

namespace MessagePack
{
	// Token: 0x0200002C RID: 44
	internal static class StringEncoding
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000A34C File Offset: 0x0000854C
		internal unsafe static string GetString(this Encoding encoding, ReadOnlySpan<byte> bytes)
		{
			if (bytes.Length == 0)
			{
				return string.Empty;
			}
			fixed (byte* pinnableReference = bytes.GetPinnableReference())
			{
				byte* bytes2 = pinnableReference;
				return encoding.GetString(bytes2, bytes.Length);
			}
		}

		// Token: 0x040000C8 RID: 200
		internal static readonly Encoding UTF8 = new UTF8Encoding(false);
	}
}
