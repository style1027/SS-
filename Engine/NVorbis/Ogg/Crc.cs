using System;

namespace NVorbis.Ogg
{
	// Token: 0x02000018 RID: 24
	internal class Crc
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00008F2C File Offset: 0x0000712C
		static Crc()
		{
			for (uint num = 0U; num < 256U; num += 1U)
			{
				uint num2 = num << 24;
				for (int i = 0; i < 8; i++)
				{
					num2 = (num2 << 1 ^ ((num2 >= 2147483648U) ? 79764919U : 0U));
				}
				Crc.crcTable[(int)num] = num2;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008F95 File Offset: 0x00007195
		public Crc()
		{
			this.Reset();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00008FA6 File Offset: 0x000071A6
		public void Reset()
		{
			this._crc = 0U;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008FB0 File Offset: 0x000071B0
		public void Update(int nextVal)
		{
			this._crc = (this._crc << 8 ^ Crc.crcTable[(int)(checked((IntPtr)(unchecked((long)nextVal ^ (long)((ulong)(this._crc >> 24))))))]);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00008FD8 File Offset: 0x000071D8
		public bool Test(uint checkCrc)
		{
			return this._crc == checkCrc;
		}

		// Token: 0x04000097 RID: 151
		private const uint CRC32_POLY = 79764919U;

		// Token: 0x04000098 RID: 152
		private static uint[] crcTable = new uint[256];

		// Token: 0x04000099 RID: 153
		private uint _crc;
	}
}
