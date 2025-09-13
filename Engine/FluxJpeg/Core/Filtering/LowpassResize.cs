using System;

namespace FluxJpeg.Core.Filtering
{
	// Token: 0x02000076 RID: 118
	internal class LowpassResize : Filter
	{
		// Token: 0x06000466 RID: 1126 RVA: 0x000180CC File Offset: 0x000162CC
		protected override void ApplyFilter()
		{
			int length = this._sourceData[0].GetLength(0);
			int num = this._sourceData.Length;
			double std = (double)(length / this._newWidth) * 0.5;
			for (int i = 0; i < num; i++)
			{
				GrayImage data = new GrayImage(this._sourceData[i]);
				data = Convolution.Instance.GaussianConv(data, std);
				this._sourceData[i] = data.ToByteArray2D();
			}
			NNResize nNResize = new NNResize();
			this._destinationData = nNResize.Apply(this._sourceData, this._newWidth, this._newHeight);
		}
	}
}
