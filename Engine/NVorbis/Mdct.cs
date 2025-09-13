using System;
using System.Collections.Generic;

namespace NVorbis
{
	// Token: 0x02000009 RID: 9
	internal class Mdct
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00002D6F File Offset: 0x00000F6F
		public static void Reverse(float[] samples, int sampleCount)
		{
			Mdct.GetSetup(sampleCount).CalcReverse(samples);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002D80 File Offset: 0x00000F80
		private static Mdct GetSetup(int n)
		{
			Dictionary<int, Mdct> setupCache = Mdct._setupCache;
			Mdct result;
			lock (setupCache)
			{
				bool flag2 = !Mdct._setupCache.ContainsKey(n);
				if (flag2)
				{
					Mdct._setupCache[n] = new Mdct(n);
				}
				result = Mdct._setupCache[n];
			}
			return result;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002DF0 File Offset: 0x00000FF0
		private Mdct(int n)
		{
			this._n = n;
			this._n2 = n >> 1;
			this._n4 = this._n2 >> 1;
			this._n8 = this._n4 >> 1;
			this._ld = Utils.ilog(n) - 1;
			this._A = new float[this._n2];
			this._B = new float[this._n2];
			this._C = new float[this._n4];
			int num2;
			int num = num2 = 0;
			while (num2 < this._n4)
			{
				this._A[num] = (float)Math.Cos((double)((float)(4 * num2) * 3.1415927f / (float)n));
				this._A[num + 1] = (float)(0.0 - Math.Sin((double)((float)(4 * num2) * 3.1415927f / (float)n)));
				this._B[num] = (float)Math.Cos((double)((float)(num + 1) * 3.1415927f / (float)n / 2f)) * 0.5f;
				this._B[num + 1] = (float)Math.Sin((double)((float)(num + 1) * 3.1415927f / (float)n / 2f)) * 0.5f;
				num2++;
				num += 2;
			}
			num = (num2 = 0);
			while (num2 < this._n8)
			{
				this._C[num] = (float)Math.Cos((double)((float)(2 * (num + 1)) * 3.1415927f / (float)n));
				this._C[num + 1] = (float)(0.0 - Math.Sin((double)((float)(2 * (num + 1)) * 3.1415927f / (float)n)));
				num2++;
				num += 2;
			}
			this._bitrev = new ushort[this._n8];
			for (int i = 0; i < this._n8; i++)
			{
				this._bitrev[i] = (ushort)(Utils.BitReverse((uint)i, this._ld - 3) << 2);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002FE8 File Offset: 0x000011E8
		private float[] GetBuffer()
		{
			Dictionary<int, float[]> threadLocalBuffers = this._threadLocalBuffers;
			float[] result;
			lock (threadLocalBuffers)
			{
				float[] value;
				bool flag2 = !this._threadLocalBuffers.TryGetValue(Environment.CurrentManagedThreadId, out value);
				if (flag2)
				{
					value = (this._threadLocalBuffers[Environment.CurrentManagedThreadId] = new float[this._n2]);
				}
				result = value;
			}
			return result;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003068 File Offset: 0x00001268
		private void CalcReverse(float[] buffer)
		{
			float[] buffer2 = this.GetBuffer();
			int num = this._n2 - 2;
			int num2 = 0;
			int i = 0;
			int j = this._n2;
			while (i != j)
			{
				buffer2[num + 1] = buffer[i] * this._A[num2] - buffer[i + 2] * this._A[num2 + 1];
				buffer2[num] = buffer[i] * this._A[num2 + 1] + buffer[i + 2] * this._A[num2];
				num -= 2;
				num2 += 2;
				i += 4;
			}
			i = this._n2 - 3;
			while (num >= 0)
			{
				buffer2[num + 1] = (0f - buffer[i + 2]) * this._A[num2] - (0f - buffer[i]) * this._A[num2 + 1];
				buffer2[num] = (0f - buffer[i + 2]) * this._A[num2 + 1] + (0f - buffer[i]) * this._A[num2];
				num -= 2;
				num2 += 2;
				i -= 4;
			}
			float[] array = buffer2;
			int num3 = this._n2 - 8;
			int num4 = this._n4;
			int num5 = 0;
			int num6 = this._n4;
			int num7 = 0;
			while (num3 >= 0)
			{
				float num8 = array[num4 + 1] - array[num5 + 1];
				float num9 = array[num4] - array[num5];
				buffer[num6 + 1] = array[num4 + 1] + array[num5 + 1];
				buffer[num6] = array[num4] + array[num5];
				buffer[num7 + 1] = num8 * this._A[num3 + 4] - num9 * this._A[num3 + 5];
				buffer[num7] = num9 * this._A[num3 + 4] + num8 * this._A[num3 + 5];
				num8 = array[num4 + 3] - array[num5 + 3];
				num9 = array[num4 + 2] - array[num5 + 2];
				buffer[num6 + 3] = array[num4 + 3] + array[num5 + 3];
				buffer[num6 + 2] = array[num4 + 2] + array[num5 + 2];
				buffer[num7 + 3] = num8 * this._A[num3] - num9 * this._A[num3 + 1];
				buffer[num7 + 2] = num9 * this._A[num3] + num8 * this._A[num3 + 1];
				num3 -= 8;
				num6 += 4;
				num7 += 4;
				num4 += 4;
				num5 += 4;
			}
			int n2 = this._n >> 4;
			int num10 = this._n2 - 1;
			int n4 = this._n4;
			this.step3_iter0_loop(n2, buffer, num10, -this._n8);
			this.step3_iter0_loop(this._n >> 4, buffer, this._n2 - 1 - this._n4, -this._n8);
			int lim = this._n >> 5;
			int num11 = this._n2 - 1;
			int n5 = this._n8;
			this.step3_inner_r_loop(lim, buffer, num11, -(this._n >> 4), 16);
			this.step3_inner_r_loop(this._n >> 5, buffer, this._n2 - 1 - this._n8, -(this._n >> 4), 16);
			this.step3_inner_r_loop(this._n >> 5, buffer, this._n2 - 1 - this._n8 * 2, -(this._n >> 4), 16);
			this.step3_inner_r_loop(this._n >> 5, buffer, this._n2 - 1 - this._n8 * 3, -(this._n >> 4), 16);
			int k;
			for (k = 2; k < this._ld - 3 >> 1; k++)
			{
				int num12 = this._n >> k + 2;
				int num13 = num12 >> 1;
				int num14 = 1 << k + 1;
				for (int l = 0; l < num14; l++)
				{
					this.step3_inner_r_loop(this._n >> k + 4, buffer, this._n2 - 1 - num12 * l, -num13, 1 << k + 3);
				}
			}
			while (k < this._ld - 6)
			{
				int num15 = this._n >> k + 2;
				int num16 = 1 << k + 3;
				int num17 = num15 >> 1;
				int num18 = this._n >> k + 6;
				int n3 = 1 << k + 1;
				int num19 = this._n2 - 1;
				int num20 = 0;
				for (int num21 = num18; num21 > 0; num21--)
				{
					this.step3_inner_s_loop(n3, buffer, num19, -num17, num20, num16, num15);
					num20 += num16 * 4;
					num19 -= 8;
				}
				k++;
			}
			this.step3_inner_s_loop_ld654(this._n >> 5, buffer, this._n2 - 1, this._n);
			int num22 = 0;
			int num23 = this._n4 - 4;
			int num24 = this._n2 - 4;
			while (num23 >= 0)
			{
				int num25 = (int)this._bitrev[num22];
				array[num24 + 3] = buffer[num25];
				array[num24 + 2] = buffer[num25 + 1];
				array[num23 + 3] = buffer[num25 + 2];
				array[num23 + 2] = buffer[num25 + 3];
				num25 = (int)this._bitrev[num22 + 1];
				array[num24 + 1] = buffer[num25];
				array[num24] = buffer[num25 + 1];
				array[num23 + 1] = buffer[num25 + 2];
				array[num23] = buffer[num25 + 3];
				num23 -= 4;
				num24 -= 4;
				num22 += 2;
			}
			int num26 = 0;
			int num27 = 0;
			int num28 = this._n2 - 4;
			while (num27 < num28)
			{
				float num29 = array[num27] - array[num28 + 2];
				float num30 = array[num27 + 1] + array[num28 + 3];
				float num31 = this._C[num26 + 1] * num29 + this._C[num26] * num30;
				float num32 = this._C[num26 + 1] * num30 - this._C[num26] * num29;
				float num33 = array[num27] + array[num28 + 2];
				float num34 = array[num27 + 1] - array[num28 + 3];
				array[num27] = num33 + num31;
				array[num27 + 1] = num34 + num32;
				array[num28 + 2] = num33 - num31;
				array[num28 + 3] = num32 - num34;
				num29 = array[num27 + 2] - array[num28];
				num30 = array[num27 + 3] + array[num28 + 1];
				num31 = this._C[num26 + 3] * num29 + this._C[num26 + 2] * num30;
				num32 = this._C[num26 + 3] * num30 - this._C[num26 + 2] * num29;
				num33 = array[num27 + 2] + array[num28];
				num34 = array[num27 + 3] - array[num28 + 1];
				array[num27 + 2] = num33 + num31;
				array[num27 + 3] = num34 + num32;
				array[num28] = num33 - num31;
				array[num28 + 1] = num32 - num34;
				num26 += 4;
				num27 += 4;
				num28 -= 4;
			}
			int num35 = this._n2 - 8;
			int num36 = this._n2 - 8;
			int num37 = 0;
			int num38 = this._n2 - 4;
			int num39 = this._n2;
			int num40 = this._n - 4;
			while (num36 >= 0)
			{
				float num41 = buffer2[num36 + 6] * this._B[num35 + 7] - buffer2[num36 + 7] * this._B[num35 + 6];
				float num42 = (0f - buffer2[num36 + 6]) * this._B[num35 + 6] - buffer2[num36 + 7] * this._B[num35 + 7];
				buffer[num37] = num41;
				buffer[num38 + 3] = 0f - num41;
				buffer[num39] = num42;
				buffer[num40 + 3] = num42;
				float num43 = buffer2[num36 + 4] * this._B[num35 + 5] - buffer2[num36 + 5] * this._B[num35 + 4];
				float num44 = (0f - buffer2[num36 + 4]) * this._B[num35 + 4] - buffer2[num36 + 5] * this._B[num35 + 5];
				buffer[num37 + 1] = num43;
				buffer[num38 + 2] = 0f - num43;
				buffer[num39 + 1] = num44;
				buffer[num40 + 2] = num44;
				num41 = buffer2[num36 + 2] * this._B[num35 + 3] - buffer2[num36 + 3] * this._B[num35 + 2];
				num42 = (0f - buffer2[num36 + 2]) * this._B[num35 + 2] - buffer2[num36 + 3] * this._B[num35 + 3];
				buffer[num37 + 2] = num41;
				buffer[num38 + 1] = 0f - num41;
				buffer[num39 + 2] = num42;
				buffer[num40 + 1] = num42;
				num43 = buffer2[num36] * this._B[num35 + 1] - buffer2[num36 + 1] * this._B[num35];
				num44 = (0f - buffer2[num36]) * this._B[num35] - buffer2[num36 + 1] * this._B[num35 + 1];
				buffer[num37 + 3] = num43;
				buffer[num38] = 0f - num43;
				buffer[num39 + 3] = num44;
				buffer[num40] = num44;
				num35 -= 8;
				num36 -= 8;
				num37 += 4;
				num39 += 4;
				num38 -= 4;
				num40 -= 4;
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000039C8 File Offset: 0x00001BC8
		private void step3_iter0_loop(int n, float[] e, int i_off, int k_off)
		{
			int num = i_off;
			int num2 = num + k_off;
			int num3 = 0;
			for (int num4 = n >> 2; num4 > 0; num4--)
			{
				float num5 = e[num] - e[num2];
				float num6 = e[num - 1] - e[num2 - 1];
				e[num] += e[num2];
				e[num - 1] += e[num2 - 1];
				e[num2] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 1] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += 8;
				num5 = e[num - 2] - e[num2 - 2];
				num6 = e[num - 3] - e[num2 - 3];
				e[num - 2] += e[num2 - 2];
				e[num - 3] += e[num2 - 3];
				e[num2 - 2] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 3] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += 8;
				num5 = e[num - 4] - e[num2 - 4];
				num6 = e[num - 5] - e[num2 - 5];
				e[num - 4] += e[num2 - 4];
				e[num - 5] += e[num2 - 5];
				e[num2 - 4] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 5] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += 8;
				num5 = e[num - 6] - e[num2 - 6];
				num6 = e[num - 7] - e[num2 - 7];
				e[num - 6] += e[num2 - 6];
				e[num - 7] += e[num2 - 7];
				e[num2 - 6] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 7] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += 8;
				num -= 8;
				num2 -= 8;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003BF4 File Offset: 0x00001DF4
		private void step3_inner_r_loop(int lim, float[] e, int d0, int k_off, int k1)
		{
			int num = d0;
			int num2 = num + k_off;
			int num3 = 0;
			for (int num4 = lim >> 2; num4 > 0; num4--)
			{
				float num5 = e[num] - e[num2];
				float num6 = e[num - 1] - e[num2 - 1];
				e[num] += e[num2];
				e[num - 1] += e[num2 - 1];
				e[num2] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 1] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += k1;
				num5 = e[num - 2] - e[num2 - 2];
				num6 = e[num - 3] - e[num2 - 3];
				e[num - 2] += e[num2 - 2];
				e[num - 3] += e[num2 - 3];
				e[num2 - 2] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 3] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += k1;
				num5 = e[num - 4] - e[num2 - 4];
				num6 = e[num - 5] - e[num2 - 5];
				e[num - 4] += e[num2 - 4];
				e[num - 5] += e[num2 - 5];
				e[num2 - 4] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 5] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += k1;
				num5 = e[num - 6] - e[num2 - 6];
				num6 = e[num - 7] - e[num2 - 7];
				e[num - 6] += e[num2 - 6];
				e[num - 7] += e[num2 - 7];
				e[num2 - 6] = num5 * this._A[num3] - num6 * this._A[num3 + 1];
				e[num2 - 7] = num6 * this._A[num3] + num5 * this._A[num3 + 1];
				num3 += k1;
				num -= 8;
				num2 -= 8;
			}
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003E24 File Offset: 0x00002024
		private void step3_inner_s_loop(int n, float[] e, int i_off, int k_off, int a, int a_off, int k0)
		{
			float num = this._A[a];
			float num2 = this._A[a + 1];
			float num3 = this._A[a + a_off];
			float num4 = this._A[a + a_off + 1];
			float num5 = this._A[a + a_off * 2];
			float num6 = this._A[a + a_off * 2 + 1];
			float num7 = this._A[a + a_off * 3];
			float num8 = this._A[a + a_off * 3 + 1];
			int num9 = i_off;
			int num10 = num9 + k_off;
			for (int num11 = n; num11 > 0; num11--)
			{
				float num12 = e[num9] - e[num10];
				float num13 = e[num9 - 1] - e[num10 - 1];
				e[num9] += e[num10];
				e[num9 - 1] += e[num10 - 1];
				e[num10] = num12 * num - num13 * num2;
				e[num10 - 1] = num13 * num + num12 * num2;
				num12 = e[num9 - 2] - e[num10 - 2];
				num13 = e[num9 - 3] - e[num10 - 3];
				e[num9 - 2] += e[num10 - 2];
				e[num9 - 3] += e[num10 - 3];
				e[num10 - 2] = num12 * num3 - num13 * num4;
				e[num10 - 3] = num13 * num3 + num12 * num4;
				num12 = e[num9 - 4] - e[num10 - 4];
				num13 = e[num9 - 5] - e[num10 - 5];
				e[num9 - 4] += e[num10 - 4];
				e[num9 - 5] += e[num10 - 5];
				e[num10 - 4] = num12 * num5 - num13 * num6;
				e[num10 - 5] = num13 * num5 + num12 * num6;
				num12 = e[num9 - 6] - e[num10 - 6];
				num13 = e[num9 - 7] - e[num10 - 7];
				e[num9 - 6] += e[num10 - 6];
				e[num9 - 7] += e[num10 - 7];
				e[num10 - 6] = num12 * num7 - num13 * num8;
				e[num10 - 7] = num13 * num7 + num12 * num8;
				num9 -= k0;
				num10 -= k0;
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x0000406C File Offset: 0x0000226C
		private void step3_inner_s_loop_ld654(int n, float[] e, int i_off, int base_n)
		{
			int num = base_n >> 3;
			float num2 = this._A[num];
			int num3 = i_off;
			int num4 = num3 - 16 * n;
			while (num3 > num4)
			{
				float num5 = e[num3] - e[num3 - 8];
				float num6 = e[num3 - 1] - e[num3 - 9];
				e[num3] += e[num3 - 8];
				e[num3 - 1] += e[num3 - 9];
				e[num3 - 8] = num5;
				e[num3 - 9] = num6;
				num5 = e[num3 - 2] - e[num3 - 10];
				num6 = e[num3 - 3] - e[num3 - 11];
				e[num3 - 2] += e[num3 - 10];
				e[num3 - 3] += e[num3 - 11];
				e[num3 - 10] = (num5 + num6) * num2;
				e[num3 - 11] = (num6 - num5) * num2;
				num5 = e[num3 - 12] - e[num3 - 4];
				num6 = e[num3 - 5] - e[num3 - 13];
				e[num3 - 4] += e[num3 - 12];
				e[num3 - 5] += e[num3 - 13];
				e[num3 - 12] = num6;
				e[num3 - 13] = num5;
				num5 = e[num3 - 14] - e[num3 - 6];
				num6 = e[num3 - 7] - e[num3 - 15];
				e[num3 - 6] += e[num3 - 14];
				e[num3 - 7] += e[num3 - 15];
				e[num3 - 14] = (num5 + num6) * num2;
				e[num3 - 15] = (num5 - num6) * num2;
				Mdct.iter_54(e, num3);
				Mdct.iter_54(e, num3 - 8);
				num3 -= 16;
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004214 File Offset: 0x00002414
		private static void iter_54(float[] e, int z)
		{
			float num = e[z] - e[z - 4];
			float num2 = e[z] + e[z - 4];
			float num3 = e[z - 2] + e[z - 6];
			float num4 = e[z - 2] - e[z - 6];
			e[z] = num2 + num3;
			e[z - 2] = num2 - num3;
			float num5 = e[z - 3] - e[z - 7];
			e[z - 4] = num + num5;
			e[z - 6] = num - num5;
			float num6 = e[z - 1] - e[z - 5];
			float num7 = e[z - 1] + e[z - 5];
			float num8 = e[z - 3] + e[z - 7];
			e[z - 1] = num7 + num8;
			e[z - 3] = num7 - num8;
			e[z - 5] = num6 - num4;
			e[z - 7] = num6 + num4;
		}

		// Token: 0x0400001A RID: 26
		private const float M_PI = 3.1415927f;

		// Token: 0x0400001B RID: 27
		private static Dictionary<int, Mdct> _setupCache = new Dictionary<int, Mdct>(2);

		// Token: 0x0400001C RID: 28
		private int _n;

		// Token: 0x0400001D RID: 29
		private int _n2;

		// Token: 0x0400001E RID: 30
		private int _n4;

		// Token: 0x0400001F RID: 31
		private int _n8;

		// Token: 0x04000020 RID: 32
		private int _ld;

		// Token: 0x04000021 RID: 33
		private float[] _A;

		// Token: 0x04000022 RID: 34
		private float[] _B;

		// Token: 0x04000023 RID: 35
		private float[] _C;

		// Token: 0x04000024 RID: 36
		private ushort[] _bitrev;

		// Token: 0x04000025 RID: 37
		private Dictionary<int, float[]> _threadLocalBuffers = new Dictionary<int, float[]>(1);
	}
}
