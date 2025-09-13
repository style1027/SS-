using System;
using System.Runtime.InteropServices;

namespace LiteNetLib.Utils
{
	// Token: 0x0200002C RID: 44
	public static class FastBitConverter
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00009C24 File Offset: 0x00007E24
		private static void WriteLittleEndian(byte[] buffer, int offset, ulong data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
			buffer[offset + 2] = (byte)(data >> 16);
			buffer[offset + 3] = (byte)(data >> 24);
			buffer[offset + 4] = (byte)(data >> 32);
			buffer[offset + 5] = (byte)(data >> 40);
			buffer[offset + 6] = (byte)(data >> 48);
			buffer[offset + 7] = (byte)(data >> 56);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00009C7C File Offset: 0x00007E7C
		private static void WriteLittleEndian(byte[] buffer, int offset, int data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
			buffer[offset + 2] = (byte)(data >> 16);
			buffer[offset + 3] = (byte)(data >> 24);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00009CA1 File Offset: 0x00007EA1
		public static void WriteLittleEndian(byte[] buffer, int offset, short data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public static void GetBytes(byte[] bytes, int startIndex, double value)
		{
			FastBitConverter.ConverterHelperDouble ch = new FastBitConverter.ConverterHelperDouble
			{
				Adouble = value
			};
			FastBitConverter.WriteLittleEndian(bytes, startIndex, ch.Along);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00009CE4 File Offset: 0x00007EE4
		public static void GetBytes(byte[] bytes, int startIndex, float value)
		{
			FastBitConverter.ConverterHelperFloat ch = new FastBitConverter.ConverterHelperFloat
			{
				Afloat = value
			};
			FastBitConverter.WriteLittleEndian(bytes, startIndex, ch.Aint);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00009D12 File Offset: 0x00007F12
		public static void GetBytes(byte[] bytes, int startIndex, short value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00009D1E File Offset: 0x00007F1E
		public static void GetBytes(byte[] bytes, int startIndex, ushort value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (short)value);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009D2B File Offset: 0x00007F2B
		public static void GetBytes(byte[] bytes, int startIndex, int value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00009D37 File Offset: 0x00007F37
		public static void GetBytes(byte[] bytes, int startIndex, uint value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (int)value);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00009D43 File Offset: 0x00007F43
		public static void GetBytes(byte[] bytes, int startIndex, long value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (ulong)value);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009D4F File Offset: 0x00007F4F
		public static void GetBytes(byte[] bytes, int startIndex, ulong value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x02000052 RID: 82
		[StructLayout(LayoutKind.Explicit)]
		private struct ConverterHelperDouble
		{
			// Token: 0x04000175 RID: 373
			[FieldOffset(0)]
			public ulong Along;

			// Token: 0x04000176 RID: 374
			[FieldOffset(0)]
			public double Adouble;
		}

		// Token: 0x02000053 RID: 83
		[StructLayout(LayoutKind.Explicit)]
		private struct ConverterHelperFloat
		{
			// Token: 0x04000177 RID: 375
			[FieldOffset(0)]
			public int Aint;

			// Token: 0x04000178 RID: 376
			[FieldOffset(0)]
			public float Afloat;
		}
	}
}
