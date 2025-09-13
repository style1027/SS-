using System;

namespace OpenTK
{
	// Token: 0x0200052E RID: 1326
	[Obsolete("Use OpenTK.MathHelper instead.")]
	public static class Functions
	{
		// Token: 0x06003FBB RID: 16315 RVA: 0x000A8FF0 File Offset: 0x000A71F0
		public static long NextPowerOfTwo(long n)
		{
			if (n < 0L)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (long)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x06003FBC RID: 16316 RVA: 0x000A902C File Offset: 0x000A722C
		public static int NextPowerOfTwo(int n)
		{
			if (n < 0)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (int)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x000A9068 File Offset: 0x000A7268
		public static float NextPowerOfTwo(float n)
		{
			if (n < 0f)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return (float)Math.Pow(2.0, Math.Ceiling(Math.Log((double)n, 2.0)));
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x000A90A8 File Offset: 0x000A72A8
		public static double NextPowerOfTwo(double n)
		{
			if (n < 0.0)
			{
				throw new ArgumentOutOfRangeException("n", "Must be positive.");
			}
			return Math.Pow(2.0, Math.Ceiling(Math.Log(n, 2.0)));
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x000A90F4 File Offset: 0x000A72F4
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

		// Token: 0x06003FC0 RID: 16320 RVA: 0x000A9118 File Offset: 0x000A7318
		public static long BinomialCoefficient(int n, int k)
		{
			return Functions.Factorial(n) / (Functions.Factorial(k) * Functions.Factorial(n - k));
		}

		// Token: 0x06003FC1 RID: 16321 RVA: 0x000A9130 File Offset: 0x000A7330
		public unsafe static float InverseSqrtFast(float x)
		{
			float num = 0.5f * x;
			int num2 = *(int*)(&x);
			num2 = 1597463174 - (num2 >> 1);
			x = *(float*)(&num2);
			x *= 1.5f - num * x * x;
			return x;
		}

		// Token: 0x06003FC2 RID: 16322 RVA: 0x000A916C File Offset: 0x000A736C
		public static double InverseSqrtFast(double x)
		{
			return (double)Functions.InverseSqrtFast((float)x);
		}

		// Token: 0x06003FC3 RID: 16323 RVA: 0x000A9178 File Offset: 0x000A7378
		public static float DegreesToRadians(float degrees)
		{
			return degrees * 0.017453292f;
		}

		// Token: 0x06003FC4 RID: 16324 RVA: 0x000A9184 File Offset: 0x000A7384
		public static float RadiansToDegrees(float radians)
		{
			return radians * 57.295776f;
		}

		// Token: 0x06003FC5 RID: 16325 RVA: 0x000A9190 File Offset: 0x000A7390
		public static void Swap(ref double a, ref double b)
		{
			double num = a;
			a = b;
			b = num;
		}

		// Token: 0x06003FC6 RID: 16326 RVA: 0x000A91A8 File Offset: 0x000A73A8
		public static void Swap(ref float a, ref float b)
		{
			float num = a;
			a = b;
			b = num;
		}

		// Token: 0x04004E05 RID: 19973
		public static readonly float PIF = 3.1415927f;

		// Token: 0x04004E06 RID: 19974
		public static readonly float RTODF = 180f / Functions.PIF;

		// Token: 0x04004E07 RID: 19975
		public static readonly float DTORF = Functions.PIF / 180f;

		// Token: 0x04004E08 RID: 19976
		public static readonly double PI = 3.141592653589793;

		// Token: 0x04004E09 RID: 19977
		public static readonly double RTOD = 180.0 / (double)Functions.PIF;

		// Token: 0x04004E0A RID: 19978
		public static readonly double DTOR = (double)Functions.PIF / 180.0;
	}
}
