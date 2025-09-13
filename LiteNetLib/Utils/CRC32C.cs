using System;

namespace LiteNetLib.Utils
{
	// Token: 0x0200002B RID: 43
	public static class CRC32C
	{
		// Token: 0x0600013E RID: 318 RVA: 0x000099F8 File Offset: 0x00007BF8
		static CRC32C()
		{
			for (uint i = 0U; i < 256U; i += 1U)
			{
				uint res = i;
				for (int t = 0; t < 16; t++)
				{
					for (int j = 0; j < 8; j++)
					{
						res = (((res & 1U) == 1U) ? (2197175160U ^ res >> 1) : (res >> 1));
					}
					CRC32C.Table[(int)(checked((IntPtr)(unchecked((long)(t * 256) + (long)((ulong)i)))))] = res;
				}
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00009A80 File Offset: 0x00007C80
		public static uint Compute(byte[] input, int offset, int length)
		{
			uint crcLocal = uint.MaxValue;
			while (length >= 16)
			{
				uint a = CRC32C.Table[768 + (int)input[offset + 12]] ^ CRC32C.Table[512 + (int)input[offset + 13]] ^ CRC32C.Table[256 + (int)input[offset + 14]] ^ CRC32C.Table[(int)input[offset + 15]];
				uint b = CRC32C.Table[1792 + (int)input[offset + 8]] ^ CRC32C.Table[1536 + (int)input[offset + 9]] ^ CRC32C.Table[1280 + (int)input[offset + 10]] ^ CRC32C.Table[1024 + (int)input[offset + 11]];
				uint c = CRC32C.Table[2816 + (int)input[offset + 4]] ^ CRC32C.Table[2560 + (int)input[offset + 5]] ^ CRC32C.Table[2304 + (int)input[offset + 6]] ^ CRC32C.Table[2048 + (int)input[offset + 7]];
				uint d = CRC32C.Table[3840 + (int)((byte)crcLocal ^ input[offset])] ^ CRC32C.Table[3584 + (int)((byte)(crcLocal >> 8) ^ input[offset + 1])] ^ CRC32C.Table[3328 + (int)((byte)(crcLocal >> 16) ^ input[offset + 2])] ^ CRC32C.Table[(int)(3072U + (crcLocal >> 24 ^ (uint)input[offset + 3]))];
				crcLocal = (d ^ c ^ b ^ a);
				offset += 16;
				length -= 16;
			}
			while (--length >= 0)
			{
				crcLocal = (CRC32C.Table[(int)((byte)(crcLocal ^ (uint)input[offset++]))] ^ crcLocal >> 8);
			}
			return crcLocal ^ uint.MaxValue;
		}

		// Token: 0x0400012D RID: 301
		public const int ChecksumSize = 4;

		// Token: 0x0400012E RID: 302
		private const uint Poly = 2197175160U;

		// Token: 0x0400012F RID: 303
		private static readonly uint[] Table = new uint[4096];
	}
}
