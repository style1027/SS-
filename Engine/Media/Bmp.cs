using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Engine.Media
{
	// Token: 0x020000FB RID: 251
	public static class Bmp
	{
		// Token: 0x060009C0 RID: 2496 RVA: 0x00030398 File Offset: 0x0002E598
		public static bool IsBmpStream(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			long position = stream.Position;
			int num = stream.ReadByte();
			int num2 = stream.ReadByte();
			stream.Position = position;
			bool flag2 = num == 66;
			return flag2 && num2 == 77;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x000303F4 File Offset: 0x0002E5F4
		public static Bmp.BmpInfo GetInfo(Stream stream)
		{
			Bmp.BitmapHeader bitmapHeader = Bmp.ReadHeader(stream);
			Bmp.BmpInfo result = default(Bmp.BmpInfo);
			result.Width = bitmapHeader.Width;
			result.Height = bitmapHeader.Height;
			bool flag = bitmapHeader.BitCount == 32;
			if (flag)
			{
				result.Format = Bmp.Format.RGBA8;
			}
			else
			{
				bool flag2 = bitmapHeader.BitCount != 24;
				if (flag2)
				{
					throw new InvalidOperationException("Unsupported BMP pixel format.");
				}
				result.Format = Bmp.Format.RGB8;
			}
			return result;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00030474 File Offset: 0x0002E674
		public static Image Load(Stream stream)
		{
			Bmp.BitmapHeader bitmapHeader = Bmp.ReadHeader(stream);
			Image image = new Image(bitmapHeader.Width, MathUtils.Abs(bitmapHeader.Height));
			bool flag = bitmapHeader.BitCount == 32;
			if (flag)
			{
				byte[] array = new byte[4 * image.Width];
				for (int i = 0; i < image.Height; i++)
				{
					bool flag2 = stream.Read(array, 0, array.Length) != array.Length;
					if (flag2)
					{
						throw new InvalidOperationException("BMP data truncated.");
					}
					int num = (bitmapHeader.Height < 0) ? (image.Width * (image.Height - i - 1)) : (image.Width * i);
					int j = 0;
					int num2 = 0;
					while (j < image.Width)
					{
						byte b = array[num2++];
						byte g = array[num2++];
						byte r = array[num2++];
						byte a = array[num2++];
						image.Pixels[num++] = new Color(r, g, b, a);
						j++;
					}
				}
			}
			else
			{
				bool flag3 = bitmapHeader.BitCount != 24;
				if (flag3)
				{
					throw new InvalidOperationException("Unsupported BMP pixel format.");
				}
				byte[] array2 = new byte[(3 * image.Width + 3) / 4 * 4];
				for (int k = 0; k < image.Height; k++)
				{
					bool flag4 = stream.Read(array2, 0, array2.Length) != array2.Length;
					if (flag4)
					{
						throw new InvalidOperationException("BMP data truncated.");
					}
					int num3 = (bitmapHeader.Height < 0) ? (image.Width * (image.Height - k - 1)) : (image.Width * k);
					int l = 0;
					int num4 = 0;
					while (l < image.Width)
					{
						byte b2 = array2[num4++];
						byte g2 = array2[num4++];
						byte r2 = array2[num4++];
						image.Pixels[num3++] = new Color(r2, g2, b2);
						l++;
					}
				}
			}
			return image;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000306B4 File Offset: 0x0002E8B4
		public static void Save(Image image, Stream stream, Bmp.Format format)
		{
			Bmp.BitmapHeader structure = default(Bmp.BitmapHeader);
			structure.Type1 = 66;
			structure.Type2 = 77;
			structure.Reserved1 = 0;
			structure.Reserved2 = 0;
			structure.OffBits = 54;
			structure.Size2 = 40;
			structure.Width = image.Width;
			structure.Height = -image.Height;
			structure.Planes = 1;
			structure.Compression = 0;
			structure.SizeImage = 0;
			structure.XPelsPerMeter = 3780;
			structure.YPelsPerMeter = 3780;
			structure.ClrUsed = 0;
			structure.ClrImportant = 0;
			bool flag = format == Bmp.Format.RGBA8;
			if (flag)
			{
				structure.Size = 54 + 4 * image.Width * image.Height;
				structure.BitCount = 32;
			}
			else
			{
				structure.Size = 54 + (3 * image.Width + 3) / 4 * 4 * image.Height;
				structure.BitCount = 24;
			}
			byte[] array = Utilities.StructureToArray<Bmp.BitmapHeader>(structure);
			stream.Write(array, 0, array.Length);
			bool flag2 = format == Bmp.Format.RGBA8;
			if (flag2)
			{
				byte[] array2 = new byte[4 * image.Width];
				for (int i = 0; i < image.Height; i++)
				{
					int num = image.Width * i;
					int j = 0;
					int num2 = 0;
					while (j < image.Width)
					{
						Color color = image.Pixels[num++];
						array2[num2++] = color.B;
						array2[num2++] = color.G;
						array2[num2++] = color.R;
						array2[num2++] = color.A;
						j++;
					}
					stream.Write(array2, 0, array2.Length);
				}
			}
			else
			{
				byte[] array3 = new byte[(3 * image.Width + 3) / 4 * 4];
				for (int k = 0; k < image.Height; k++)
				{
					int num3 = image.Width * k;
					int l = 0;
					int num4 = 0;
					while (l < image.Width)
					{
						Color color2 = image.Pixels[num3++];
						array3[num4++] = color2.B;
						array3[num4++] = color2.G;
						array3[num4++] = color2.R;
						l++;
					}
					stream.Write(array3, 0, array3.Length);
				}
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0003094C File Offset: 0x0002EB4C
		private static Bmp.BitmapHeader ReadHeader(Stream stream)
		{
			bool flag = stream == null;
			if (flag)
			{
				throw new ArgumentNullException("stream");
			}
			bool flag2 = !BitConverter.IsLittleEndian;
			if (flag2)
			{
				throw new InvalidOperationException("Unsupported system endianness.");
			}
			byte[] array = new byte[54];
			bool flag3 = stream.Read(array, 0, array.Length) != array.Length;
			if (flag3)
			{
				throw new InvalidOperationException("Invalid BMP header.");
			}
			Bmp.BitmapHeader result = Utilities.ArrayToStructure<Bmp.BitmapHeader>(array);
			bool flag4 = result.Type1 != 66 || result.Type2 != 77;
			if (flag4)
			{
				throw new InvalidOperationException("Invalid BMP header.");
			}
			bool flag5 = result.Compression != 0;
			if (flag5)
			{
				throw new InvalidOperationException("Unsupported BMP compression.");
			}
			return result;
		}

		// Token: 0x02000194 RID: 404
		public enum Format
		{
			// Token: 0x040006D1 RID: 1745
			RGBA8,
			// Token: 0x040006D2 RID: 1746
			RGB8
		}

		// Token: 0x02000195 RID: 405
		public struct BmpInfo
		{
			// Token: 0x040006D3 RID: 1747
			public int Width;

			// Token: 0x040006D4 RID: 1748
			public int Height;

			// Token: 0x040006D5 RID: 1749
			public Bmp.Format Format;
		}

		// Token: 0x02000196 RID: 406
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct BitmapHeader
		{
			// Token: 0x040006D6 RID: 1750
			public byte Type1;

			// Token: 0x040006D7 RID: 1751
			public byte Type2;

			// Token: 0x040006D8 RID: 1752
			public int Size;

			// Token: 0x040006D9 RID: 1753
			public short Reserved1;

			// Token: 0x040006DA RID: 1754
			public short Reserved2;

			// Token: 0x040006DB RID: 1755
			public int OffBits;

			// Token: 0x040006DC RID: 1756
			public int Size2;

			// Token: 0x040006DD RID: 1757
			public int Width;

			// Token: 0x040006DE RID: 1758
			public int Height;

			// Token: 0x040006DF RID: 1759
			public short Planes;

			// Token: 0x040006E0 RID: 1760
			public short BitCount;

			// Token: 0x040006E1 RID: 1761
			public int Compression;

			// Token: 0x040006E2 RID: 1762
			public int SizeImage;

			// Token: 0x040006E3 RID: 1763
			public int XPelsPerMeter;

			// Token: 0x040006E4 RID: 1764
			public int YPelsPerMeter;

			// Token: 0x040006E5 RID: 1765
			public int ClrUsed;

			// Token: 0x040006E6 RID: 1766
			public int ClrImportant;
		}
	}
}
