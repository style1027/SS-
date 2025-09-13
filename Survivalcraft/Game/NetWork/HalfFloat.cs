using System;

namespace Game.NetWork
{
	// Token: 0x0200043F RID: 1087
	public class HalfFloat
	{
		// Token: 0x0600251E RID: 9502 RVA: 0x00141838 File Offset: 0x0013FA38
		public static byte[] FloatToHalf(float f)
		{
			byte[] bytes = BitConverter.GetBytes(f);
			byte sign = 128;
			byte[] myByte = new byte[2];
			sign = (bytes[3] & sign);
			sbyte exp = (sbyte)(bytes[3] << 1);
			exp += (sbyte)(bytes[2] >> 7);
			exp -= sbyte.MaxValue;
			exp += (sbyte)((1 << HalfFloat.expSize - 1) - 1);
			if (exp < 0)
			{
				exp = 0;
			}
			ushort i = (ushort)(bytes[2] & 127);
			i = (ushort)(i << HalfFloat.mSize - 7);
			i += (ushort)(bytes[1] >> 15 - HalfFloat.mSize);
			if ((bytes[1] >> 15 - HalfFloat.mSize - 1 & 1) == 1)
			{
				i += 1;
			}
			if (i >= (ushort)Math.Pow(2.0, (double)HalfFloat.mSize))
			{
				i -= 1;
			}
			ushort result = (ushort)sign;
			result = (ushort)(result << 8);
			short temp = (short)exp;
			temp = (short)(temp << 15 - HalfFloat.expSize);
			result += (ushort)temp;
			result += i;
			myByte[0] = (byte)result;
			myByte[1] = (byte)(result >> 8);
			return myByte;
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x0014193C File Offset: 0x0013FB3C
		public static float HalfToFloat(byte[] myByte)
		{
			ushort h = (ushort)myByte[1];
			h = (ushort)(h << 8);
			h += (ushort)myByte[0];
			int sign = 1;
			double temp = 0.0;
			if (h >> 15 == 1)
			{
				sign = -1;
			}
			int exp = (int)(h & 32767);
			exp >>= HalfFloat.mSize;
			exp -= (1 << HalfFloat.expSize - 1) - 1;
			uint i = (uint)((uint)h << HalfFloat.expSize + 1) >> HalfFloat.expSize + 1;
			for (int j = 0; j < HalfFloat.mSize; j++)
			{
				if ((i & 1U) == 1U)
				{
					temp += Math.Pow(2.0, (double)(j - HalfFloat.mSize));
				}
				i >>= 1;
			}
			temp += 1.0;
			temp *= Math.Pow(2.0, (double)exp);
			float result = (float)temp;
			return result * (float)sign;
		}

		// Token: 0x040018E7 RID: 6375
		private static int expSize = 6;

		// Token: 0x040018E8 RID: 6376
		private static int mSize = 15 - HalfFloat.expSize;
	}
}
