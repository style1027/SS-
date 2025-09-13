using System;
using System.IO;
using System.Text;
using Hjg.Pngcs.Zlib;

namespace Hjg.Pngcs
{
	// Token: 0x02000025 RID: 37
	internal class PngHelperInternal
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0000C144 File Offset: 0x0000A344
		public static CRC32 GetCRC()
		{
			bool flag = PngHelperInternal.crc32Engine == null;
			if (flag)
			{
				PngHelperInternal.crc32Engine = new CRC32();
			}
			return PngHelperInternal.crc32Engine;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000C174 File Offset: 0x0000A374
		public static int DoubleToInt100000(double d)
		{
			return (int)(d * 100000.0 + 0.5);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000C19C File Offset: 0x0000A39C
		public static double IntToDouble100000(int i)
		{
			return (double)i / 100000.0;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		public static void WriteInt2(Stream os, int n)
		{
			byte[] b = new byte[]
			{
				(byte)(n >> 8 & 255),
				(byte)(n & 255)
			};
			PngHelperInternal.WriteBytes(os, b);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000C1F4 File Offset: 0x0000A3F4
		public static int ReadInt2(Stream mask0)
		{
			int result;
			try
			{
				int num = mask0.ReadByte();
				int num2 = mask0.ReadByte();
				bool flag = num == -1 || num2 == -1;
				if (flag)
				{
					result = -1;
				}
				else
				{
					result = (num << 8) + num2;
				}
			}
			catch (IOException cause)
			{
				throw new PngjInputException("error reading readInt2", cause);
			}
			return result;
		}

		// Token: 0x060001BB RID: 443 RVA: 0x0000C250 File Offset: 0x0000A450
		public static int ReadInt4(Stream mask0)
		{
			int result;
			try
			{
				int num = mask0.ReadByte();
				int num2 = mask0.ReadByte();
				int num3 = mask0.ReadByte();
				int num4 = mask0.ReadByte();
				bool flag = num == -1 || num2 == -1 || num3 == -1 || num4 == -1;
				if (flag)
				{
					result = -1;
				}
				else
				{
					result = (num << 24) + (num2 << 16) + (num3 << 8) + num4;
				}
			}
			catch (IOException cause)
			{
				throw new PngjInputException("error reading readInt4", cause);
			}
			return result;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000C2D0 File Offset: 0x0000A4D0
		public static int ReadInt1fromByte(byte[] b, int offset)
		{
			return (int)(b[offset] & byte.MaxValue);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x0000C2EC File Offset: 0x0000A4EC
		public static int ReadInt2fromBytes(byte[] b, int offset)
		{
			return (int)(b[offset] & byte.MaxValue) << 16 | (int)(b[offset + 1] & byte.MaxValue);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000C318 File Offset: 0x0000A518
		public static int ReadInt4fromBytes(byte[] b, int offset)
		{
			return (int)(b[offset] & byte.MaxValue) << 24 | (int)(b[offset + 1] & byte.MaxValue) << 16 | (int)(b[offset + 2] & byte.MaxValue) << 8 | (int)(b[offset + 3] & byte.MaxValue);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000C35F File Offset: 0x0000A55F
		public static void WriteInt2tobytes(int n, byte[] b, int offset)
		{
			b[offset] = (byte)(n >> 8 & 255);
			b[offset + 1] = (byte)(n & 255);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000C37C File Offset: 0x0000A57C
		public static void WriteInt4tobytes(int n, byte[] b, int offset)
		{
			b[offset] = (byte)(n >> 24 & 255);
			b[offset + 1] = (byte)(n >> 16 & 255);
			b[offset + 2] = (byte)(n >> 8 & 255);
			b[offset + 3] = (byte)(n & 255);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000C3BC File Offset: 0x0000A5BC
		public static void WriteInt4(Stream os, int n)
		{
			byte[] b = new byte[4];
			PngHelperInternal.WriteInt4tobytes(n, b, 0);
			PngHelperInternal.WriteBytes(os, b);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		public static void ReadBytes(Stream mask0, byte[] b, int offset, int len)
		{
			bool flag = len == 0;
			if (!flag)
			{
				try
				{
					int num = 0;
					int num2;
					for (;;)
					{
						bool flag2 = num >= len;
						if (flag2)
						{
							break;
						}
						num2 = mask0.Read(b, offset + num, len - num);
						bool flag3 = num2 < 1;
						if (flag3)
						{
							goto Block_5;
						}
						num += num2;
					}
					return;
					Block_5:
					throw new Exception("error reading, " + num2.ToString() + " !=" + len.ToString());
				}
				catch (IOException cause)
				{
					throw new PngjInputException("error reading", cause);
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000C47C File Offset: 0x0000A67C
		public static void SkipBytes(Stream ist, int len)
		{
			byte[] array = new byte[32768];
			int num = len;
			try
			{
				for (;;)
				{
					bool flag = num <= 0;
					if (flag)
					{
						break;
					}
					int num2 = ist.Read(array, 0, (num > array.Length) ? array.Length : num);
					bool flag2 = num2 < 0;
					if (flag2)
					{
						goto Block_5;
					}
					num -= num2;
				}
				return;
				Block_5:
				throw new PngjInputException("error reading (skipping) : EOF");
			}
			catch (IOException cause)
			{
				throw new PngjInputException("error reading (skipping)", cause);
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000C500 File Offset: 0x0000A700
		public static void WriteBytes(Stream os, byte[] b)
		{
			try
			{
				os.Write(b, 0, b.Length);
			}
			catch (IOException cause)
			{
				throw new PngjOutputException(cause);
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000C538 File Offset: 0x0000A738
		public static void WriteBytes(Stream os, byte[] b, int offset, int n)
		{
			try
			{
				os.Write(b, offset, n);
			}
			catch (IOException cause)
			{
				throw new PngjOutputException(cause);
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000C570 File Offset: 0x0000A770
		public static int ReadByte(Stream mask0)
		{
			int result;
			try
			{
				result = mask0.ReadByte();
			}
			catch (IOException cause)
			{
				throw new PngjOutputException(cause);
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000C5A4 File Offset: 0x0000A7A4
		public static void WriteByte(Stream os, byte b)
		{
			try
			{
				os.WriteByte(b);
			}
			catch (IOException cause)
			{
				throw new PngjOutputException(cause);
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000C5D8 File Offset: 0x0000A7D8
		public static int UnfilterRowPaeth(int r, int a, int b, int c)
		{
			return r + PngHelperInternal.FilterPaethPredictor(a, b, c) & 255;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000C5FC File Offset: 0x0000A7FC
		public static int FilterPaethPredictor(int a, int b, int c)
		{
			int num = a + b - c;
			int num2 = (num >= a) ? (num - a) : (a - num);
			int num3 = (num >= b) ? (num - b) : (b - num);
			int num4 = (num >= c) ? (num - c) : (c - num);
			bool flag = num2 <= num3 && num2 <= num4;
			int result;
			if (flag)
			{
				result = a;
			}
			else
			{
				bool flag2 = num3 <= num4;
				if (flag2)
				{
					result = b;
				}
				else
				{
					result = c;
				}
			}
			return result;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000C66B File Offset: 0x0000A86B
		public static void Logdebug(string msg)
		{
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000C66E File Offset: 0x0000A86E
		public static void InitCrcForTests(PngReader pngr)
		{
			pngr.InitCrctest();
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000C678 File Offset: 0x0000A878
		public static long GetCrctestVal(PngReader pngr)
		{
			return pngr.GetCrctestVal();
		}

		// Token: 0x040000F9 RID: 249
		[ThreadStatic]
		private static CRC32 crc32Engine = null;

		// Token: 0x040000FA RID: 250
		public static readonly byte[] PNG_ID_SIGNATURE = new byte[]
		{
			137,
			80,
			78,
			71,
			13,
			10,
			26,
			10
		};

		// Token: 0x040000FB RID: 251
		public static Encoding charsetLatin1 = Encoding.GetEncoding("ISO-8859-1");

		// Token: 0x040000FC RID: 252
		public static Encoding charsetUtf8 = Encoding.GetEncoding("UTF-8");

		// Token: 0x040000FD RID: 253
		public static bool DEBUG = false;
	}
}
