using System;
using Hjg.Pngcs.Chunks;

namespace Hjg.Pngcs
{
	// Token: 0x02000021 RID: 33
	internal class ImageLineHelper
	{
		// Token: 0x06000174 RID: 372 RVA: 0x0000ADE0 File Offset: 0x00008FE0
		public static int[] Palette2rgb(ImageLine line, PngChunkPLTE pal, PngChunkTRNS trns, int[] buf)
		{
			bool flag = trns != null;
			int num = flag ? 4 : 3;
			int num2 = line.ImgInfo.Cols * num;
			bool flag3 = buf == null || buf.Length < num2;
			if (flag3)
			{
				buf = new int[num2];
			}
			bool flag4 = !line.SamplesUnpacked;
			if (flag4)
			{
				line = line.unpackToNewImageLine();
			}
			bool flag2 = line.SampleType == ImageLine.ESampleType.BYTE;
			int num3 = (trns != null) ? trns.GetPalletteAlpha().Length : 0;
			for (int i = 0; i < line.ImgInfo.Cols; i++)
			{
				int num4 = flag2 ? ((int)(line.ScanlineB[i] & byte.MaxValue)) : line.Scanline[i];
				pal.GetEntryRgb(num4, buf, i * num);
				bool flag5 = flag;
				if (flag5)
				{
					int num5 = buf[i * num + 3] = ((num4 < num3) ? trns.GetPalletteAlpha()[num4] : 255);
				}
			}
			return buf;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000AEDC File Offset: 0x000090DC
		public static int[] Palette2rgb(ImageLine line, PngChunkPLTE pal, int[] buf)
		{
			return ImageLineHelper.Palette2rgb(line, pal, null, buf);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000AEF8 File Offset: 0x000090F8
		public static int ToARGB8(int r, int g, int b)
		{
			return -16777216 | r << 16 | g << 8 | b;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000AF1C File Offset: 0x0000911C
		public static int ToARGB8(int r, int g, int b, int a)
		{
			return a << 24 | r << 16 | g << 8 | b;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000AF40 File Offset: 0x00009140
		public static int ToARGB8(int[] buff, int offset, bool alpha)
		{
			bool flag = !alpha;
			int result;
			if (flag)
			{
				result = ImageLineHelper.ToARGB8(buff[offset++], buff[offset++], buff[offset++], buff[offset]);
			}
			else
			{
				result = ImageLineHelper.ToARGB8(buff[offset++], buff[offset++], buff[offset]);
			}
			return result;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000AF98 File Offset: 0x00009198
		public static int ToARGB8(byte[] buff, int offset, bool alpha)
		{
			bool flag = !alpha;
			int result;
			if (flag)
			{
				result = ImageLineHelper.ToARGB8((int)buff[offset++], (int)buff[offset++], (int)buff[offset++], (int)buff[offset]);
			}
			else
			{
				result = ImageLineHelper.ToARGB8((int)buff[offset++], (int)buff[offset++], (int)buff[offset]);
			}
			return result;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000AFF0 File Offset: 0x000091F0
		public static void FromARGB8(int val, int[] buff, int offset, bool alpha)
		{
			buff[offset++] = (val >> 16 & 255);
			buff[offset++] = (val >> 8 & 255);
			buff[offset] = (val & 255);
			if (alpha)
			{
				buff[offset + 1] = (val >> 24 & 255);
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000B044 File Offset: 0x00009244
		public static void FromARGB8(int val, byte[] buff, int offset, bool alpha)
		{
			buff[offset++] = (byte)(val >> 16 & 255);
			buff[offset++] = (byte)(val >> 8 & 255);
			buff[offset] = (byte)(val & 255);
			if (alpha)
			{
				buff[offset + 1] = (byte)(val >> 24 & 255);
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000B09C File Offset: 0x0000929C
		public static int GetPixelToARGB8(ImageLine line, int column)
		{
			bool flag = line.IsInt();
			int result;
			if (flag)
			{
				result = ImageLineHelper.ToARGB8(line.Scanline, column * line.channels, line.ImgInfo.Alpha);
			}
			else
			{
				result = ImageLineHelper.ToARGB8(line.ScanlineB, column * line.channels, line.ImgInfo.Alpha);
			}
			return result;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000B0F8 File Offset: 0x000092F8
		public static void SetPixelFromARGB8(ImageLine line, int column, int argb)
		{
			bool flag = line.IsInt();
			if (flag)
			{
				ImageLineHelper.FromARGB8(argb, line.Scanline, column * line.channels, line.ImgInfo.Alpha);
			}
			else
			{
				ImageLineHelper.FromARGB8(argb, line.ScanlineB, column * line.channels, line.ImgInfo.Alpha);
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000B158 File Offset: 0x00009358
		public static void SetPixel(ImageLine line, int col, int r, int g, int b, int a)
		{
			int num = col * line.channels;
			bool flag = line.IsInt();
			if (flag)
			{
				line.Scanline[num++] = r;
				line.Scanline[num++] = g;
				line.Scanline[num] = b;
				bool alpha = line.ImgInfo.Alpha;
				if (alpha)
				{
					line.Scanline[num + 1] = a;
				}
			}
			else
			{
				line.ScanlineB[num++] = (byte)r;
				line.ScanlineB[num++] = (byte)g;
				line.ScanlineB[num] = (byte)b;
				bool alpha2 = line.ImgInfo.Alpha;
				if (alpha2)
				{
					line.ScanlineB[num + 1] = (byte)a;
				}
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000B205 File Offset: 0x00009405
		public static void SetPixel(ImageLine line, int col, int r, int g, int b)
		{
			ImageLineHelper.SetPixel(line, col, r, g, b, line.maxSampleVal);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000B21C File Offset: 0x0000941C
		public static double ReadDouble(ImageLine line, int pos)
		{
			bool flag = line.IsInt();
			double result;
			if (flag)
			{
				result = (double)line.Scanline[pos] / ((double)line.maxSampleVal + 0.9);
			}
			else
			{
				result = (double)line.ScanlineB[pos] / ((double)line.maxSampleVal + 0.9);
			}
			return result;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000B274 File Offset: 0x00009474
		public static void WriteDouble(ImageLine line, double d, int pos)
		{
			bool flag = line.IsInt();
			if (flag)
			{
				line.Scanline[pos] = (int)(d * ((double)line.maxSampleVal + 0.99));
			}
			else
			{
				line.ScanlineB[pos] = (byte)(d * ((double)line.maxSampleVal + 0.99));
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000B2CC File Offset: 0x000094CC
		public static int Interpol(int a, int b, int c, int d, double dx, double dy)
		{
			double num = (double)a * (1.0 - dx) + (double)b * dx;
			double num2 = (double)c * (1.0 - dx) + (double)d * dx;
			return (int)(num * (1.0 - dy) + num2 * dy + 0.5);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000B328 File Offset: 0x00009528
		public static int ClampTo_0_255(int i)
		{
			bool flag = i <= 255;
			int result;
			if (flag)
			{
				bool flag2 = i >= 0;
				if (flag2)
				{
					result = i;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = 255;
			}
			return result;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0000B364 File Offset: 0x00009564
		public static double ClampDouble(double i)
		{
			bool flag = i >= 0.0;
			double result;
			if (flag)
			{
				bool flag2 = i < 1.0;
				if (flag2)
				{
					result = i;
				}
				else
				{
					result = 0.999999;
				}
			}
			else
			{
				result = 0.0;
			}
			return result;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000B3B4 File Offset: 0x000095B4
		public static int ClampTo_0_65535(int i)
		{
			bool flag = i <= 65535;
			int result;
			if (flag)
			{
				bool flag2 = i >= 0;
				if (flag2)
				{
					result = i;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = 65535;
			}
			return result;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0000B3F0 File Offset: 0x000095F0
		public static int ClampTo_128_127(int x)
		{
			bool flag = x <= 127;
			int result;
			if (flag)
			{
				bool flag2 = x >= -128;
				if (flag2)
				{
					result = x;
				}
				else
				{
					result = -128;
				}
			}
			else
			{
				result = 127;
			}
			return result;
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0000B428 File Offset: 0x00009628
		public static int[] Unpack(ImageInfo imgInfo, int[] src, int[] dst, bool scale)
		{
			int samplesPerRow = imgInfo.SamplesPerRow;
			int samplesPerRowPacked = imgInfo.SamplesPerRowPacked;
			bool flag = dst == null || dst.Length < samplesPerRow;
			if (flag)
			{
				dst = new int[samplesPerRow];
			}
			bool packed = imgInfo.Packed;
			if (packed)
			{
				ImageLine.unpackInplaceInt(imgInfo, src, dst, scale);
			}
			else
			{
				Array.Copy(src, 0, dst, 0, samplesPerRowPacked);
			}
			return dst;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000B48C File Offset: 0x0000968C
		public static byte[] Unpack(ImageInfo imgInfo, byte[] src, byte[] dst, bool scale)
		{
			int samplesPerRow = imgInfo.SamplesPerRow;
			int samplesPerRowPacked = imgInfo.SamplesPerRowPacked;
			bool flag = dst == null || dst.Length < samplesPerRow;
			if (flag)
			{
				dst = new byte[samplesPerRow];
			}
			bool packed = imgInfo.Packed;
			if (packed)
			{
				ImageLine.unpackInplaceByte(imgInfo, src, dst, scale);
			}
			else
			{
				Array.Copy(src, 0, dst, 0, samplesPerRowPacked);
			}
			return dst;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000B4F0 File Offset: 0x000096F0
		public static int[] Pack(ImageInfo imgInfo, int[] src, int[] dst, bool scale)
		{
			int samplesPerRowPacked = imgInfo.SamplesPerRowPacked;
			bool flag = dst == null || dst.Length < samplesPerRowPacked;
			if (flag)
			{
				dst = new int[samplesPerRowPacked];
			}
			bool packed = imgInfo.Packed;
			if (packed)
			{
				ImageLine.packInplaceInt(imgInfo, src, dst, scale);
			}
			else
			{
				Array.Copy(src, 0, dst, 0, samplesPerRowPacked);
			}
			return dst;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000B54C File Offset: 0x0000974C
		public static byte[] Pack(ImageInfo imgInfo, byte[] src, byte[] dst, bool scale)
		{
			int samplesPerRowPacked = imgInfo.SamplesPerRowPacked;
			bool flag = dst == null || dst.Length < samplesPerRowPacked;
			if (flag)
			{
				dst = new byte[samplesPerRowPacked];
			}
			bool packed = imgInfo.Packed;
			if (packed)
			{
				ImageLine.packInplaceByte(imgInfo, src, dst, scale);
			}
			else
			{
				Array.Copy(src, 0, dst, 0, samplesPerRowPacked);
			}
			return dst;
		}
	}
}
