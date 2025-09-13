using System;

namespace Hjg.Pngcs.Zlib
{
	// Token: 0x02000034 RID: 52
	internal class CRC32
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0000FAEF File Offset: 0x0000DCEF
		public CRC32() : this(3988292384U, uint.MaxValue)
		{
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000FAFF File Offset: 0x0000DCFF
		public CRC32(uint polynomial, uint seed)
		{
			this.table = CRC32.InitializeTable(polynomial);
			this.seed = seed;
			this.hash = seed;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000FB23 File Offset: 0x0000DD23
		public void Update(byte[] buffer)
		{
			this.Update(buffer, 0, buffer.Length);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000FB34 File Offset: 0x0000DD34
		public void Update(byte[] buffer, int start, int length)
		{
			int num = 0;
			int num2 = start;
			while (num < length)
			{
				this.hash = (this.hash >> 8 ^ this.table[(int)((uint)buffer[num2] ^ (this.hash & 255U))]);
				num++;
				num2++;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000FB80 File Offset: 0x0000DD80
		public uint GetValue()
		{
			return ~this.hash;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000FB99 File Offset: 0x0000DD99
		public void Reset()
		{
			this.hash = this.seed;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000FBA8 File Offset: 0x0000DDA8
		private static uint[] InitializeTable(uint polynomial)
		{
			bool flag = polynomial == 3988292384U && CRC32.defaultTable != null;
			uint[] result;
			if (flag)
			{
				result = CRC32.defaultTable;
			}
			else
			{
				uint[] array = new uint[256];
				for (int i = 0; i < 256; i++)
				{
					uint num = (uint)i;
					for (int j = 0; j < 8; j++)
					{
						num = (((num & 1U) != 1U) ? (num >> 1) : (num >> 1 ^ polynomial));
					}
					array[i] = num;
				}
				bool flag2 = polynomial == 3988292384U;
				if (flag2)
				{
					CRC32.defaultTable = array;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x0400014C RID: 332
		private const uint defaultPolynomial = 3988292384U;

		// Token: 0x0400014D RID: 333
		private const uint defaultSeed = 4294967295U;

		// Token: 0x0400014E RID: 334
		private static uint[] defaultTable;

		// Token: 0x0400014F RID: 335
		private uint hash;

		// Token: 0x04000150 RID: 336
		private uint seed;

		// Token: 0x04000151 RID: 337
		private uint[] table;
	}
}
