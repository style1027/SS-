using System;
using System.Diagnostics;
using Engine;

namespace Game
{
	// Token: 0x02000334 RID: 820
	public class Random
	{
		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x000FA92D File Offset: 0x000F8B2D
		// (set) Token: 0x06001B23 RID: 6947 RVA: 0x000FA941 File Offset: 0x000F8B41
		public ulong State
		{
			get
			{
				return (ulong)this.m_s0 + ((ulong)this.m_s1 << 32);
			}
			set
			{
				this.m_s0 = (uint)value;
				this.m_s1 = (uint)(value >> 32);
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x000FA956 File Offset: 0x000F8B56
		public Random()
		{
			this.Seed();
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x000FA964 File Offset: 0x000F8B64
		public Random(int seed)
		{
			this.Seed(seed);
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x000FA973 File Offset: 0x000F8B73
		public void Seed()
		{
			this.Seed(Game.Random.m_counter++);
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x000FA988 File Offset: 0x000F8B88
		public void Seed(int seed)
		{
			this.m_s0 = MathUtils.Hash((uint)seed);
			this.m_s1 = MathUtils.Hash((uint)(seed + 1));
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x000FA9A4 File Offset: 0x000F8BA4
		public int Sign()
		{
			return this.Int() % 2 * 2 - 1;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000FA9B2 File Offset: 0x000F8BB2
		public bool Bool()
		{
			return (this.Int() & 1) != 0;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000FA9BF File Offset: 0x000F8BBF
		public bool Bool(float probability)
		{
			return (float)this.Int() / 2.147484E+09f < probability;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000FA9D4 File Offset: 0x000F8BD4
		public uint UInt()
		{
			uint s = this.m_s0;
			uint s2 = this.m_s1;
			s2 ^= s;
			this.m_s0 = (Game.Random.RotateLeft(s, 26) ^ s2 ^ s2 << 9);
			this.m_s1 = Game.Random.RotateLeft(s2, 13);
			return Game.Random.RotateLeft(s * 2654435771U, 5) * 5U;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000FAA28 File Offset: 0x000F8C28
		public int Int()
		{
			uint num = this.UInt();
			return (int)(num & 2147483647U);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000FAA43 File Offset: 0x000F8C43
		public int Int(int bound)
		{
			return (int)((long)this.Int() * (long)bound / (long)((ulong)int.MinValue));
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000FAA57 File Offset: 0x000F8C57
		public int Int(int min, int max)
		{
			return (int)((long)min + (long)this.Int() * (long)(max - min + 1) / (long)((ulong)int.MinValue));
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000FAA72 File Offset: 0x000F8C72
		public float Float()
		{
			return (float)this.Int() / 2.147484E+09f;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000FAA81 File Offset: 0x000F8C81
		public float Float(float min, float max)
		{
			return min + this.Float() * (max - min);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000FAA90 File Offset: 0x000F8C90
		public float NormalFloat(float mean, float stddev)
		{
			float num = this.Float();
			if ((double)num < 0.5)
			{
				float num2 = MathUtils.Sqrt(-2f * MathUtils.Log(num));
				float num3 = 0.32223243f + num2 * (1f + num2 * (0.3422421f + num2 * (0.020423122f + num2 * 4.536422E-05f)));
				float num4 = 0.09934846f + num2 * (0.58858156f + num2 * (0.5311035f + num2 * (0.10353775f + num2 * 0.00385607f)));
				return mean + stddev * (num3 / num4 - num2);
			}
			float num5 = MathUtils.Sqrt(-2f * MathUtils.Log(1f - num));
			float num6 = 0.32223243f + num5 * (1f + num5 * (0.3422421f + num5 * (0.020423122f + num5 * 4.536422E-05f)));
			float num7 = 0.09934846f + num5 * (0.58858156f + num5 * (0.5311035f + num5 * (0.10353775f + num5 * 0.00385607f)));
			return mean - stddev * (num6 / num7 - num5);
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000FAB94 File Offset: 0x000F8D94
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

		// Token: 0x06001B33 RID: 6963 RVA: 0x000FABFE File Offset: 0x000F8DFE
		public Vector2 Vector2(float length)
		{
			return Engine.Vector2.Normalize(this.Vector2()) * length;
		}

		// Token: 0x06001B34 RID: 6964 RVA: 0x000FAC11 File Offset: 0x000F8E11
		public Vector2 Vector2(float minLength, float maxLength)
		{
			return Engine.Vector2.Normalize(this.Vector2()) * this.Float(minLength, maxLength);
		}

		// Token: 0x06001B35 RID: 6965 RVA: 0x000FAC2C File Offset: 0x000F8E2C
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

		// Token: 0x06001B36 RID: 6966 RVA: 0x000FACA0 File Offset: 0x000F8EA0
		public Vector3 Vector3(float length)
		{
			return Engine.Vector3.Normalize(this.Vector3()) * length;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000FACB3 File Offset: 0x000F8EB3
		public Vector3 Vector3(float minLength, float maxLength)
		{
			return Engine.Vector3.Normalize(this.Vector3()) * this.Float(minLength, maxLength);
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000FACCD File Offset: 0x000F8ECD
		public static uint RotateLeft(uint x, int k)
		{
			return x << k | x >> 32 - k;
		}

		// Token: 0x04001301 RID: 4865
		public static int m_counter = (int)(Stopwatch.GetTimestamp() + DateTime.Now.Ticks);

		// Token: 0x04001302 RID: 4866
		public uint m_s0;

		// Token: 0x04001303 RID: 4867
		public int m_Seed;

		// Token: 0x04001304 RID: 4868
		public uint m_s1;
	}
}
