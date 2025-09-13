using System;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000031 RID: 49
	internal class Adler32
	{
		// Token: 0x0600026C RID: 620 RVA: 0x0000F8C4 File Offset: 0x0000DAC4
		public void Update(byte data)
		{
			bool flag = this.pend >= 5550;
			if (flag)
			{
				this.updateModulus();
			}
			this.a += (uint)data;
			this.b += this.a;
			this.pend++;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000F91E File Offset: 0x0000DB1E
		public void Update(byte[] data)
		{
			this.Update(data, 0, data.Length);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000F930 File Offset: 0x0000DB30
		public void Update(byte[] data, int offset, int length)
		{
			int num = 5550 - this.pend;
			for (int i = 0; i < length; i++)
			{
				bool flag = i == num;
				if (flag)
				{
					this.updateModulus();
					num = i + 5550;
				}
				this.a += (uint)data[i + offset];
				this.b += this.a;
				this.pend++;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000F9A9 File Offset: 0x0000DBA9
		public void Reset()
		{
			this.a = 1U;
			this.b = 0U;
			this.pend = 0;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000F9C1 File Offset: 0x0000DBC1
		private void updateModulus()
		{
			this.a %= 65521U;
			this.b %= 65521U;
			this.pend = 0;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000F9F0 File Offset: 0x0000DBF0
		public uint GetValue()
		{
			bool flag = this.pend > 0;
			if (flag)
			{
				this.updateModulus();
			}
			return this.b << 16 | this.a;
		}

		// Token: 0x04000141 RID: 321
		private uint a = 1U;

		// Token: 0x04000142 RID: 322
		private uint b;

		// Token: 0x04000143 RID: 323
		private const int _base = 65521;

		// Token: 0x04000144 RID: 324
		private const int _nmax = 5550;

		// Token: 0x04000145 RID: 325
		private int pend;
	}
}
