using System;

namespace Hjg.Pngcs
{
	// Token: 0x02000022 RID: 34
	internal class ImageLines
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000B5AE File Offset: 0x000097AE
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000B5B6 File Offset: 0x000097B6
		public ImageInfo ImgInfo { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000B5BF File Offset: 0x000097BF
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000B5C7 File Offset: 0x000097C7
		public ImageLine.ESampleType sampleType { get; private set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000B5D0 File Offset: 0x000097D0
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000B5D8 File Offset: 0x000097D8
		public bool SamplesUnpacked { get; private set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000B5E1 File Offset: 0x000097E1
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000B5E9 File Offset: 0x000097E9
		public int RowOffset { get; private set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000B5F2 File Offset: 0x000097F2
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000B5FA File Offset: 0x000097FA
		public int Nrows { get; private set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000B603 File Offset: 0x00009803
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000B60B File Offset: 0x0000980B
		public int RowStep { get; private set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000B614 File Offset: 0x00009814
		// (set) Token: 0x06000199 RID: 409 RVA: 0x0000B61C File Offset: 0x0000981C
		public int[][] Scanlines { get; private set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000B625 File Offset: 0x00009825
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000B62D File Offset: 0x0000982D
		public byte[][] ScanlinesB { get; private set; }

		// Token: 0x0600019C RID: 412 RVA: 0x0000B638 File Offset: 0x00009838
		public ImageLines(ImageInfo ImgInfo, ImageLine.ESampleType sampleType, bool unpackedMode, int rowOffset, int nRows, int rowStep)
		{
			this.ImgInfo = ImgInfo;
			this.channels = ImgInfo.Channels;
			this.bitDepth = ImgInfo.BitDepth;
			this.sampleType = sampleType;
			this.SamplesUnpacked = (unpackedMode || !ImgInfo.Packed);
			this.RowOffset = rowOffset;
			this.Nrows = nRows;
			this.RowStep = rowStep;
			this.elementsPerRow = (unpackedMode ? ImgInfo.SamplesPerRow : ImgInfo.SamplesPerRowPacked);
			if (sampleType != ImageLine.ESampleType.INT)
			{
				if (sampleType != ImageLine.ESampleType.BYTE)
				{
					throw new PngjExceptionInternal("bad ImageLine initialization");
				}
				this.ScanlinesB = new byte[nRows][];
				for (int i = 0; i < nRows; i++)
				{
					this.ScanlinesB[i] = new byte[this.elementsPerRow];
				}
				this.Scanlines = null;
			}
			else
			{
				this.Scanlines = new int[nRows][];
				for (int j = 0; j < nRows; j++)
				{
					this.Scanlines[j] = new int[this.elementsPerRow];
				}
				this.ScanlinesB = null;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000B760 File Offset: 0x00009960
		public int ImageRowToMatrixRow(int imrow)
		{
			int num = (imrow - this.RowOffset) / this.RowStep;
			bool flag = num >= 0;
			int result;
			if (flag)
			{
				bool flag2 = num >= this.Nrows;
				if (flag2)
				{
					result = this.Nrows - 1;
				}
				else
				{
					result = num;
				}
			}
			else
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x0000B7B0 File Offset: 0x000099B0
		public int ImageRowToMatrixRowStrict(int imrow)
		{
			imrow -= this.RowOffset;
			int num = (imrow >= 0 && imrow % this.RowStep == 0) ? (imrow / this.RowStep) : -1;
			bool flag = num >= this.Nrows;
			int result;
			if (flag)
			{
				result = -1;
			}
			else
			{
				result = num;
			}
			return result;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000B7FC File Offset: 0x000099FC
		public int MatrixRowToImageRow(int mrow)
		{
			return mrow * this.RowStep + this.RowOffset;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000B820 File Offset: 0x00009A20
		public ImageLine GetImageLineAtMatrixRow(int mrow)
		{
			bool flag = mrow < 0 || mrow > this.Nrows;
			if (flag)
			{
				throw new PngjException("Bad row " + mrow.ToString() + ". Should be positive and less than " + this.Nrows.ToString());
			}
			ImageLine obj = (this.sampleType == ImageLine.ESampleType.INT) ? new ImageLine(this.ImgInfo, this.sampleType, this.SamplesUnpacked, this.Scanlines[mrow], null) : new ImageLine(this.ImgInfo, this.sampleType, this.SamplesUnpacked, null, this.ScanlinesB[mrow]);
			obj.Rown = this.MatrixRowToImageRow(mrow);
			return obj;
		}

		// Token: 0x040000DD RID: 221
		internal readonly int channels;

		// Token: 0x040000DE RID: 222
		internal readonly int bitDepth;

		// Token: 0x040000DF RID: 223
		internal readonly int elementsPerRow;
	}
}
