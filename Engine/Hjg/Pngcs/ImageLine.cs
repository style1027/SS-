using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000020 RID: 32
	internal class ImageLine
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000A587 File Offset: 0x00008787
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000A58F File Offset: 0x0000878F
		public ImageInfo ImgInfo { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000A598 File Offset: 0x00008798
		// (set) Token: 0x06000152 RID: 338 RVA: 0x0000A5A0 File Offset: 0x000087A0
		public int[] Scanline { get; private set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000A5A9 File Offset: 0x000087A9
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000A5B1 File Offset: 0x000087B1
		public byte[] ScanlineB { get; private set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000A5BA File Offset: 0x000087BA
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000A5C2 File Offset: 0x000087C2
		public int Rown { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000A5CB File Offset: 0x000087CB
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000A5D3 File Offset: 0x000087D3
		public int ElementsPerRow { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000A5DC File Offset: 0x000087DC
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000A5E4 File Offset: 0x000087E4
		public int maxSampleVal { get; private set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000A5ED File Offset: 0x000087ED
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000A5F5 File Offset: 0x000087F5
		public ImageLine.ESampleType SampleType { get; private set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000A5FE File Offset: 0x000087FE
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000A606 File Offset: 0x00008806
		public bool SamplesUnpacked { get; private set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000A60F File Offset: 0x0000880F
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000A617 File Offset: 0x00008817
		public FilterType FilterUsed { get; set; }

		// Token: 0x06000161 RID: 353 RVA: 0x0000A620 File Offset: 0x00008820
		public ImageLine(ImageInfo imgInfo) : this(imgInfo, ImageLine.ESampleType.INT, false)
		{
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000A62D File Offset: 0x0000882D
		public ImageLine(ImageInfo imgInfo, ImageLine.ESampleType stype) : this(imgInfo, stype, false)
		{
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000A63A File Offset: 0x0000883A
		public ImageLine(ImageInfo imgInfo, ImageLine.ESampleType stype, bool unpackedMode) : this(imgInfo, stype, unpackedMode, null, null)
		{
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000A64C File Offset: 0x0000884C
		internal ImageLine(ImageInfo imgInfo, ImageLine.ESampleType stype, bool unpackedMode, int[] sci, byte[] scb)
		{
			this.ImgInfo = imgInfo;
			this.channels = imgInfo.Channels;
			this.bitDepth = imgInfo.BitDepth;
			this.FilterUsed = FilterType.FILTER_UNKNOWN;
			this.SampleType = stype;
			this.SamplesUnpacked = (unpackedMode || !imgInfo.Packed);
			this.ElementsPerRow = (this.SamplesUnpacked ? imgInfo.SamplesPerRow : imgInfo.SamplesPerRowPacked);
			if (stype != ImageLine.ESampleType.INT)
			{
				if (stype != ImageLine.ESampleType.BYTE)
				{
					throw new PngjExceptionInternal("bad ImageLine initialization");
				}
				this.ScanlineB = ((scb != null) ? scb : new byte[this.ElementsPerRow]);
				this.Scanline = null;
				this.maxSampleVal = ((this.bitDepth == 16) ? 255 : ImageLine.GetMaskForPackedFormatsLs(this.bitDepth));
			}
			else
			{
				this.Scanline = ((sci != null) ? sci : new int[this.ElementsPerRow]);
				this.ScanlineB = null;
				this.maxSampleVal = ((this.bitDepth == 16) ? 65535 : ImageLine.GetMaskForPackedFormatsLs(this.bitDepth));
			}
			this.Rown = -1;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000A778 File Offset: 0x00008978
		internal static void unpackInplaceInt(ImageInfo iminfo, int[] src, int[] dst, bool Scale)
		{
			int num = iminfo.BitDepth;
			bool flag = num >= 8;
			if (!flag)
			{
				int maskForPackedFormatsLs = ImageLine.GetMaskForPackedFormatsLs(num);
				int num2 = 8 - num;
				int num3 = 8 * iminfo.SamplesPerRowPacked - num * iminfo.SamplesPerRow;
				bool flag2 = num3 != 8;
				int num4;
				int num5;
				if (flag2)
				{
					num4 = maskForPackedFormatsLs << num3;
					num5 = num3;
				}
				else
				{
					num4 = maskForPackedFormatsLs;
					num5 = 0;
				}
				int num6 = iminfo.SamplesPerRow - 1;
				int num7 = iminfo.SamplesPerRowPacked - 1;
				while (num6 >= 0)
				{
					int num8 = (src[num7] & num4) >> num5;
					if (Scale)
					{
						num8 <<= num2;
					}
					dst[num6] = num8;
					num4 <<= num;
					num5 += num;
					bool flag3 = num5 == 8;
					if (flag3)
					{
						num4 = maskForPackedFormatsLs;
						num5 = 0;
						num7--;
					}
					num6--;
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000A85C File Offset: 0x00008A5C
		internal static void packInplaceInt(ImageInfo iminfo, int[] src, int[] dst, bool scaled)
		{
			int num = iminfo.BitDepth;
			bool flag = num >= 8;
			if (!flag)
			{
				int maskForPackedFormatsLs = ImageLine.GetMaskForPackedFormatsLs(num);
				int num2 = 8 - num;
				int num3 = 8 - num;
				int num4 = 8 - num;
				int num5 = src[0];
				dst[0] = 0;
				if (scaled)
				{
					num5 >>= num2;
				}
				num5 = (num5 & maskForPackedFormatsLs) << num4;
				int num6 = 0;
				for (int i = 0; i < iminfo.SamplesPerRow; i++)
				{
					int num7 = src[i];
					if (scaled)
					{
						num7 >>= num2;
					}
					dst[num6] |= (num7 & maskForPackedFormatsLs) << num4;
					num4 -= num;
					bool flag2 = num4 < 0;
					if (flag2)
					{
						num4 = num3;
						num6++;
						dst[num6] = 0;
					}
				}
				dst[0] |= num5;
			}
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000A93C File Offset: 0x00008B3C
		internal static void unpackInplaceByte(ImageInfo iminfo, byte[] src, byte[] dst, bool scale)
		{
			int num = iminfo.BitDepth;
			bool flag = num >= 8;
			if (!flag)
			{
				int maskForPackedFormatsLs = ImageLine.GetMaskForPackedFormatsLs(num);
				int num2 = 8 - num;
				int num3 = 8 * iminfo.SamplesPerRowPacked - num * iminfo.SamplesPerRow;
				bool flag2 = num3 != 8;
				int num4;
				int num5;
				if (flag2)
				{
					num4 = maskForPackedFormatsLs << num3;
					num5 = num3;
				}
				else
				{
					num4 = maskForPackedFormatsLs;
					num5 = 0;
				}
				int num6 = iminfo.SamplesPerRow - 1;
				int num7 = iminfo.SamplesPerRowPacked - 1;
				while (num6 >= 0)
				{
					int num8 = ((int)src[num7] & num4) >> num5;
					if (scale)
					{
						num8 <<= num2;
					}
					dst[num6] = (byte)num8;
					num4 <<= num;
					num5 += num;
					bool flag3 = num5 == 8;
					if (flag3)
					{
						num4 = maskForPackedFormatsLs;
						num5 = 0;
						num7--;
					}
					num6--;
				}
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000AA24 File Offset: 0x00008C24
		internal static void packInplaceByte(ImageInfo iminfo, byte[] src, byte[] dst, bool scaled)
		{
			int num = iminfo.BitDepth;
			bool flag = num >= 8;
			if (!flag)
			{
				byte b = (byte)ImageLine.GetMaskForPackedFormatsLs(num);
				byte b2 = (byte)(8 - num);
				byte b3 = (byte)(8 - num);
				int num2 = 8 - num;
				byte b4 = src[0];
				dst[0] = 0;
				if (scaled)
				{
					b4 = (byte)(b4 >> (int)b2);
				}
				b4 = (byte)((b4 & b) << num2);
				int num3 = 0;
				for (int i = 0; i < iminfo.SamplesPerRow; i++)
				{
					byte b5 = src[i];
					if (scaled)
					{
						b5 = (byte)(b5 >> (int)b2);
					}
					int num4 = num3;
					dst[num4] |= (byte)((b5 & b) << num2);
					num2 -= num;
					bool flag2 = num2 < 0;
					if (flag2)
					{
						num2 = (int)b3;
						num3++;
						dst[num3] = 0;
					}
				}
				int num5 = 0;
				dst[num5] |= b4;
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000AB0C File Offset: 0x00008D0C
		internal void SetScanLine(int[] b)
		{
			Array.Copy(b, 0, this.Scanline, 0, this.Scanline.Length);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000AB28 File Offset: 0x00008D28
		internal int[] GetScanLineCopy(int[] b)
		{
			bool flag = b == null || b.Length < this.Scanline.Length;
			if (flag)
			{
				b = new int[this.Scanline.Length];
			}
			Array.Copy(this.Scanline, 0, b, 0, this.Scanline.Length);
			return b;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000AB7C File Offset: 0x00008D7C
		public ImageLine unpackToNewImageLine()
		{
			ImageLine imageLine = new ImageLine(this.ImgInfo, this.SampleType, true);
			bool flag = this.SampleType == ImageLine.ESampleType.INT;
			if (flag)
			{
				ImageLine.unpackInplaceInt(this.ImgInfo, this.Scanline, imageLine.Scanline, false);
			}
			else
			{
				ImageLine.unpackInplaceByte(this.ImgInfo, this.ScanlineB, imageLine.ScanlineB, false);
			}
			return imageLine;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000ABE8 File Offset: 0x00008DE8
		public ImageLine packToNewImageLine()
		{
			ImageLine imageLine = new ImageLine(this.ImgInfo, this.SampleType, false);
			bool flag = this.SampleType == ImageLine.ESampleType.INT;
			if (flag)
			{
				ImageLine.packInplaceInt(this.ImgInfo, this.Scanline, imageLine.Scanline, false);
			}
			else
			{
				ImageLine.packInplaceByte(this.ImgInfo, this.ScanlineB, imageLine.ScanlineB, false);
			}
			return imageLine;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000AC54 File Offset: 0x00008E54
		public int[] GetScanlineInt()
		{
			return this.Scanline;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000AC6C File Offset: 0x00008E6C
		public byte[] GetScanlineByte()
		{
			return this.ScanlineB;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000AC84 File Offset: 0x00008E84
		public bool IsInt()
		{
			return this.SampleType == ImageLine.ESampleType.INT;
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000ACA0 File Offset: 0x00008EA0
		public bool IsByte()
		{
			return this.SampleType == ImageLine.ESampleType.BYTE;
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000ACBC File Offset: 0x00008EBC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"row=",
				this.Rown.ToString(),
				" cols=",
				this.ImgInfo.Cols.ToString(),
				" bpc=",
				this.ImgInfo.BitDepth.ToString(),
				" size=",
				this.Scanline.Length.ToString()
			});
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000AD4C File Offset: 0x00008F4C
		internal static int GetMaskForPackedFormats(int bitDepth)
		{
			switch (bitDepth)
			{
			case 1:
				return 128;
			case 2:
				return 192;
			case 4:
				return 240;
			}
			return 255;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000AD9C File Offset: 0x00008F9C
		internal static int GetMaskForPackedFormatsLs(int bitDepth)
		{
			switch (bitDepth)
			{
			case 1:
				return 1;
			case 2:
				return 3;
			case 4:
				return 15;
			}
			return 255;
		}

		// Token: 0x040000D2 RID: 210
		internal readonly int channels;

		// Token: 0x040000D3 RID: 211
		internal readonly int bitDepth;

		// Token: 0x0200016A RID: 362
		public enum ESampleType
		{
			// Token: 0x04000671 RID: 1649
			INT,
			// Token: 0x04000672 RID: 1650
			BYTE
		}
	}
}
