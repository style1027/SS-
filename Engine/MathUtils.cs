using System;

namespace Engine
{
	// Token: 0x02000091 RID: 145
	public static class MathUtils
	{
		// Token: 0x060005A5 RID: 1445 RVA: 0x0001FD14 File Offset: 0x0001DF14
		public static int Min(int x1, int x2)
		{
			bool flag = x1 >= x2;
			int result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001FD38 File Offset: 0x0001DF38
		public static int Min(int x1, int x2, int x3)
		{
			return MathUtils.Min(MathUtils.Min(x1, x2), x3);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001FD58 File Offset: 0x0001DF58
		public static int Min(int x1, int x2, int x3, int x4)
		{
			return MathUtils.Min(MathUtils.Min(MathUtils.Min(x1, x2), x3), x4);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001FD80 File Offset: 0x0001DF80
		public static int Max(int x1, int x2)
		{
			bool flag = x1 <= x2;
			int result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001FDA4 File Offset: 0x0001DFA4
		public static int Max(int x1, int x2, int x3)
		{
			return MathUtils.Max(MathUtils.Max(x1, x2), x3);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001FDC4 File Offset: 0x0001DFC4
		public static int Max(int x1, int x2, int x3, int x4)
		{
			return MathUtils.Max(MathUtils.Max(MathUtils.Max(x1, x2), x3), x4);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001FDEC File Offset: 0x0001DFEC
		public static int Clamp(int x, int min, int max)
		{
			bool flag = x >= min;
			int result;
			if (flag)
			{
				bool flag2 = x <= max;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = max;
				}
			}
			else
			{
				result = min;
			}
			return result;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001FE20 File Offset: 0x0001E020
		public static int Sign(int x)
		{
			return Math.Sign(x);
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001FE38 File Offset: 0x0001E038
		public static int Abs(int x)
		{
			return Math.Abs(x);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001FE50 File Offset: 0x0001E050
		public static int Sqr(int x)
		{
			return x * x;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001FE68 File Offset: 0x0001E068
		public static bool IsPowerOf2(uint x)
		{
			bool flag = x > 0U;
			return flag && (x & x - 1U) == 0U;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001FE90 File Offset: 0x0001E090
		public static uint NextPowerOf2(uint x)
		{
			x -= 1U;
			x |= x >> 1;
			x |= x >> 2;
			x |= x >> 4;
			x |= x >> 8;
			x |= x >> 16;
			x += 1U;
			return x;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001FED4 File Offset: 0x0001E0D4
		public static int Hash(int key)
		{
			return (int)MathUtils.Hash((uint)key);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001FEEC File Offset: 0x0001E0EC
		public static uint Hash(uint key)
		{
			key ^= key >> 16;
			key *= 2146121005U;
			key ^= key >> 15;
			key *= 2221713035U;
			key ^= key >> 16;
			return key;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001FF2C File Offset: 0x0001E12C
		public static long Min(long x1, long x2)
		{
			bool flag = x1 >= x2;
			long result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001FF50 File Offset: 0x0001E150
		public static long Min(long x1, long x2, long x3)
		{
			return MathUtils.Min(MathUtils.Min(x1, x2), x3);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001FF70 File Offset: 0x0001E170
		public static long Min(long x1, long x2, long x3, long x4)
		{
			return MathUtils.Min(MathUtils.Min(MathUtils.Min(x1, x2), x3), x4);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001FF98 File Offset: 0x0001E198
		public static long Max(long x1, long x2)
		{
			bool flag = x1 <= x2;
			long result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		public static long Max(long x1, long x2, long x3)
		{
			return MathUtils.Max(MathUtils.Max(x1, x2), x3);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		public static long Max(long x1, long x2, long x3, long x4)
		{
			return MathUtils.Max(MathUtils.Max(MathUtils.Max(x1, x2), x3), x4);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00020004 File Offset: 0x0001E204
		public static long Clamp(long x, long min, long max)
		{
			bool flag = x >= min;
			long result;
			if (flag)
			{
				bool flag2 = x <= max;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = max;
				}
			}
			else
			{
				result = min;
			}
			return result;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00020038 File Offset: 0x0001E238
		public static long Sign(long x)
		{
			return (long)Math.Sign(x);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00020054 File Offset: 0x0001E254
		public static long Abs(long x)
		{
			return Math.Abs(x);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0002006C File Offset: 0x0001E26C
		public static long Sqr(long x)
		{
			return x * x;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00020084 File Offset: 0x0001E284
		public static bool IsPowerOf2(long x)
		{
			bool flag = x > 0L;
			return flag && (x & x - 1L) == 0L;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000200B0 File Offset: 0x0001E2B0
		public static ulong NextPowerOf2(ulong x)
		{
			x -= 1UL;
			x |= x >> 1;
			x |= x >> 2;
			x |= x >> 4;
			x |= x >> 8;
			x |= x >> 16;
			x |= x >> 32;
			x += 1UL;
			return x;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000200FC File Offset: 0x0001E2FC
		public static float Min(float x1, float x2)
		{
			bool flag = x1 >= x2;
			float result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00020120 File Offset: 0x0001E320
		public static float Min(float x1, float x2, float x3)
		{
			return MathUtils.Min(MathUtils.Min(x1, x2), x3);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00020140 File Offset: 0x0001E340
		public static float Min(float x1, float x2, float x3, float x4)
		{
			return MathUtils.Min(MathUtils.Min(MathUtils.Min(x1, x2), x3), x4);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00020168 File Offset: 0x0001E368
		public static float Max(float x1, float x2)
		{
			bool flag = x1 <= x2;
			float result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0002018C File Offset: 0x0001E38C
		public static float Max(float x1, float x2, float x3)
		{
			return MathUtils.Max(MathUtils.Max(x1, x2), x3);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000201AC File Offset: 0x0001E3AC
		public static float Max(float x1, float x2, float x3, float x4)
		{
			return MathUtils.Max(MathUtils.Max(MathUtils.Max(x1, x2), x3), x4);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000201D4 File Offset: 0x0001E3D4
		public static float Clamp(float x, float min, float max)
		{
			bool flag = x >= min;
			float result;
			if (flag)
			{
				bool flag2 = x <= max;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = max;
				}
			}
			else
			{
				result = min;
			}
			return result;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00020208 File Offset: 0x0001E408
		public static float Saturate(float x)
		{
			bool flag = x >= 0f;
			float result;
			if (flag)
			{
				bool flag2 = x <= 1f;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = 1f;
				}
			}
			else
			{
				result = 0f;
			}
			return result;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002024C File Offset: 0x0001E44C
		public static float Sign(float x)
		{
			return (float)Math.Sign(x);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00020268 File Offset: 0x0001E468
		public static float Abs(float x)
		{
			return Math.Abs(x);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00020280 File Offset: 0x0001E480
		public static float Floor(float x)
		{
			return (float)Math.Floor((double)x);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0002029C File Offset: 0x0001E49C
		public static float Ceiling(float x)
		{
			return (float)Math.Ceiling((double)x);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000202B8 File Offset: 0x0001E4B8
		public static float Round(float x)
		{
			return (float)Math.Round((double)x);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x000202D4 File Offset: 0x0001E4D4
		public static float Remainder(float x, float y)
		{
			return x - MathUtils.Floor(x / y) * y;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x000202F4 File Offset: 0x0001E4F4
		public static float Sqr(float x)
		{
			return x * x;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0002030C File Offset: 0x0001E50C
		public static float Sqrt(float x)
		{
			return (float)Math.Sqrt((double)x);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00020328 File Offset: 0x0001E528
		public static float Sin(float x)
		{
			return (float)Math.Sin((double)x);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00020344 File Offset: 0x0001E544
		public static float Cos(float x)
		{
			return (float)Math.Cos((double)x);
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00020360 File Offset: 0x0001E560
		public static float Tan(float x)
		{
			return (float)Math.Tan((double)x);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002037C File Offset: 0x0001E57C
		public static float Asin(float x)
		{
			return (float)Math.Asin((double)x);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00020398 File Offset: 0x0001E598
		public static float Acos(float x)
		{
			return (float)Math.Acos((double)x);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000203B4 File Offset: 0x0001E5B4
		public static float Atan(float x)
		{
			return (float)Math.Atan((double)x);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x000203D0 File Offset: 0x0001E5D0
		public static float Atan2(float y, float x)
		{
			return (float)Math.Atan2((double)y, (double)x);
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000203EC File Offset: 0x0001E5EC
		public static float Exp(float n)
		{
			return (float)Math.Exp((double)n);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00020408 File Offset: 0x0001E608
		public static float Log(float x)
		{
			return (float)Math.Log((double)x);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00020424 File Offset: 0x0001E624
		public static float Log10(float x)
		{
			return (float)Math.Log10((double)x);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00020440 File Offset: 0x0001E640
		public static float Pow(float x, float n)
		{
			return (float)Math.Pow((double)x, (double)n);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002045C File Offset: 0x0001E65C
		public static float PowSign(float x, float n)
		{
			return MathUtils.Sign(x) * MathUtils.Pow(MathUtils.Abs(x), n);
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00020484 File Offset: 0x0001E684
		public static float Lerp(float x1, float x2, float f)
		{
			return x1 + (x2 - x1) * f;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000204A0 File Offset: 0x0001E6A0
		public static float SmoothStep(float min, float max, float x)
		{
			x = MathUtils.Clamp((x - min) / (max - min), 0f, 1f);
			return x * x * (3f - 2f * x);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x000204DC File Offset: 0x0001E6DC
		public static float CatmullRom(float v1, float v2, float v3, float v4, float f)
		{
			float num = f * f;
			float num2 = num * f;
			return 0.5f * (2f * v2 + (v3 - v1) * f + (2f * v1 - 5f * v2 + 4f * v3 - v4) * num + (3f * v2 - v1 - 3f * v3 + v4) * num2);
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00020540 File Offset: 0x0001E740
		public static float NormalizeAngle(float angle)
		{
			angle = (float)Math.IEEERemainder((double)angle, 6.2831854820251465);
			bool flag = angle > 3.1415927f;
			if (flag)
			{
				angle -= 6.2831855f;
			}
			else
			{
				bool flag2 = angle <= -3.1415927f;
				if (flag2)
				{
					angle += 6.2831855f;
				}
			}
			return angle;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0002059C File Offset: 0x0001E79C
		public static float Sigmoid(float x, float steepness)
		{
			bool flag = x <= 0f;
			float result;
			if (flag)
			{
				result = 0f;
			}
			else
			{
				bool flag2 = x >= 1f;
				if (flag2)
				{
					result = 1f;
				}
				else
				{
					float num = MathUtils.Exp(steepness);
					float num2 = MathUtils.Exp(2f * steepness * x);
					result = num * (num2 - 1f) / ((num - 1f) * (num2 + num));
				}
			}
			return result;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0002060C File Offset: 0x0001E80C
		public static float DegToRad(float degrees)
		{
			return degrees / 180f * 3.1415927f;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0002062C File Offset: 0x0001E82C
		public static float RadToDeg(float radians)
		{
			return radians * 180f / 3.1415927f;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0002064C File Offset: 0x0001E84C
		public static double Min(double x1, double x2)
		{
			bool flag = x1 >= x2;
			double result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00020670 File Offset: 0x0001E870
		public static double Min(double x1, double x2, double x3)
		{
			return MathUtils.Min(MathUtils.Min(x1, x2), x3);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00020690 File Offset: 0x0001E890
		public static double Min(double x1, double x2, double x3, double x4)
		{
			return MathUtils.Min(MathUtils.Min(MathUtils.Min(x1, x2), x3), x4);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x000206B8 File Offset: 0x0001E8B8
		public static double Max(double x1, double x2)
		{
			bool flag = x1 <= x2;
			double result;
			if (flag)
			{
				result = x2;
			}
			else
			{
				result = x1;
			}
			return result;
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x000206DC File Offset: 0x0001E8DC
		public static double Max(double x1, double x2, double x3)
		{
			return MathUtils.Max(MathUtils.Max(x1, x2), x3);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x000206FC File Offset: 0x0001E8FC
		public static double Max(double x1, double x2, double x3, double x4)
		{
			return MathUtils.Max(MathUtils.Max(MathUtils.Max(x1, x2), x3), x4);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00020724 File Offset: 0x0001E924
		public static double Clamp(double x, double min, double max)
		{
			bool flag = x >= min;
			double result;
			if (flag)
			{
				bool flag2 = x <= max;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = max;
				}
			}
			else
			{
				result = min;
			}
			return result;
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00020758 File Offset: 0x0001E958
		public static double Saturate(double x)
		{
			bool flag = x >= 0.0;
			double result;
			if (flag)
			{
				bool flag2 = x <= 1.0;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = 1.0;
				}
			}
			else
			{
				result = 0.0;
			}
			return result;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000207AC File Offset: 0x0001E9AC
		public static double Sign(double x)
		{
			return (double)Math.Sign(x);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000207C8 File Offset: 0x0001E9C8
		public static double Abs(double x)
		{
			return Math.Abs(x);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x000207E0 File Offset: 0x0001E9E0
		public static double Floor(double x)
		{
			return Math.Floor(x);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000207F8 File Offset: 0x0001E9F8
		public static double Ceiling(double x)
		{
			return Math.Ceiling(x);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x00020810 File Offset: 0x0001EA10
		public static double Round(double x)
		{
			return Math.Round(x);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00020828 File Offset: 0x0001EA28
		public static double Remainder(double x, double y)
		{
			return x - MathUtils.Floor(x / y) * y;
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00020848 File Offset: 0x0001EA48
		public static double Sqr(double x)
		{
			return x * x;
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00020860 File Offset: 0x0001EA60
		public static double Sqrt(double x)
		{
			return Math.Sqrt(x);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00020878 File Offset: 0x0001EA78
		public static double Sin(double x)
		{
			return Math.Sin(x);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00020890 File Offset: 0x0001EA90
		public static double Cos(double x)
		{
			return Math.Cos(x);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000208A8 File Offset: 0x0001EAA8
		public static double Tan(double x)
		{
			return Math.Tan(x);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x000208C0 File Offset: 0x0001EAC0
		public static double Asin(double x)
		{
			return Math.Asin(x);
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x000208D8 File Offset: 0x0001EAD8
		public static double Acos(double x)
		{
			return Math.Acos(x);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000208F0 File Offset: 0x0001EAF0
		public static double Atan(double x)
		{
			return Math.Atan(x);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00020908 File Offset: 0x0001EB08
		public static double Atan2(double y, double x)
		{
			return Math.Atan2(y, x);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00020924 File Offset: 0x0001EB24
		public static double Exp(double n)
		{
			return Math.Exp(n);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0002093C File Offset: 0x0001EB3C
		public static double Log(double x)
		{
			return Math.Log(x);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x00020954 File Offset: 0x0001EB54
		public static double Log10(double x)
		{
			return Math.Log10(x);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0002096C File Offset: 0x0001EB6C
		public static double Pow(double x, double n)
		{
			return Math.Pow(x, n);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x00020988 File Offset: 0x0001EB88
		public static double PowSign(double x, double n)
		{
			return MathUtils.Sign(x) * MathUtils.Pow(MathUtils.Abs(x), n);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000209B0 File Offset: 0x0001EBB0
		public static double Lerp(double x1, double x2, double f)
		{
			return x1 + (x2 - x1) * f;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000209CC File Offset: 0x0001EBCC
		public static double SmoothStep(double min, double max, double x)
		{
			x = MathUtils.Clamp((x - min) / (max - min), 0.0, 1.0);
			return x * x * (3.0 - 2.0 * x);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00020A18 File Offset: 0x0001EC18
		public static double CatmullRom(double v1, double v2, double v3, double v4, double f)
		{
			double num = f * f;
			double num2 = num * f;
			return 0.5 * (2.0 * v2 + (v3 - v1) * f + (2.0 * v1 - 5.0 * v2 + 4.0 * v3 - v4) * num + (3.0 * v2 - v1 - 3.0 * v3 + v4) * num2);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00020A98 File Offset: 0x0001EC98
		public static double NormalizeAngle(double angle)
		{
			angle = Math.IEEERemainder(angle, 6.283185307179586);
			bool flag = angle > 3.1415927410125732;
			if (flag)
			{
				angle -= 6.283185307179586;
			}
			else
			{
				bool flag2 = angle <= -3.141592653589793;
				if (flag2)
				{
					angle += 6.283185307179586;
				}
			}
			return angle;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00020B00 File Offset: 0x0001ED00
		public static double DegToRad(double degrees)
		{
			return degrees / 180.0 * 3.141592653589793;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00020B28 File Offset: 0x0001ED28
		public static double RadToDeg(double radians)
		{
			return radians * 180.0 / 3.141592653589793;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00020B50 File Offset: 0x0001ED50
		public static float LinearStep(float zero, float one, float f)
		{
			return MathUtils.Saturate((f - zero) / (one - zero));
		}

		// Token: 0x0400033B RID: 827
		public const float PI = 3.1415927f;

		// Token: 0x0400033C RID: 828
		public const float E = 2.7182817f;
	}
}
