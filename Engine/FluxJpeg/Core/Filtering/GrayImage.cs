using System;

namespace FluxJpeg.Core.Filtering
{
	// Token: 0x02000075 RID: 117
	internal class GrayImage
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00017F44 File Offset: 0x00016144
		public int Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00017F4C File Offset: 0x0001614C
		public int Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x170000B5 RID: 181
		public float this[int x, int y]
		{
			get
			{
				return this.Scan0[y * this._width + x];
			}
			set
			{
				this.Scan0[y * this._width + x] = value;
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00017F8C File Offset: 0x0001618C
		public GrayImage(int width, int height)
		{
			this._width = width;
			this._height = height;
			this.Scan0 = new float[width * height];
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00017FB2 File Offset: 0x000161B2
		public GrayImage(byte[,] channel)
		{
			this.Convert(channel);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00017FC4 File Offset: 0x000161C4
		private void Convert(byte[,] channel)
		{
			this._width = channel.GetLength(0);
			this._height = channel.GetLength(1);
			this.Scan0 = new float[this._width * this._height];
			int num = 0;
			for (int i = 0; i < this._height; i++)
			{
				for (int j = 0; j < this._width; j++)
				{
					this.Scan0[num++] = (float)channel[j, i] / 255f;
				}
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00018054 File Offset: 0x00016254
		public byte[,] ToByteArray2D()
		{
			byte[,] array = new byte[this._width, this._height];
			int num = 0;
			for (int i = 0; i < this._height; i++)
			{
				for (int j = 0; j < this._width; j++)
				{
					array[j, i] = (byte)(this.Scan0[num++] * 255f);
				}
			}
			return array;
		}

		// Token: 0x04000296 RID: 662
		public float[] Scan0;

		// Token: 0x04000297 RID: 663
		private int _width;

		// Token: 0x04000298 RID: 664
		private int _height;
	}
}
