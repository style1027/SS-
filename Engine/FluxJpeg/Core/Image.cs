using System;

namespace FluxJpeg.Core
{
	// Token: 0x02000064 RID: 100
	internal class Image
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x0001619E File Offset: 0x0001439E
		public byte[][,] Raster
		{
			get
			{
				return this._raster;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000161A6 File Offset: 0x000143A6
		public ColorModel ColorModel
		{
			get
			{
				return this._cm;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000161AE File Offset: 0x000143AE
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x000161B6 File Offset: 0x000143B6
		public double DensityX { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000161BF File Offset: 0x000143BF
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x000161C7 File Offset: 0x000143C7
		public double DensityY { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000161D0 File Offset: 0x000143D0
		public int ComponentCount
		{
			get
			{
				return this._raster.Length;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000161DA File Offset: 0x000143DA
		public int Width
		{
			get
			{
				return this.width;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x000161E2 File Offset: 0x000143E2
		public int Height
		{
			get
			{
				return this.height;
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000161EC File Offset: 0x000143EC
		public Image ChangeColorSpace(ColorSpace cs)
		{
			bool flag = this._cm.colorspace == cs;
			Image result;
			if (flag)
			{
				result = this;
			}
			else
			{
				bool flag2 = this._cm.colorspace == ColorSpace.RGB && cs == ColorSpace.YCbCr;
				if (flag2)
				{
					for (int i = 0; i < this.width; i++)
					{
						for (int j = 0; j < this.height; j++)
						{
							YCbCr.fromRGB(ref this._raster[0][i, j], ref this._raster[1][i, j], ref this._raster[2][i, j]);
						}
					}
					this._cm.colorspace = ColorSpace.YCbCr;
				}
				else
				{
					bool flag3 = this._cm.colorspace == ColorSpace.YCbCr && cs == ColorSpace.RGB;
					if (flag3)
					{
						for (int k = 0; k < this.width; k++)
						{
							for (int l = 0; l < this.height; l++)
							{
								YCbCr.toRGB(ref this._raster[0][k, l], ref this._raster[1][k, l], ref this._raster[2][k, l]);
							}
						}
						this._cm.colorspace = ColorSpace.RGB;
					}
					else
					{
						bool flag4 = this._cm.colorspace == ColorSpace.Gray && cs == ColorSpace.YCbCr;
						if (flag4)
						{
							byte[,] array = new byte[this.width, this.height];
							byte[,] array2 = new byte[this.width, this.height];
							for (int m = 0; m < this.width; m++)
							{
								for (int n = 0; n < this.height; n++)
								{
									array[m, n] = 128;
									array2[m, n] = 128;
								}
							}
							this._raster = new byte[][,]
							{
								this._raster[0],
								array,
								array2
							};
							this._cm.colorspace = ColorSpace.YCbCr;
						}
						else
						{
							bool flag5 = this._cm.colorspace != ColorSpace.Gray || cs != ColorSpace.RGB;
							if (flag5)
							{
								throw new Exception("Colorspace conversion not supported.");
							}
							this.ChangeColorSpace(ColorSpace.YCbCr);
							this.ChangeColorSpace(ColorSpace.RGB);
						}
					}
				}
				result = this;
			}
			return result;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0001645E File Offset: 0x0001465E
		public Image(ColorModel cm, byte[][,] raster)
		{
			this.width = raster[0].GetLength(0);
			this.height = raster[0].GetLength(1);
			this._cm = cm;
			this._raster = raster;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00016494 File Offset: 0x00014694
		public static byte[][,] CreateRaster(int width, int height, int bands)
		{
			byte[][,] array = new byte[bands][,];
			for (int i = 0; i < bands; i++)
			{
				array[i] = new byte[width, height];
			}
			return array;
		}

		// Token: 0x04000236 RID: 566
		private ColorModel _cm;

		// Token: 0x04000237 RID: 567
		private byte[][,] _raster;

		// Token: 0x04000238 RID: 568
		private int width;

		// Token: 0x04000239 RID: 569
		private int height;

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x06000D19 RID: 3353
		private delegate void ConvertColor(ref byte c1, ref byte c2, ref byte c3);
	}
}
