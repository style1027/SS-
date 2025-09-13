using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000024 RID: 36
	internal class PngDeinterlacer
	{
		// Token: 0x060001A4 RID: 420 RVA: 0x0000B968 File Offset: 0x00009B68
		internal PngDeinterlacer(ImageInfo iminfo)
		{
			this.imi = iminfo;
			this.pass = 0;
			bool packed = this.imi.Packed;
			if (packed)
			{
				this.packedValsPerPixel = 8 / this.imi.BitDepth;
				this.packedShift = this.imi.BitDepth;
				bool flag = this.imi.BitDepth == 1;
				if (flag)
				{
					this.packedMask = 128;
				}
				else
				{
					bool flag2 = this.imi.BitDepth == 2;
					if (flag2)
					{
						this.packedMask = 192;
					}
					else
					{
						this.packedMask = 240;
					}
				}
			}
			else
			{
				this.packedMask = (this.packedShift = (this.packedValsPerPixel = 1));
			}
			this.setPass(1);
			this.setRow(0);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000BA4C File Offset: 0x00009C4C
		internal void setRow(int n)
		{
			this.currRowSubimg = n;
			this.currRowReal = n * this.dY + this.oY;
			bool flag = this.currRowReal < 0 || this.currRowReal >= this.imi.Rows;
			if (flag)
			{
				throw new PngjExceptionInternal("bad row - this should not happen");
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000BAA8 File Offset: 0x00009CA8
		internal void setPass(int p)
		{
			bool flag = this.pass != p;
			if (flag)
			{
				this.pass = p;
				switch (this.pass)
				{
				case 1:
					this.dY = (this.dX = 8);
					this.oX = (this.oY = 0);
					break;
				case 2:
					this.dY = (this.dX = 8);
					this.oX = 4;
					this.oY = 0;
					break;
				case 3:
					this.dX = 4;
					this.dY = 8;
					this.oX = 0;
					this.oY = 4;
					break;
				case 4:
					this.dX = (this.dY = 4);
					this.oX = 2;
					this.oY = 0;
					break;
				case 5:
					this.dX = 2;
					this.dY = 4;
					this.oX = 0;
					this.oY = 2;
					break;
				case 6:
					this.dX = (this.dY = 2);
					this.oX = 1;
					this.oY = 0;
					break;
				case 7:
					this.dX = 1;
					this.dY = 2;
					this.oX = 0;
					this.oY = 1;
					break;
				default:
					throw new PngjExceptionInternal("bad interlace pass" + this.pass.ToString());
				}
				this.rows = (this.imi.Rows - this.oY) / this.dY + 1;
				bool flag2 = (this.rows - 1) * this.dY + this.oY >= this.imi.Rows;
				if (flag2)
				{
					this.rows--;
				}
				this.cols = (this.imi.Cols - this.oX) / this.dX + 1;
				bool flag3 = (this.cols - 1) * this.dX + this.oX >= this.imi.Cols;
				if (flag3)
				{
					this.cols--;
				}
				bool flag4 = this.cols == 0;
				if (flag4)
				{
					this.rows = 0;
				}
				this.dXsamples = this.dX * this.imi.Channels;
				this.oXsamples = this.oX * this.imi.Channels;
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000BD08 File Offset: 0x00009F08
		internal void deinterlaceInt(int[] src, int[] dst, bool readInPackedFormat)
		{
			bool flag = !this.imi.Packed || !readInPackedFormat;
			if (flag)
			{
				int num = 0;
				int num2 = this.oXsamples;
				while (num < this.cols * this.imi.Channels)
				{
					for (int i = 0; i < this.imi.Channels; i++)
					{
						dst[num2 + i] = src[num + i];
					}
					num += this.imi.Channels;
					num2 += this.dXsamples;
				}
			}
			else
			{
				this.deinterlaceIntPacked(src, dst);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0000BDA0 File Offset: 0x00009FA0
		private void deinterlaceIntPacked(int[] src, int[] dst)
		{
			int num2 = this.packedMask;
			int num3 = -1;
			int num4 = 0;
			int num5 = this.oX;
			while (num4 < this.cols)
			{
				int num6 = num4 / this.packedValsPerPixel;
				num3++;
				bool flag = num3 >= this.packedValsPerPixel;
				if (flag)
				{
					num3 = 0;
				}
				num2 >>= this.packedShift;
				bool flag2 = num3 == 0;
				if (flag2)
				{
					num2 = this.packedMask;
				}
				int num7 = num5 / this.packedValsPerPixel;
				int num8 = num5 % this.packedValsPerPixel;
				int num9 = src[num6] & num2;
				int num10 = num8 - num3;
				bool flag3 = num10 > 0;
				if (flag3)
				{
					num9 >>= num10 * this.packedShift;
				}
				else
				{
					bool flag4 = num10 < 0;
					if (flag4)
					{
						num9 <<= -num10 * this.packedShift;
					}
				}
				dst[num7] |= num9;
				num4++;
				num5 += this.dX;
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000BEA0 File Offset: 0x0000A0A0
		internal void deinterlaceByte(byte[] src, byte[] dst, bool readInPackedFormat)
		{
			bool flag = !this.imi.Packed || !readInPackedFormat;
			if (flag)
			{
				int num = 0;
				int num2 = this.oXsamples;
				while (num < this.cols * this.imi.Channels)
				{
					for (int i = 0; i < this.imi.Channels; i++)
					{
						dst[num2 + i] = src[num + i];
					}
					num += this.imi.Channels;
					num2 += this.dXsamples;
				}
			}
			else
			{
				this.deinterlacePackedByte(src, dst);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x0000BF38 File Offset: 0x0000A138
		private void deinterlacePackedByte(byte[] src, byte[] dst)
		{
			int num2 = this.packedMask;
			int num3 = -1;
			int num4 = 0;
			int num5 = this.oX;
			while (num4 < this.cols)
			{
				int num6 = num4 / this.packedValsPerPixel;
				num3++;
				bool flag = num3 >= this.packedValsPerPixel;
				if (flag)
				{
					num3 = 0;
				}
				num2 >>= this.packedShift;
				bool flag2 = num3 == 0;
				if (flag2)
				{
					num2 = this.packedMask;
				}
				int num7 = num5 / this.packedValsPerPixel;
				int num8 = num5 % this.packedValsPerPixel;
				int num9 = (int)src[num6] & num2;
				int num10 = num8 - num3;
				bool flag3 = num10 > 0;
				if (flag3)
				{
					num9 >>= num10 * this.packedShift;
				}
				else
				{
					bool flag4 = num10 < 0;
					if (flag4)
					{
						num9 <<= -num10 * this.packedShift;
					}
				}
				int num11 = num7;
				dst[num11] |= (byte)num9;
				num4++;
				num5 += this.dX;
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x0000C038 File Offset: 0x0000A238
		internal bool isAtLastRow()
		{
			bool flag = this.pass == 7;
			return flag && this.currRowSubimg == this.rows - 1;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000C06C File Offset: 0x0000A26C
		internal int getCurrRowSubimg()
		{
			return this.currRowSubimg;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000C084 File Offset: 0x0000A284
		internal int getCurrRowReal()
		{
			return this.currRowReal;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000C09C File Offset: 0x0000A29C
		internal int getPass()
		{
			return this.pass;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		internal int getRows()
		{
			return this.rows;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000C0CC File Offset: 0x0000A2CC
		internal int getCols()
		{
			return this.cols;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000C0E4 File Offset: 0x0000A2E4
		internal int getPixelsToRead()
		{
			return this.getCols();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000C0FC File Offset: 0x0000A2FC
		internal int[][] getImageInt()
		{
			return this.imageInt;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000C114 File Offset: 0x0000A314
		internal void setImageInt(int[][] imageInt)
		{
			this.imageInt = imageInt;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000C120 File Offset: 0x0000A320
		internal byte[][] getImageByte()
		{
			return this.imageByte;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000C138 File Offset: 0x0000A338
		internal void setImageByte(byte[][] imageByte)
		{
			this.imageByte = imageByte;
		}

		// Token: 0x040000E8 RID: 232
		private readonly ImageInfo imi;

		// Token: 0x040000E9 RID: 233
		private int pass;

		// Token: 0x040000EA RID: 234
		private int rows;

		// Token: 0x040000EB RID: 235
		private int cols;

		// Token: 0x040000EC RID: 236
		private int dY;

		// Token: 0x040000ED RID: 237
		private int dX;

		// Token: 0x040000EE RID: 238
		private int oY;

		// Token: 0x040000EF RID: 239
		private int oX;

		// Token: 0x040000F0 RID: 240
		private int oXsamples;

		// Token: 0x040000F1 RID: 241
		private int dXsamples;

		// Token: 0x040000F2 RID: 242
		private int currRowSubimg = -1;

		// Token: 0x040000F3 RID: 243
		private int currRowReal = -1;

		// Token: 0x040000F4 RID: 244
		private readonly int packedValsPerPixel;

		// Token: 0x040000F5 RID: 245
		private readonly int packedMask;

		// Token: 0x040000F6 RID: 246
		private readonly int packedShift;

		// Token: 0x040000F7 RID: 247
		private int[][] imageInt;

		// Token: 0x040000F8 RID: 248
		private byte[][] imageByte;
	}
}
