using System;

namespace OpenTK
{
	// Token: 0x02000539 RID: 1337
	public static class MathHelper
	{
		// Token: 0x0600429E RID: 17054 RVA: 0x000B3FAC File Offset: 0x000B21AC
		public static long NextPowerOfTwo(long n)
		{
			if (n < 0L)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (long)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x000B3FE8 File Offset: 0x000B21E8
		public static int NextPowerOfTwo(int n)
		{
			if (n < 0)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (int)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x000B4024 File Offset: 0x000B2224
		public static float NextPowerOfTwo(float n)
		{
			if (n < 0f)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (float)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x000B4064 File Offset: 0x000B2264
		public static double NextPowerOfTwo(double n)
		{
			if (n < 0.0)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x000B40B0 File Offset: 0x000B22B0
		public static long Factorial(int n)
		{
			long num = 1L;
			while (n > 1)
			{
				num *= (long)n;
				n--;
			}
			return num;
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x000B40D4 File Offset: 0x000B22D4
		public static long BinomialCoefficient(int n, int k)
		{
			return MathHelper.Factorial(n) / (MathHelper.Factorial(k) * MathHelper.Factorial(n - k));
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x000B40EC File Offset: 0x000B22EC
		public unsafe static float InverseSqrtFast(float x)
		{
			float num = 0.5f * x;
			int num2 = *(int*)(&x);
			num2 = 1597463174 - (num2 >> 1);
			x = *(float*)(&num2);
			x *= 1.5f - num * x * x;
			return x;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x000B4128 File Offset: 0x000B2328
		public static double InverseSqrtFast(double x)
		{
			return (double)MathHelper.InverseSqrtFast((float)x);
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x000B4134 File Offset: 0x000B2334
		public static float DegreesToRadians(float degrees)
		{
			return degrees * 0.017453292f;
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x000B4140 File Offset: 0x000B2340
		public static float RadiansToDegrees(float radians)
		{
			return radians * 57.295776f;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x000B414C File Offset: 0x000B234C
		public static double DegreesToRadians(double degrees)
		{
			return degrees * 0.017453292519943295;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x000B415C File Offset: 0x000B235C
		public static double RadiansToDegrees(double radians)
		{
			return radians * 57.29577951308232;
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x000B416C File Offset: 0x000B236C
		public static void Swap(ref double a, ref double b)
		{
			double num = a;
			a = b;
			b = num;
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x000B4184 File Offset: 0x000B2384
		public static void Swap(ref float a, ref float b)
		{
			float num = a;
			a = b;
			b = num;
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x000B419C File Offset: 0x000B239C
		public static int Clamp(int n, int min, int max)
		{
			return Math.Max(Math.Min(n, max), min);
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x000B41AC File Offset: 0x000B23AC
		public static float Clamp(float n, float min, float max)
		{
			return Math.Max(Math.Min(n, max), min);
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x000B41BC File Offset: 0x000B23BC
		public static double Clamp(double n, double min, double max)
		{
			return Math.Max(Math.Min(n, max), min);
		}

		// Token: 0x04004E4A RID: 20042
		public const float Pi = 3.1415927f;

		// Token: 0x04004E4B RID: 20043
		public const float PiOver2 = 1.5707964f;

		// Token: 0x04004E4C RID: 20044
		public const float PiOver3 = 1.0471976f;

		// Token: 0x04004E4D RID: 20045
		public const float PiOver4 = 0.7853982f;

		// Token: 0x04004E4E RID: 20046
		public const float PiOver6 = 0.5235988f;

		// Token: 0x04004E4F RID: 20047
		public const float TwoPi = 6.2831855f;

		// Token: 0x04004E50 RID: 20048
		public const float ThreePiOver2 = 4.712389f;

		// Token: 0x04004E51 RID: 20049
		public const float E = 2.7182817f;

		// Token: 0x04004E52 RID: 20050
		public const float Log10E = 0.4342945f;

		// Token: 0x04004E53 RID: 20051
		public const float Log2E = 1.442695f;
	}
}
