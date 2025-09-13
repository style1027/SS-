using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MessagePack.Internal
{
	// Token: 0x02000057 RID: 87
	[StructLayout(LayoutKind.Explicit, Pack = 1)]
	internal struct GuidBits
	{
		// Token: 0x060002BF RID: 703 RVA: 0x00010611 File Offset: 0x0000E811
		private unsafe static ReadOnlySpan<byte> GetByteToHexStringHigh()
		{
			return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.5271CD636451FF809DBF4FEFAFDF6256A9D6DE9AAB898594763168674B72C75D), 256);
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00010622 File Offset: 0x0000E822
		private unsafe static ReadOnlySpan<byte> GetByteToHexStringLow()
		{
			return new ReadOnlySpan<byte>((void*)(&<PrivateImplementationDetails>.2F8AB27C794DB6AFCC4F795F819F1D1C0D90FE357D0584CB0C38710838013AA5), 256);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00010633 File Offset: 0x0000E833
		public GuidBits(ref Guid value)
		{
			this = default(GuidBits);
			this.Value = value;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00010648 File Offset: 0x0000E848
		public unsafe GuidBits(ReadOnlySpan<byte> utf8string)
		{
			this = default(GuidBits);
			if (utf8string.Length == 32)
			{
				if (BitConverter.IsLittleEndian)
				{
					this.Byte0 = GuidBits.Parse(utf8string, 6);
					this.Byte1 = GuidBits.Parse(utf8string, 4);
					this.Byte2 = GuidBits.Parse(utf8string, 2);
					this.Byte3 = GuidBits.Parse(utf8string, 0);
					this.Byte4 = GuidBits.Parse(utf8string, 10);
					this.Byte5 = GuidBits.Parse(utf8string, 8);
					this.Byte6 = GuidBits.Parse(utf8string, 14);
					this.Byte7 = GuidBits.Parse(utf8string, 12);
				}
				else
				{
					this.Byte0 = GuidBits.Parse(utf8string, 0);
					this.Byte1 = GuidBits.Parse(utf8string, 2);
					this.Byte2 = GuidBits.Parse(utf8string, 4);
					this.Byte3 = GuidBits.Parse(utf8string, 6);
					this.Byte4 = GuidBits.Parse(utf8string, 8);
					this.Byte5 = GuidBits.Parse(utf8string, 10);
					this.Byte6 = GuidBits.Parse(utf8string, 12);
					this.Byte7 = GuidBits.Parse(utf8string, 14);
				}
				this.Byte8 = GuidBits.Parse(utf8string, 16);
				this.Byte9 = GuidBits.Parse(utf8string, 18);
				this.Byte10 = GuidBits.Parse(utf8string, 20);
				this.Byte11 = GuidBits.Parse(utf8string, 22);
				this.Byte12 = GuidBits.Parse(utf8string, 24);
				this.Byte13 = GuidBits.Parse(utf8string, 26);
				this.Byte14 = GuidBits.Parse(utf8string, 28);
				this.Byte15 = GuidBits.Parse(utf8string, 30);
				return;
			}
			if (utf8string.Length == 36)
			{
				if (BitConverter.IsLittleEndian)
				{
					this.Byte0 = GuidBits.Parse(utf8string, 6);
					this.Byte1 = GuidBits.Parse(utf8string, 4);
					this.Byte2 = GuidBits.Parse(utf8string, 2);
					this.Byte3 = GuidBits.Parse(utf8string, 0);
					if (*utf8string[8] != 45)
					{
						goto IL_329;
					}
					this.Byte4 = GuidBits.Parse(utf8string, 11);
					this.Byte5 = GuidBits.Parse(utf8string, 9);
					if (*utf8string[13] != 45)
					{
						goto IL_329;
					}
					this.Byte6 = GuidBits.Parse(utf8string, 16);
					this.Byte7 = GuidBits.Parse(utf8string, 14);
				}
				else
				{
					this.Byte0 = GuidBits.Parse(utf8string, 0);
					this.Byte1 = GuidBits.Parse(utf8string, 2);
					this.Byte2 = GuidBits.Parse(utf8string, 4);
					this.Byte3 = GuidBits.Parse(utf8string, 6);
					if (*utf8string[8] != 45)
					{
						goto IL_329;
					}
					this.Byte4 = GuidBits.Parse(utf8string, 9);
					this.Byte5 = GuidBits.Parse(utf8string, 11);
					if (*utf8string[13] != 45)
					{
						goto IL_329;
					}
					this.Byte6 = GuidBits.Parse(utf8string, 14);
					this.Byte7 = GuidBits.Parse(utf8string, 16);
				}
				if (*utf8string[18] == 45)
				{
					this.Byte8 = GuidBits.Parse(utf8string, 19);
					this.Byte9 = GuidBits.Parse(utf8string, 21);
					if (*utf8string[23] == 45)
					{
						this.Byte10 = GuidBits.Parse(utf8string, 24);
						this.Byte11 = GuidBits.Parse(utf8string, 26);
						this.Byte12 = GuidBits.Parse(utf8string, 28);
						this.Byte13 = GuidBits.Parse(utf8string, 30);
						this.Byte14 = GuidBits.Parse(utf8string, 32);
						this.Byte15 = GuidBits.Parse(utf8string, 34);
						return;
					}
				}
			}
			IL_329:
			throw new MessagePackSerializationException("Invalid Guid Pattern.");
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00010988 File Offset: 0x0000EB88
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private unsafe static byte Parse(ReadOnlySpan<byte> bytes, int highOffset)
		{
			return GuidBits.SwitchParse(*bytes[highOffset]) * 16 + GuidBits.SwitchParse(*bytes[highOffset + 1]);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000109B0 File Offset: 0x0000EBB0
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static byte SwitchParse(byte b)
		{
			switch (b)
			{
			case 48:
			case 49:
			case 50:
			case 51:
			case 52:
			case 53:
			case 54:
			case 55:
			case 56:
			case 57:
				return b - 48;
			case 65:
			case 66:
			case 67:
			case 68:
			case 69:
			case 70:
				return b - 55;
			case 97:
			case 98:
			case 99:
			case 100:
			case 101:
			case 102:
				return b - 87;
			}
			throw new MessagePackSerializationException("Invalid Guid Pattern.");
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00010B80 File Offset: 0x0000ED80
		public unsafe void Write(Span<byte> buffer)
		{
			ReadOnlySpan<byte> byteToHexStringHigh = GuidBits.GetByteToHexStringHigh();
			ReadOnlySpan<byte> byteToHexStringLow = GuidBits.GetByteToHexStringLow();
			if (BitConverter.IsLittleEndian)
			{
				*buffer[6] = *byteToHexStringHigh[(int)this.Byte0];
				*buffer[7] = *byteToHexStringLow[(int)this.Byte0];
				*buffer[4] = *byteToHexStringHigh[(int)this.Byte1];
				*buffer[5] = *byteToHexStringLow[(int)this.Byte1];
				*buffer[2] = *byteToHexStringHigh[(int)this.Byte2];
				*buffer[3] = *byteToHexStringLow[(int)this.Byte2];
				*buffer[0] = *byteToHexStringHigh[(int)this.Byte3];
				*buffer[1] = *byteToHexStringLow[(int)this.Byte3];
				*buffer[8] = 45;
				*buffer[11] = *byteToHexStringHigh[(int)this.Byte4];
				*buffer[12] = *byteToHexStringLow[(int)this.Byte4];
				*buffer[9] = *byteToHexStringHigh[(int)this.Byte5];
				*buffer[10] = *byteToHexStringLow[(int)this.Byte5];
				*buffer[13] = 45;
				*buffer[16] = *byteToHexStringHigh[(int)this.Byte6];
				*buffer[17] = *byteToHexStringLow[(int)this.Byte6];
				*buffer[14] = *byteToHexStringHigh[(int)this.Byte7];
				*buffer[15] = *byteToHexStringLow[(int)this.Byte7];
			}
			else
			{
				*buffer[0] = *byteToHexStringHigh[(int)this.Byte0];
				*buffer[1] = *byteToHexStringLow[(int)this.Byte0];
				*buffer[2] = *byteToHexStringHigh[(int)this.Byte1];
				*buffer[3] = *byteToHexStringLow[(int)this.Byte1];
				*buffer[4] = *byteToHexStringHigh[(int)this.Byte2];
				*buffer[5] = *byteToHexStringLow[(int)this.Byte2];
				*buffer[6] = *byteToHexStringHigh[(int)this.Byte3];
				*buffer[7] = *byteToHexStringLow[(int)this.Byte3];
				*buffer[8] = 45;
				*buffer[9] = *byteToHexStringHigh[(int)this.Byte4];
				*buffer[10] = *byteToHexStringLow[(int)this.Byte4];
				*buffer[11] = *byteToHexStringHigh[(int)this.Byte5];
				*buffer[12] = *byteToHexStringLow[(int)this.Byte5];
				*buffer[13] = 45;
				*buffer[14] = *byteToHexStringHigh[(int)this.Byte6];
				*buffer[15] = *byteToHexStringLow[(int)this.Byte6];
				*buffer[16] = *byteToHexStringHigh[(int)this.Byte7];
				*buffer[17] = *byteToHexStringLow[(int)this.Byte7];
			}
			*buffer[18] = 45;
			*buffer[19] = *byteToHexStringHigh[(int)this.Byte8];
			*buffer[20] = *byteToHexStringLow[(int)this.Byte8];
			*buffer[21] = *byteToHexStringHigh[(int)this.Byte9];
			*buffer[22] = *byteToHexStringLow[(int)this.Byte9];
			*buffer[23] = 45;
			*buffer[24] = *byteToHexStringHigh[(int)this.Byte10];
			*buffer[25] = *byteToHexStringLow[(int)this.Byte10];
			*buffer[26] = *byteToHexStringHigh[(int)this.Byte11];
			*buffer[27] = *byteToHexStringLow[(int)this.Byte11];
			*buffer[28] = *byteToHexStringHigh[(int)this.Byte12];
			*buffer[29] = *byteToHexStringLow[(int)this.Byte12];
			*buffer[30] = *byteToHexStringHigh[(int)this.Byte13];
			*buffer[31] = *byteToHexStringLow[(int)this.Byte13];
			*buffer[32] = *byteToHexStringHigh[(int)this.Byte14];
			*buffer[33] = *byteToHexStringLow[(int)this.Byte14];
			*buffer[34] = *byteToHexStringHigh[(int)this.Byte15];
			*buffer[35] = *byteToHexStringLow[(int)this.Byte15];
		}

		// Token: 0x0400015D RID: 349
		[FieldOffset(0)]
		public readonly Guid Value;

		// Token: 0x0400015E RID: 350
		[FieldOffset(0)]
		public readonly byte Byte0;

		// Token: 0x0400015F RID: 351
		[FieldOffset(1)]
		public readonly byte Byte1;

		// Token: 0x04000160 RID: 352
		[FieldOffset(2)]
		public readonly byte Byte2;

		// Token: 0x04000161 RID: 353
		[FieldOffset(3)]
		public readonly byte Byte3;

		// Token: 0x04000162 RID: 354
		[FieldOffset(4)]
		public readonly byte Byte4;

		// Token: 0x04000163 RID: 355
		[FieldOffset(5)]
		public readonly byte Byte5;

		// Token: 0x04000164 RID: 356
		[FieldOffset(6)]
		public readonly byte Byte6;

		// Token: 0x04000165 RID: 357
		[FieldOffset(7)]
		public readonly byte Byte7;

		// Token: 0x04000166 RID: 358
		[FieldOffset(8)]
		public readonly byte Byte8;

		// Token: 0x04000167 RID: 359
		[FieldOffset(9)]
		public readonly byte Byte9;

		// Token: 0x04000168 RID: 360
		[FieldOffset(10)]
		public readonly byte Byte10;

		// Token: 0x04000169 RID: 361
		[FieldOffset(11)]
		public readonly byte Byte11;

		// Token: 0x0400016A RID: 362
		[FieldOffset(12)]
		public readonly byte Byte12;

		// Token: 0x0400016B RID: 363
		[FieldOffset(13)]
		public readonly byte Byte13;

		// Token: 0x0400016C RID: 364
		[FieldOffset(14)]
		public readonly byte Byte14;

		// Token: 0x0400016D RID: 365
		[FieldOffset(15)]
		public readonly byte Byte15;
	}
}
