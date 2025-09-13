using System;

namespace Hjg.Pngcs
{
	// Token: 0x0200001E RID: 30
	internal class FilterWriteStrategy
	{
		// Token: 0x06000143 RID: 323 RVA: 0x00009D20 File Offset: 0x00007F20
		internal FilterWriteStrategy(ImageInfo imgInfo, FilterType configuredType)
		{
			this.imgInfo = imgInfo;
			this.configuredType = configuredType;
			bool flag = configuredType < FilterType.FILTER_NONE;
			if (flag)
			{
				bool flag2 = (imgInfo.Rows < 8 && imgInfo.Cols < 8) || imgInfo.Indexed || imgInfo.BitDepth < 8;
				if (flag2)
				{
					this.currentType = FilterType.FILTER_NONE;
				}
				else
				{
					this.currentType = FilterType.FILTER_PAETH;
				}
			}
			else
			{
				this.currentType = configuredType;
			}
			bool flag3 = configuredType == FilterType.FILTER_AGGRESSIVE;
			if (flag3)
			{
				this.discoverEachLines = FilterWriteStrategy.COMPUTE_STATS_EVERY_N_LINES;
			}
			bool flag4 = configuredType == FilterType.FILTER_VERYAGGRESSIVE;
			if (flag4)
			{
				this.discoverEachLines = 1;
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00009E10 File Offset: 0x00008010
		internal bool shouldTestAll(int rown)
		{
			bool flag = this.discoverEachLines > 0 && this.lastRowTested + this.discoverEachLines <= rown;
			bool result;
			if (flag)
			{
				this.currentType = FilterType.FILTER_UNKNOWN;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00009E53 File Offset: 0x00008053
		internal void setPreference(double none, double sub, double up, double ave, double paeth)
		{
			this.preference = new double[]
			{
				none,
				sub,
				up,
				ave,
				paeth
			};
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00009E78 File Offset: 0x00008078
		internal bool computesStatistics()
		{
			return this.discoverEachLines > 0;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009E94 File Offset: 0x00008094
		internal void fillResultsForFilter(int rown, FilterType type, double sum, int[] histo, bool tentative)
		{
			this.lastRowTested = rown;
			this.lastSums[(int)type] = sum;
			bool flag = histo == null;
			if (!flag)
			{
				double num = (rown == 0) ? 0.0 : 0.3;
				double num2 = 1.0 - num;
				double num3 = 0.0;
				for (int i = 0; i < 256; i++)
				{
					double num4 = (double)histo[i] / (double)this.imgInfo.Cols;
					num4 = this.histogram1[i] * num + num4 * num2;
					if (tentative)
					{
						num3 += ((num4 > 1E-08) ? (num4 * Math.Log(num4)) : 0.0);
					}
					else
					{
						this.histogram1[i] = num4;
					}
				}
				this.lastEntropies[(int)type] = 0.0 - num3;
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00009F84 File Offset: 0x00008184
		internal FilterType gimmeFilterType(int rown, bool useEntropy)
		{
			bool flag = this.currentType == FilterType.FILTER_UNKNOWN;
			if (flag)
			{
				bool flag2 = rown == 0;
				if (flag2)
				{
					this.currentType = FilterType.FILTER_SUB;
				}
				else
				{
					double num = double.MaxValue;
					for (int i = 0; i < 5; i++)
					{
						double num2 = useEntropy ? this.lastEntropies[i] : this.lastSums[i];
						num2 /= this.preference[i];
						bool flag3 = num2 <= num;
						if (flag3)
						{
							num = num2;
							this.currentType = (FilterType)i;
						}
					}
				}
			}
			bool flag4 = this.configuredType == FilterType.FILTER_CYCLIC;
			if (flag4)
			{
				this.currentType = (this.currentType + 1) % (FilterType)5;
			}
			return this.currentType;
		}

		// Token: 0x040000BA RID: 186
		private static readonly int COMPUTE_STATS_EVERY_N_LINES = 8;

		// Token: 0x040000BB RID: 187
		private readonly ImageInfo imgInfo;

		// Token: 0x040000BC RID: 188
		private readonly FilterType configuredType;

		// Token: 0x040000BD RID: 189
		private FilterType currentType;

		// Token: 0x040000BE RID: 190
		private int lastRowTested = -1000000;

		// Token: 0x040000BF RID: 191
		private double[] lastSums = new double[5];

		// Token: 0x040000C0 RID: 192
		private double[] lastEntropies = new double[5];

		// Token: 0x040000C1 RID: 193
		private double[] preference = new double[]
		{
			1.1,
			1.1,
			1.1,
			1.1,
			1.2
		};

		// Token: 0x040000C2 RID: 194
		private int discoverEachLines = -1;

		// Token: 0x040000C3 RID: 195
		private double[] histogram1 = new double[256];
	}
}
