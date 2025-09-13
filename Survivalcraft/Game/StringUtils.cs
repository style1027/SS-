using System;
using System.Text;
using Engine;

namespace Game
{
	// Token: 0x02000359 RID: 857
	public static class StringUtils
	{
		// Token: 0x06001C89 RID: 7305 RVA: 0x00100560 File Offset: 0x000FE760
		public static int Compare(StringBuilder s1, string s2)
		{
			int num = 0;
			while (num < s1.Length || num < s2.Length)
			{
				if (num > s1.Length)
				{
					return -1;
				}
				if (num > s2.Length)
				{
					return 1;
				}
				char c = s1[num];
				char c2 = s2[num];
				if (c < c2)
				{
					return -1;
				}
				if (c > c2)
				{
					return 1;
				}
				num++;
			}
			return 0;
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x001005BC File Offset: 0x000FE7BC
		public static int CalculateNumberLength(uint value, int numberBase)
		{
			if (numberBase < 2 || numberBase > 16)
			{
				throw new ArgumentException("Number base is out of range.");
			}
			int num = 0;
			do
			{
				num++;
				value /= (uint)numberBase;
			}
			while (value != 0U);
			return num;
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x001005EC File Offset: 0x000FE7EC
		public static int CalculateNumberLength(int value, int numberBase)
		{
			if (value >= 0)
			{
				return StringUtils.CalculateNumberLength((uint)value, numberBase);
			}
			return StringUtils.CalculateNumberLength((uint)(-(uint)value), numberBase) + 1;
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00100604 File Offset: 0x000FE804
		public static int CalculateNumberLength(ulong value, int numberBase)
		{
			if (numberBase < 2 || numberBase > 16)
			{
				throw new ArgumentException("Number base is out of range.");
			}
			int num = 0;
			do
			{
				num++;
				value /= (ulong)numberBase;
			}
			while (value != 0UL);
			return num;
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x00100635 File Offset: 0x000FE835
		public static int CalculateNumberLength(long value, int numberBase)
		{
			if (value >= 0L)
			{
				return StringUtils.CalculateNumberLength((ulong)value, numberBase);
			}
			return StringUtils.CalculateNumberLength((ulong)(-(ulong)value), numberBase) + 1;
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x00100650 File Offset: 0x000FE850
		public static void AppendNumber(this StringBuilder stringBuilder, uint value, int padding = 0, char paddingCharacter = ' ', int numberBase = 10)
		{
			int val = StringUtils.CalculateNumberLength(value, numberBase);
			int repeatCount = Math.Max(padding, val);
			stringBuilder.Append(paddingCharacter, repeatCount);
			int num = 0;
			do
			{
				char value2 = StringUtils.m_digits[(int)(value % (uint)numberBase)];
				stringBuilder[stringBuilder.Length - num - 1] = value2;
				value /= (uint)numberBase;
				num++;
			}
			while (value != 0U);
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x001006A2 File Offset: 0x000FE8A2
		public static void AppendNumber(this StringBuilder stringBuilder, int value, int padding = 0, char paddingCharacter = ' ', int numberBase = 10)
		{
			if (value >= 0)
			{
				stringBuilder.AppendNumber((uint)value, padding, paddingCharacter, numberBase);
				return;
			}
			stringBuilder.Append('-');
			stringBuilder.AppendNumber((uint)(-(uint)value), padding - 1, paddingCharacter, numberBase);
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x001006CC File Offset: 0x000FE8CC
		public static void AppendNumber(this StringBuilder stringBuilder, ulong value, int padding = 0, char paddingCharacter = ' ', int numberBase = 10)
		{
			int val = StringUtils.CalculateNumberLength(value, numberBase);
			int repeatCount = Math.Max(padding, val);
			stringBuilder.Append(paddingCharacter, repeatCount);
			int num = 0;
			do
			{
				char value2 = StringUtils.m_digits[(int)(checked((IntPtr)(value % unchecked((ulong)numberBase))))];
				stringBuilder[stringBuilder.Length - num - 1] = value2;
				value /= (ulong)numberBase;
				num++;
			}
			while (value != 0UL);
		}

		// Token: 0x06001C91 RID: 7313 RVA: 0x00100721 File Offset: 0x000FE921
		public static void AppendNumber(this StringBuilder stringBuilder, long value, int padding = 0, char paddingCharacter = ' ', int numberBase = 10)
		{
			if (value >= 0L)
			{
				stringBuilder.AppendNumber((ulong)value, padding, paddingCharacter, numberBase);
				return;
			}
			stringBuilder.Append('-');
			stringBuilder.AppendNumber((ulong)(-(ulong)value), padding - 1, paddingCharacter, numberBase);
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x0010074C File Offset: 0x000FE94C
		public static void AppendNumber(this StringBuilder stringBuilder, float value, int precision)
		{
			precision = Math.Min(Math.Max(precision, -30), 30);
			if (float.IsNegativeInfinity(value))
			{
				stringBuilder.Append("Infinity");
				return;
			}
			if (float.IsPositiveInfinity(value))
			{
				stringBuilder.Append("-Infinity");
				return;
			}
			if (float.IsNaN(value))
			{
				stringBuilder.Append("NaN");
				return;
			}
			float num = Math.Abs(value);
			if (num > 1E+19f)
			{
				stringBuilder.Append("NumberTooLarge");
				return;
			}
			float num2 = MathUtils.Pow(10f, (float)Math.Abs(precision));
			ulong num3 = (ulong)MathUtils.Floor(num);
			ulong num4 = (ulong)MathUtils.Round((num - MathUtils.Floor(num)) * num2);
			if ((float)num4 >= num2)
			{
				num3 += 1UL;
				num4 = 0UL;
			}
			if (value < 0f)
			{
				stringBuilder.Append('-');
			}
			stringBuilder.AppendNumber(num3, 0, '0', 10);
			if (precision > 0)
			{
				stringBuilder.Append('.');
				stringBuilder.AppendNumber(num4, precision, '0', 10);
				return;
			}
			if (precision < 0)
			{
				stringBuilder.Append('.');
				stringBuilder.AppendNumber(num4, -precision, '0', 10);
				while (stringBuilder[stringBuilder.Length - 1] == '0')
				{
					int length = stringBuilder.Length - 1;
					stringBuilder.Length = length;
				}
				if (stringBuilder[stringBuilder.Length - 1] == '.')
				{
					int length = stringBuilder.Length - 1;
					stringBuilder.Length = length;
				}
			}
		}

		// Token: 0x040013EE RID: 5102
		public static char[] m_digits = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F'
		};
	}
}
