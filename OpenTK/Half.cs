using System;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;

namespace OpenTK
{
	// Token: 0x02000535 RID: 1333
	[Serializable]
	public struct Half : ISerializable, IComparable<Half>, IFormattable, IEquatable<Half>
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600415E RID: 16734 RVA: 0x000AFF20 File Offset: 0x000AE120
		public bool IsZero
		{
			get
			{
				return this.bits == 0 || this.bits == 32768;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x0600415F RID: 16735 RVA: 0x000AFF3C File Offset: 0x000AE13C
		public bool IsNaN
		{
			get
			{
				return (this.bits & 31744) == 31744 && (this.bits & 1023) != 0;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06004160 RID: 16736 RVA: 0x000AFF68 File Offset: 0x000AE168
		public bool IsPositiveInfinity
		{
			get
			{
				return this.bits == 31744;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06004161 RID: 16737 RVA: 0x000AFF78 File Offset: 0x000AE178
		public bool IsNegativeInfinity
		{
			get
			{
				return this.bits == 64512;
			}
		}

		// Token: 0x06004162 RID: 16738 RVA: 0x000AFF88 File Offset: 0x000AE188
		public unsafe Half(float f)
		{
			this = default(Half);
			this.bits = this.SingleToHalf(*(int*)(&f));
		}

		// Token: 0x06004163 RID: 16739 RVA: 0x000AFFA4 File Offset: 0x000AE1A4
		public Half(float f, bool throwOnError)
		{
			this = new Half(f);
			if (throwOnError)
			{
				if (f > Half.MaxValue)
				{
					throw new ArithmeticException("Half: Positive maximum value exceeded.");
				}
				if (f < -Half.MaxValue)
				{
					throw new ArithmeticException("Half: Negative minimum value exceeded.");
				}
				if (float.IsNaN(f))
				{
					throw new ArithmeticException("Half: Input is not a number (NaN).");
				}
				if (float.IsPositiveInfinity(f))
				{
					throw new ArithmeticException("Half: Input is positive infinity.");
				}
				if (float.IsNegativeInfinity(f))
				{
					throw new ArithmeticException("Half: Input is negative infinity.");
				}
			}
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x000B001C File Offset: 0x000AE21C
		public Half(double d)
		{
			this = new Half((float)d);
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x000B0028 File Offset: 0x000AE228
		public Half(double d, bool throwOnError)
		{
			this = new Half((float)d, throwOnError);
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x000B0034 File Offset: 0x000AE234
		private ushort SingleToHalf(int si32)
		{
			int num = si32 >> 16 & 32768;
			int num2 = (si32 >> 23 & 255) - 112;
			int num3 = si32 & 8388607;
			if (num2 <= 0)
			{
				if (num2 < -10)
				{
					return (ushort)num;
				}
				num3 |= 8388608;
				int num4 = 14 - num2;
				int num5 = (1 << num4 - 1) - 1;
				int num6 = num3 >> num4 & 1;
				num3 = num3 + num5 + num6 >> num4;
				return (ushort)(num | num3);
			}
			else if (num2 == 143)
			{
				if (num3 == 0)
				{
					return (ushort)(num | 31744);
				}
				num3 >>= 13;
				return (ushort)(num | 31744 | num3 | ((num3 == 0) ? 1 : 0));
			}
			else
			{
				num3 = num3 + 4095 + (num3 >> 13 & 1);
				if ((num3 & 8388608) != 0)
				{
					num3 = 0;
					num2++;
				}
				if (num2 > 30)
				{
					throw new ArithmeticException("Half: Hardware floating-point overflow.");
				}
				return (ushort)(num | num2 << 10 | num3 >> 13);
			}
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x000B010C File Offset: 0x000AE30C
		public unsafe float ToSingle()
		{
			int num = this.HalfToFloat(this.bits);
			return *(float*)(&num);
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x000B012C File Offset: 0x000AE32C
		private int HalfToFloat(ushort ui16)
		{
			int num = ui16 >> 15 & 1;
			int num2 = ui16 >> 10 & 31;
			int num3 = (int)(ui16 & 1023);
			if (num2 == 0)
			{
				if (num3 == 0)
				{
					return num << 31;
				}
				while ((num3 & 1024) == 0)
				{
					num3 <<= 1;
					num2--;
				}
				num2++;
				num3 &= -1025;
			}
			else if (num2 == 31)
			{
				if (num3 == 0)
				{
					return num << 31 | 2139095040;
				}
				return num << 31 | 2139095040 | num3 << 13;
			}
			num2 += 112;
			num3 <<= 13;
			return num << 31 | num2 << 23 | num3;
		}

		// Token: 0x06004169 RID: 16745 RVA: 0x000B01B4 File Offset: 0x000AE3B4
		public static explicit operator Half(float f)
		{
			return new Half(f);
		}

		// Token: 0x0600416A RID: 16746 RVA: 0x000B01BC File Offset: 0x000AE3BC
		public static explicit operator Half(double d)
		{
			return new Half(d);
		}

		// Token: 0x0600416B RID: 16747 RVA: 0x000B01C4 File Offset: 0x000AE3C4
		public static implicit operator float(Half h)
		{
			return h.ToSingle();
		}

		// Token: 0x0600416C RID: 16748 RVA: 0x000B01D0 File Offset: 0x000AE3D0
		public static implicit operator double(Half h)
		{
			return (double)h.ToSingle();
		}

		// Token: 0x0600416D RID: 16749 RVA: 0x000B01DC File Offset: 0x000AE3DC
		public Half(SerializationInfo info, StreamingContext context)
		{
			this.bits = (ushort)info.GetValue("bits", typeof(ushort));
		}

		// Token: 0x0600416E RID: 16750 RVA: 0x000B0200 File Offset: 0x000AE400
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("bits", this.bits);
		}

		// Token: 0x0600416F RID: 16751 RVA: 0x000B0214 File Offset: 0x000AE414
		public void FromBinaryStream(BinaryReader bin)
		{
			this.bits = bin.ReadUInt16();
		}

		// Token: 0x06004170 RID: 16752 RVA: 0x000B0224 File Offset: 0x000AE424
		public void ToBinaryStream(BinaryWriter bin)
		{
			bin.Write(this.bits);
		}

		// Token: 0x06004171 RID: 16753 RVA: 0x000B0234 File Offset: 0x000AE434
		public bool Equals(Half other)
		{
			short num = (short)other.bits;
			short num2 = (short)this.bits;
			if (num < 0)
			{
				num = (short)(32768 - (int)num);
			}
			if (num2 < 0)
			{
				num2 = (short)(32768 - (int)num2);
			}
			short num3 = Math.Abs(num - num2);
			return num3 <= 1;
		}

		// Token: 0x06004172 RID: 16754 RVA: 0x000B0280 File Offset: 0x000AE480
		public int CompareTo(Half other)
		{
			return this.CompareTo(other);
		}

		// Token: 0x06004173 RID: 16755 RVA: 0x000B02A8 File Offset: 0x000AE4A8
		public override string ToString()
		{
			return this.ToSingle().ToString();
		}

		// Token: 0x06004174 RID: 16756 RVA: 0x000B02C4 File Offset: 0x000AE4C4
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return this.ToSingle().ToString(format, formatProvider);
		}

		// Token: 0x06004175 RID: 16757 RVA: 0x000B02E4 File Offset: 0x000AE4E4
		public static Half Parse(string s)
		{
			return (Half)float.Parse(s);
		}

		// Token: 0x06004176 RID: 16758 RVA: 0x000B02F4 File Offset: 0x000AE4F4
		public static Half Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			return (Half)float.Parse(s, style, provider);
		}

		// Token: 0x06004177 RID: 16759 RVA: 0x000B0304 File Offset: 0x000AE504
		public static bool TryParse(string s, out Half result)
		{
			float num;
			bool result2 = float.TryParse(s, out num);
			result = (Half)num;
			return result2;
		}

		// Token: 0x06004178 RID: 16760 RVA: 0x000B0328 File Offset: 0x000AE528
		public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out Half result)
		{
			float num;
			bool result2 = float.TryParse(s, style, provider, out num);
			result = (Half)num;
			return result2;
		}

		// Token: 0x06004179 RID: 16761 RVA: 0x000B0350 File Offset: 0x000AE550
		public static byte[] GetBytes(Half h)
		{
			return BitConverter.GetBytes(h.bits);
		}

		// Token: 0x0600417A RID: 16762 RVA: 0x000B0360 File Offset: 0x000AE560
		public static Half FromBytes(byte[] value, int startIndex)
		{
			Half result;
			result.bits = BitConverter.ToUInt16(value, startIndex);
			return result;
		}

		// Token: 0x04004E2B RID: 20011
		private const int maxUlps = 1;

		// Token: 0x04004E2C RID: 20012
		private ushort bits;

		// Token: 0x04004E2D RID: 20013
		public static readonly int SizeInBytes = 2;

		// Token: 0x04004E2E RID: 20014
		public static readonly float MinValue = 5.9604645E-08f;

		// Token: 0x04004E2F RID: 20015
		public static readonly float MinNormalizedValue = 6.1035156E-05f;

		// Token: 0x04004E30 RID: 20016
		public static readonly float MaxValue = 65504f;

		// Token: 0x04004E31 RID: 20017
		public static readonly float Epsilon = 0.00097656f;
	}
}
