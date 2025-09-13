using System;
using System.Collections.Generic;

namespace Game.NetWork
{
	// Token: 0x0200044C RID: 1100
	public class TestNumSerial
	{
		// Token: 0x06002588 RID: 9608 RVA: 0x00142C60 File Offset: 0x00140E60
		public static byte[] SerialFloat(float f)
		{
			byte[] data = null;
			int p = (int)f;
			float remain = f - (float)p;
			int d = (int)(remain * 1000000f);
			return data;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x00142C81 File Offset: 0x00140E81
		public static void DeSerialFloat()
		{
		}

		// Token: 0x0600258A RID: 9610 RVA: 0x00142C84 File Offset: 0x00140E84
		public static byte[] SerialInt(int v)
		{
			List<byte> buf = new List<byte>();
			byte dataByte = 0;
			if (v < 0)
			{
				dataByte |= 128;
			}
			uint vv = (uint)(v & int.MaxValue);
			if (vv <= 255U)
			{
				dataByte |= 1;
			}
			else if (vv <= 65535U)
			{
				dataByte |= 2;
			}
			else if (vv <= 16777215U)
			{
				dataByte |= 3;
			}
			else
			{
				dataByte |= 4;
			}
			return buf.ToArray();
		}

		// Token: 0x0600258B RID: 9611 RVA: 0x00142CE8 File Offset: 0x00140EE8
		public static int DeSerialInt(byte[] buf)
		{
			byte[] data = CommonLib.Decompress(buf);
			int v = 0;
			for (int i = data.Length - 1; i >= 0; i--)
			{
				v |= (int)data[i];
				v <<= 8;
			}
			return v;
		}
	}
}
