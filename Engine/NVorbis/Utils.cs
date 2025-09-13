using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace NVorbis
{
	// Token: 0x0200000E RID: 14
	internal static class Utils
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000054B0 File Offset: 0x000036B0
		internal static int ilog(int x)
		{
			int num = 0;
			while (x > 0)
			{
				num++;
				x >>= 1;
			}
			return num;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000054DC File Offset: 0x000036DC
		internal static uint BitReverse(uint n)
		{
			return Utils.BitReverse(n, 32);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000054F8 File Offset: 0x000036F8
		internal static uint BitReverse(uint n, int bits)
		{
			n = ((n & 2863311530U) >> 1 | (n & 1431655765U) << 1);
			n = ((n & 3435973836U) >> 2 | (n & 858993459U) << 2);
			n = ((n & 4042322160U) >> 4 | (n & 252645135U) << 4);
			n = ((n & 4278255360U) >> 8 | (n & 16711935U) << 8);
			return (n >> 16 | n << 16) >> 32 - bits;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005570 File Offset: 0x00003770
		internal static float ClipValue(float value, ref bool clipped)
		{
			Utils.FloatBits floatBits = new Utils.FloatBits
			{
				Bits = 0U,
				Float = value
			};
			bool flag = (floatBits.Bits & 2147483647U) > 1065353215U;
			if (flag)
			{
				clipped = true;
				floatBits.Bits = (1065353215U | (floatBits.Bits & 2147483648U));
			}
			return floatBits.Float;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000055D8 File Offset: 0x000037D8
		internal static float ConvertFromVorbisFloat32(uint bits)
		{
			int num = (int)bits >> 31;
			double y = (double)(((bits & 2145386496U) >> 21) - 788U);
			return (float)(((ulong)(bits & 2097151U) ^ (ulong)((long)num)) + (ulong)((long)(num & 1))) * (float)Math.Pow(2.0, y);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005624 File Offset: 0x00003824
		internal static int Sum(Queue<int> queue)
		{
			int num = 0;
			for (int i = 0; i < queue.Count; i++)
			{
				int num2 = queue.Dequeue();
				num += num2;
				queue.Enqueue(num2);
			}
			return num;
		}

		// Token: 0x0200015C RID: 348
		[StructLayout(LayoutKind.Explicit)]
		private struct FloatBits
		{
			// Token: 0x0400062E RID: 1582
			[FieldOffset(0)]
			public float Float;

			// Token: 0x0400062F RID: 1583
			[FieldOffset(0)]
			public uint Bits;
		}
	}
}
