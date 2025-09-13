using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200001F RID: 31
	internal class ImageInfo
	{
		// Token: 0x0600014A RID: 330 RVA: 0x0000A049 File Offset: 0x00008249
		public ImageInfo(int cols, int rows, int bitdepth, bool alpha) : this(cols, rows, bitdepth, alpha, false, false)
		{
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000A05C File Offset: 0x0000825C
		public ImageInfo(int cols, int rows, int bitdepth, bool alpha, bool grayscale, bool palette)
		{
			this.Cols = cols;
			this.Rows = rows;
			this.Alpha = alpha;
			this.Indexed = palette;
			this.Greyscale = grayscale;
			bool flag = this.Greyscale && palette;
			if (flag)
			{
				throw new PngjException("palette and greyscale are exclusive");
			}
			this.Channels = ((!grayscale && !palette) ? (alpha ? 4 : 3) : ((!alpha) ? 1 : 2));
			this.BitDepth = bitdepth;
			this.Packed = (bitdepth < 8);
			this.BitspPixel = this.Channels * this.BitDepth;
			this.BytesPixel = (this.BitspPixel + 7) / 8;
			this.BytesPerRow = (this.BitspPixel * cols + 7) / 8;
			this.SamplesPerRow = this.Channels * this.Cols;
			this.SamplesPerRowPacked = (this.Packed ? this.BytesPerRow : this.SamplesPerRow);
			int bitDepth = this.BitDepth;
			int num = bitDepth;
			if (num <= 4)
			{
				if (num - 1 <= 1 || num == 4)
				{
					bool flag2 = !this.Indexed && !this.Greyscale;
					if (flag2)
					{
						throw new PngjException("only indexed or grayscale can have bitdepth=" + this.BitDepth.ToString());
					}
					goto IL_183;
				}
			}
			else
			{
				if (num == 8)
				{
					goto IL_183;
				}
				if (num == 16)
				{
					bool indexed = this.Indexed;
					if (indexed)
					{
						throw new PngjException("indexed can't have bitdepth=" + this.BitDepth.ToString());
					}
					goto IL_183;
				}
			}
			throw new PngjException("invalid bitdepth=" + this.BitDepth.ToString());
			IL_183:
			bool flag3 = cols < 1 || cols > 400000;
			if (flag3)
			{
				throw new PngjException("invalid cols=" + cols.ToString() + " ???");
			}
			bool flag4 = rows < 1 || rows > 400000;
			if (flag4)
			{
				throw new PngjException("invalid rows=" + rows.ToString() + " ???");
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000A250 File Offset: 0x00008450
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"ImageInfo [cols=",
				this.Cols.ToString(),
				", rows=",
				this.Rows.ToString(),
				", bitDepth=",
				this.BitDepth.ToString(),
				", channels=",
				this.Channels.ToString(),
				", bitspPixel=",
				this.BitspPixel.ToString(),
				", bytesPixel=",
				this.BytesPixel.ToString(),
				", bytesPerRow=",
				this.BytesPerRow.ToString(),
				", samplesPerRow=",
				this.SamplesPerRow.ToString(),
				", samplesPerRowP=",
				this.SamplesPerRowPacked.ToString(),
				", alpha=",
				this.Alpha.ToString(),
				", greyscale=",
				this.Greyscale.ToString(),
				", indexed=",
				this.Indexed.ToString(),
				", packed=",
				this.Packed.ToString(),
				"]"
			});
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0000A3D0 File Offset: 0x000085D0
		public override int GetHashCode()
		{
			int num = 1;
			num = 31 * num + (this.Alpha ? 1231 : 1237);
			num = 31 * num + this.BitDepth;
			num = 31 * num + this.Channels;
			num = 31 * num + this.Cols;
			num = 31 * num + (this.Greyscale ? 1231 : 1237);
			num = 31 * num + (this.Indexed ? 1231 : 1237);
			return 31 * num + this.Rows;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000A464 File Offset: 0x00008664
		public override bool Equals(object obj)
		{
			bool flag = this == obj;
			bool result;
			if (flag)
			{
				result = true;
			}
			else
			{
				bool flag2 = obj == null;
				if (flag2)
				{
					result = false;
				}
				else
				{
					bool flag3 = base.GetType() != obj.GetType();
					if (flag3)
					{
						result = false;
					}
					else
					{
						ImageInfo imageInfo = (ImageInfo)obj;
						bool flag4 = this.Alpha != imageInfo.Alpha;
						if (flag4)
						{
							result = false;
						}
						else
						{
							bool flag5 = this.BitDepth != imageInfo.BitDepth;
							if (flag5)
							{
								result = false;
							}
							else
							{
								bool flag6 = this.Channels != imageInfo.Channels;
								if (flag6)
								{
									result = false;
								}
								else
								{
									bool flag7 = this.Cols != imageInfo.Cols;
									if (flag7)
									{
										result = false;
									}
									else
									{
										bool flag8 = this.Greyscale != imageInfo.Greyscale;
										if (flag8)
										{
											result = false;
										}
										else
										{
											bool flag9 = this.Indexed != imageInfo.Indexed;
											if (flag9)
											{
												result = false;
											}
											else
											{
												bool flag10 = this.Rows != imageInfo.Rows;
												result = !flag10;
											}
										}
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x040000C4 RID: 196
		private const int MAX_COLS_ROWS_VAL = 400000;

		// Token: 0x040000C5 RID: 197
		public readonly int Cols;

		// Token: 0x040000C6 RID: 198
		public readonly int Rows;

		// Token: 0x040000C7 RID: 199
		public readonly int BitDepth;

		// Token: 0x040000C8 RID: 200
		public readonly int Channels;

		// Token: 0x040000C9 RID: 201
		public readonly int BitspPixel;

		// Token: 0x040000CA RID: 202
		public readonly int BytesPixel;

		// Token: 0x040000CB RID: 203
		public readonly int BytesPerRow;

		// Token: 0x040000CC RID: 204
		public readonly int SamplesPerRow;

		// Token: 0x040000CD RID: 205
		public readonly int SamplesPerRowPacked;

		// Token: 0x040000CE RID: 206
		public readonly bool Alpha;

		// Token: 0x040000CF RID: 207
		public readonly bool Greyscale;

		// Token: 0x040000D0 RID: 208
		public readonly bool Indexed;

		// Token: 0x040000D1 RID: 209
		public readonly bool Packed;
	}
}
