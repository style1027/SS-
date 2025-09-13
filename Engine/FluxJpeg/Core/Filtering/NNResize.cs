using System;

namespace FluxJpeg.Core.Filtering
{
	// Token: 0x02000077 RID: 119
	internal class NNResize : Filter
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x0001817C File Offset: 0x0001637C
		protected override void ApplyFilter()
		{
			int length = this._sourceData[0].GetLength(0);
			int length2 = this._sourceData[0].GetLength(1);
			double num = (double)length / (double)this._newWidth;
			double num2 = (double)length2 / (double)this._newHeight;
			double num3 = 0.5 * num;
			double num4 = 0.5 * num2;
			for (int i = 0; i < this._newHeight; i++)
			{
				int num5 = (int)num4;
				num3 = 0.0;
				base.UpdateProgress((double)i / (double)this._newHeight);
				for (int j = 0; j < this._newWidth; j++)
				{
					int num6 = (int)num3;
					this._destinationData[0][j, i] = this._sourceData[0][num6, num5];
					bool color = this._color;
					if (color)
					{
						this._destinationData[1][j, i] = this._sourceData[1][num6, num5];
						this._destinationData[2][j, i] = this._sourceData[2][num6, num5];
					}
					num3 += num;
				}
				num4 += num2;
			}
		}
	}
}
