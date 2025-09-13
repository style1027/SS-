using System;
using System.Diagnostics;

namespace Engine
{
	// Token: 0x02000098 RID: 152
	public class Random
	{
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00024E34 File Offset: 0x00023034
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x00024E4C File Offset: 0x0002304C
		public ulong State
		{
			get
			{
				return this.m_seed;
			}
			set
			{
				this.m_seed = value;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00024E56 File Offset: 0x00023056
		public Random() : this(997 * Random.m_counter++)
		{
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00024E73 File Offset: 0x00023073
		public Random(int seed)
		{
			this.Reset(seed);
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00024E85 File Offset: 0x00023085
		public void Reset(int seed)
		{
			this.m_seed = (ulong)((long)seed ^ 25214903917L);
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00024E9C File Offset: 0x0002309C
		public int Sign()
		{
			return this.Int() % 2 * 2 - 1;
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00024EBC File Offset: 0x000230BC
		public bool Bool()
		{
			return this.Int() % 2 == 0;
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00024EDC File Offset: 0x000230DC
		public bool Bool(float probability)
		{
			return (float)this.Int() / 2.147484E+09f < probability;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00024F00 File Offset: 0x00023100
		public int Int()
		{
			this.m_seed = (this.m_seed * 25214903917UL + 11UL & 281474976710655UL);
			return (int)(this.m_seed >> 17);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00024F40 File Offset: 0x00023140
		public int Int(int bound)
		{
			return (int)((long)this.Int() * (long)bound / (long)((ulong)int.MinValue));
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00024F64 File Offset: 0x00023164
		public int Int(int min, int max)
		{
			return (int)((long)min + (long)this.Int() * (long)(max - min + 1) / (long)((ulong)int.MinValue));
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00024F90 File Offset: 0x00023190
		public float Float()
		{
			return (float)this.Int() / 2.147484E+09f;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00024FB0 File Offset: 0x000231B0
		public float Float(float min, float max)
		{
			return min + this.Float() * (max - min);
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00024FD0 File Offset: 0x000231D0
		public float NormalFloat(float mean, float stddev)
		{
			float num = this.Float();
			bool flag = (double)num < 0.5;
			float result;
			if (flag)
			{
				float num2 = MathUtils.Sqrt(-2f * MathUtils.Log(num));
				float num3 = 0.32223243f + num2 * (1f + num2 * (0.3422421f + num2 * (0.020423122f + num2 * 4.536422E-05f)));
				float num4 = 0.09934846f + num2 * (0.58858156f + num2 * (0.5311035f + num2 * (0.10353775f + num2 * 0.00385607f)));
				result = mean + stddev * (num3 / num4 - num2);
			}
			else
			{
				float num5 = MathUtils.Sqrt(-2f * MathUtils.Log(1f - num));
				float num6 = 0.32223243f + num5 * (1f + num5 * (0.3422421f + num5 * (0.020423122f + num5 * 4.536422E-05f)));
				float num7 = 0.09934846f + num5 * (0.58858156f + num5 * (0.5311035f + num5 * (0.10353775f + num5 * 0.00385607f)));
				result = mean - stddev * (num6 / num7 - num5);
			}
			return result;
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000250E8 File Offset: 0x000232E8
		public Vector2 Vector2()
		{
			float num;
			float num2;
			float num3;
			float num4;
			float num5;
			do
			{
				num = 2f * this.Float() - 1f;
				num2 = 2f * this.Float() - 1f;
				num3 = num * num;
				num4 = num2 * num2;
				num5 = num3 + num4;
			}
			while (num5 >= 1f);
			float num6 = 1f / num5;
			return new Vector2((num3 - num4) * num6, 2f * num * num2 * num6);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00025164 File Offset: 0x00023364
		public Vector2 Vector2(float length)
		{
			return Engine.Vector2.Normalize(this.Vector2()) * length;
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00025188 File Offset: 0x00023388
		public Vector2 Vector2(float minLength, float maxLength)
		{
			return Engine.Vector2.Normalize(this.Vector2()) * this.Float(minLength, maxLength);
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x000251B4 File Offset: 0x000233B4
		public Vector3 Vector3()
		{
			float num;
			float num2;
			float num3;
			do
			{
				num = 2f * this.Float() - 1f;
				num2 = 2f * this.Float() - 1f;
				num3 = num * num + num2 * num2;
			}
			while (num3 >= 1f);
			float num4 = MathUtils.Sqrt(1f - num3);
			return new Vector3(2f * num * num4, 2f * num2 * num4, 1f - 2f * num3);
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x0002523C File Offset: 0x0002343C
		public Vector3 Vector3(float length)
		{
			return Engine.Vector3.Normalize(this.Vector3()) * length;
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00025260 File Offset: 0x00023460
		public Vector3 Vector3(float minLength, float maxLength)
		{
			return Engine.Vector3.Normalize(this.Vector3()) * this.Float(minLength, maxLength);
		}

		// Token: 0x04000369 RID: 873
		private static int m_counter = (int)(Stopwatch.GetTimestamp() + DateTime.Now.Ticks);

		// Token: 0x0400036A RID: 874
		private ulong m_seed;

		// Token: 0x0400036B RID: 875
		private const ulong m_multiplier = 25214903917UL;

		// Token: 0x0400036C RID: 876
		private const ulong m_addend = 11UL;

		// Token: 0x0400036D RID: 877
		private const ulong m_mask = 281474976710655UL;
	}
}
