using System;

namespace FluxJpeg.Core.Filtering
{
	// Token: 0x02000072 RID: 114
	internal class Convolution
	{
		// Token: 0x0600044C RID: 1100 RVA: 0x0001738C File Offset: 0x0001558C
		public GrayImage GaussianConv(GrayImage data, double std)
		{
			float[] filter = this.GaussianFilter(std);
			return this.Conv2DSeparable(data, filter);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000173B0 File Offset: 0x000155B0
		public float[] GaussianFilter(double std)
		{
			double num = std * std;
			int num2 = (int)Math.Ceiling(Math.Sqrt(-1.0 * num * Math.Log(0.009999999776482582)));
			float[] array = new float[num2];
			double num3 = -1.0;
			for (int i = 0; i < num2; i++)
			{
				double num4 = Math.Exp(-0.5 * (double)(i * i) / num);
				array[i] = (float)num4;
				num3 += 2.0 * num4;
			}
			for (int j = 0; j < num2; j++)
			{
				array[j] /= (float)num3;
			}
			return array;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00017470 File Offset: 0x00015670
		public GrayImage Conv2DSeparable(GrayImage data, float[] filter)
		{
			GrayImage data2 = this.Filter1DSymmetric(data, filter, true);
			return this.Filter1DSymmetric(data2, filter, true);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00017498 File Offset: 0x00015698
		public GrayImage Filter1DSymmetric(GrayImage data, float[] filter, bool transpose)
		{
			GrayImage result = transpose ? new GrayImage(data.Height, data.Width) : new GrayImage(data.Width, data.Height);
			Convolution.FilterJob filterJob2 = new Convolution.FilterJob
			{
				filter = filter,
				data = data,
				destPtr = 0,
				result = result,
				start = 0,
				end = data.Height
			};
			if (transpose)
			{
				this.FilterPartSymmetricT(filterJob2);
			}
			else
			{
				this.FilterPartSymmetric(filterJob2);
			}
			return result;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0001753C File Offset: 0x0001573C
		private void FilterPartSymmetricT(object filterJob)
		{
			Convolution.FilterJob filterJob2 = (Convolution.FilterJob)filterJob;
			GrayImage data = filterJob2.data;
			float[] scan = data.Scan0;
			float[] filter = filterJob2.filter;
			GrayImage result = filterJob2.result;
			int num = filter.Length - 1;
			for (int i = filterJob2.start; i < filterJob2.end; i++)
			{
				int num2 = i * data.Width;
				for (int j = 0; j < num; j++)
				{
					float num3 = scan[num2] * filter[0];
					for (int k = 1; k < j + 1; k++)
					{
						num3 += (scan[num2 + k] + scan[num2 - k]) * filter[k];
					}
					for (int l = j + 1; l < filter.Length; l++)
					{
						num3 += (scan[num2 + l] + scan[num2 + l]) * filter[l];
					}
					result[i, j] = num3;
					num2++;
				}
				for (int m = num; m < data.Width - num; m++)
				{
					float num4 = scan[num2] * filter[0];
					for (int n = 1; n < filter.Length; n++)
					{
						num4 += (scan[num2 + n] + scan[num2 - n]) * filter[n];
					}
					result[i, m] = num4;
					num2++;
				}
				for (int num5 = data.Width - num; num5 < data.Width; num5++)
				{
					float num6 = scan[num2] * filter[0];
					for (int num7 = 1; num7 < data.Width - num5; num7++)
					{
						num6 += (scan[num2 + num7] + scan[num2 - num7]) * filter[num7];
					}
					for (int num8 = data.Width - num5; num8 < filter.Length; num8++)
					{
						num6 += (scan[num2 - num8] + scan[num2 - num8]) * filter[num8];
					}
					result[i, num5] = num6;
					num2++;
				}
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00017780 File Offset: 0x00015980
		private void FilterPartSymmetric(object filterJob)
		{
			Convolution.FilterJob filterJob2 = (Convolution.FilterJob)filterJob;
			GrayImage data = filterJob2.data;
			float[] scan = data.Scan0;
			float[] filter = filterJob2.filter;
			float[] scan2 = filterJob2.result.Scan0;
			int num = filter.Length - 1;
			int destPtr = filterJob2.destPtr;
			for (int i = filterJob2.start; i < filterJob2.end; i++)
			{
				int num2 = i * data.Width;
				for (int j = 0; j < num; j++)
				{
					float num3 = scan[num2] * filter[0];
					for (int k = 1; k < j + 1; k++)
					{
						num3 += (scan[num2 + k] + scan[num2 - k]) * filter[k];
					}
					for (int l = j + 1; l < filter.Length; l++)
					{
						num3 += (scan[num2 + l] + scan[num2 + l]) * filter[l];
					}
					scan2[destPtr++] = num3;
					num2++;
				}
				for (int m = num; m < data.Width - num; m++)
				{
					float num4 = scan[num2] * filter[0];
					for (int n = 1; n < filter.Length; n++)
					{
						num4 += (scan[num2 + n] + scan[num2 - n]) * filter[n];
					}
					scan2[destPtr++] = num4;
					num2++;
				}
				for (int num5 = data.Width - num; num5 < data.Width; num5++)
				{
					float num6 = scan[num2] * filter[0];
					for (int num7 = 0; num7 < data.Width - num5; num7++)
					{
						num6 += (scan[num2 + num7] + scan[num2 - num7]) * filter[num7];
					}
					for (int num8 = data.Width - num5; num8 < filter.Length; num8++)
					{
						num6 += (scan[num2 + num8] + scan[num2 - num8]) * filter[num8];
					}
					scan2[destPtr++] = num6;
					num2++;
				}
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000179CC File Offset: 0x00015BCC
		public GrayImage Conv2DSymmetric(GrayImage data, GrayImage opLR)
		{
			int num = opLR.Width - 1;
			int num2 = opLR.Height - 1;
			GrayImage grayImage = new GrayImage(data.Width + 2 * num, data.Height + 2 * num2);
			int num3 = 0;
			for (int i = 0; i < data.Height; i++)
			{
				int num4 = (i + num2) * (data.Width + 2 * num) + num;
				for (int j = 0; j < data.Width; j++)
				{
					grayImage.Scan0[num4 + j] = data.Scan0[num3];
					num3++;
				}
			}
			return this.Conv2DSymm(grayImage, opLR);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00017A7C File Offset: 0x00015C7C
		private GrayImage Conv2DSymm(GrayImage data, GrayImage opLR)
		{
			bool flag = opLR.Width % 2 != 0 || opLR.Height % 2 != 0;
			if (flag)
			{
				throw new ArgumentException("Operator must have an even number of rows and columns.");
			}
			int num = opLR.Width - 1;
			int num2 = opLR.Height - 1;
			GrayImage grayImage = new GrayImage(data.Width - 2 * num, data.Height - 2 * num2);
			for (int i = num2; i < data.Height - num2; i++)
			{
				for (int j = num; j < data.Width - num; j++)
				{
					float num3 = data[j, i] * opLR.Scan0[0];
					for (int k = 1; k < opLR.Height; k++)
					{
						num3 += (data[j, i + k] + data[j, i - k]) * opLR[0, k];
					}
					for (int l = 1; l < opLR.Width; l++)
					{
						num3 += (data[j + l, i] + data[j - l, i]) * opLR[l, 0];
					}
					int num4 = 1;
					for (int m = 1; m < opLR.Height; m++)
					{
						int num5 = (i + m) * data.Width + j;
						int num6 = (i - m) * data.Width + j;
						for (int n = 1; n < opLR.Width; n++)
						{
							num3 += (data.Scan0[num5 + n] + data.Scan0[num6 + n] + data.Scan0[num5 - n] + data.Scan0[num6 - n]) * opLR.Scan0[num4];
							num4++;
						}
						num4++;
					}
					grayImage[j - num, i - num2] = num3;
				}
			}
			return grayImage;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00017C98 File Offset: 0x00015E98
		public GrayImage Conv2D(GrayImage data, GrayImage op)
		{
			GrayImage grayImage = new GrayImage(data.Width, data.Height);
			bool flag = op.Width % 2 == 0 || op.Height % 2 == 0;
			if (flag)
			{
				throw new ArgumentException("Operator must have an odd number of rows and columns.");
			}
			int num = op.Width / 2;
			int num2 = op.Height / 2;
			for (int i = 0; i < data.Height; i++)
			{
				for (int j = 0; j < data.Width; j++)
				{
					float num3 = 0f;
					float num4 = 0f;
					for (int k = 0; k < op.Height; k++)
					{
						int num5 = i - num2 + k;
						bool flag2 = num5 < 0 || num5 >= data.Height;
						if (!flag2)
						{
							for (int l = 0; l < op.Width; l++)
							{
								int num6 = j - num + l;
								bool flag3 = num6 >= 0 && num6 < data.Width;
								if (flag3)
								{
									float num7 = op[l, k];
									num4 += Math.Abs(num7);
									num3 += data[num6, num5] * num7;
								}
							}
						}
					}
					grayImage[j, i] = num3 / num4;
				}
			}
			return grayImage;
		}

		// Token: 0x0400028D RID: 653
		public static readonly Convolution Instance = new Convolution();

		// Token: 0x02000170 RID: 368
		private struct FilterJob
		{
			// Token: 0x04000688 RID: 1672
			public float[] filter;

			// Token: 0x04000689 RID: 1673
			public int start;

			// Token: 0x0400068A RID: 1674
			public int end;

			// Token: 0x0400068B RID: 1675
			public GrayImage data;

			// Token: 0x0400068C RID: 1676
			public GrayImage result;

			// Token: 0x0400068D RID: 1677
			public int destPtr;
		}
	}
}
