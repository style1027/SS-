using System;
using LiteNetLib.Utils;

namespace LiteNetLib
{
	// Token: 0x0200001C RID: 28
	internal sealed class NetPacket
	{
		// Token: 0x060000BD RID: 189 RVA: 0x000056C8 File Offset: 0x000038C8
		static NetPacket()
		{
			for (int i = 0; i < NetPacket.HeaderSizes.Length; i++)
			{
				switch ((byte)i)
				{
				case 1:
				case 2:
					NetPacket.HeaderSizes[i] = 4;
					break;
				case 3:
					NetPacket.HeaderSizes[i] = 3;
					break;
				case 4:
					NetPacket.HeaderSizes[i] = 11;
					break;
				case 5:
					NetPacket.HeaderSizes[i] = 14;
					break;
				case 6:
					NetPacket.HeaderSizes[i] = 11;
					break;
				case 7:
					NetPacket.HeaderSizes[i] = 9;
					break;
				default:
					NetPacket.HeaderSizes[i] = 1;
					break;
				}
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00005790 File Offset: 0x00003990
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000057AE File Offset: 0x000039AE
		public PacketProperty Property
		{
			get
			{
				return (PacketProperty)(this.RawData[0] & 31);
			}
			set
			{
				this.RawData[0] = ((this.RawData[0] & 224) | (byte)value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000057CC File Offset: 0x000039CC
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000057EC File Offset: 0x000039EC
		public byte ConnectionNumber
		{
			get
			{
				return (byte)((this.RawData[0] & 96) >> 5);
			}
			set
			{
				this.RawData[0] = (byte)((int)(this.RawData[0] & 159) | (int)value << 5);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000580C File Offset: 0x00003A0C
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x0000582A File Offset: 0x00003A2A
		public ushort Sequence
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 1);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 1, value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x0000583C File Offset: 0x00003A3C
		public bool IsFragmented
		{
			get
			{
				return (this.RawData[0] & 128) > 0;
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0000585F File Offset: 0x00003A5F
		public void MarkFragmented()
		{
			byte[] rawData = this.RawData;
			int num = 0;
			rawData[num] |= 128;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005878 File Offset: 0x00003A78
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005892 File Offset: 0x00003A92
		public byte ChannelId
		{
			get
			{
				return this.RawData[3];
			}
			set
			{
				this.RawData[3] = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000058A0 File Offset: 0x00003AA0
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x000058BE File Offset: 0x00003ABE
		public ushort FragmentId
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 4);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 4, value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000058D0 File Offset: 0x00003AD0
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000058EE File Offset: 0x00003AEE
		public ushort FragmentPart
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 6);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 6, value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00005900 File Offset: 0x00003B00
		// (set) Token: 0x060000CD RID: 205 RVA: 0x0000591E File Offset: 0x00003B1E
		public ushort FragmentsTotal
		{
			get
			{
				return BitConverter.ToUInt16(this.RawData, 8);
			}
			set
			{
				FastBitConverter.GetBytes(this.RawData, 8, value);
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000592F File Offset: 0x00003B2F
		public NetPacket(int size)
		{
			this.RawData = new byte[size];
			this.Size = size;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000594C File Offset: 0x00003B4C
		public NetPacket(PacketProperty property, int size)
		{
			size += NetPacket.GetHeaderSize(property);
			this.RawData = new byte[size];
			this.Property = property;
			this.Size = size;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000597C File Offset: 0x00003B7C
		public static int GetHeaderSize(PacketProperty property)
		{
			return NetPacket.HeaderSizes[(int)property];
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005998 File Offset: 0x00003B98
		public int GetHeaderSize()
		{
			return NetPacket.HeaderSizes[(int)(this.RawData[0] & 31)];
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000059BC File Offset: 0x00003BBC
		public bool Verify()
		{
			byte property = this.RawData[0] & 31;
			bool flag = (int)property > NetPacket.LastProperty;
			bool result;
			if (flag)
			{
				result = false;
			}
			else
			{
				int headerSize = NetPacket.HeaderSizes[(int)property];
				bool fragmented = (this.RawData[0] & 128) > 0;
				result = (this.Size >= headerSize && (!fragmented || this.Size >= headerSize + 6));
			}
			return result;
		}

		// Token: 0x040000AC RID: 172
		private static readonly int LastProperty = Enum.GetValues(typeof(PacketProperty)).Length;

		// Token: 0x040000AD RID: 173
		private static readonly int[] HeaderSizes = new int[NetPacket.LastProperty + 1];

		// Token: 0x040000AE RID: 174
		public byte[] RawData;

		// Token: 0x040000AF RID: 175
		public int Size;

		// Token: 0x040000B0 RID: 176
		public object UserData;

		// Token: 0x040000B1 RID: 177
		public NetPacket Next;
	}
}
