using System;
using System.Diagnostics;

namespace FluxJpeg.Core.Filtering
{
	// Token: 0x02000073 RID: 115
	internal abstract class Filter
	{
		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000457 RID: 1111 RVA: 0x00017E28 File Offset: 0x00016028
		// (remove) Token: 0x06000458 RID: 1112 RVA: 0x00017E60 File Offset: 0x00016060
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<FilterProgressEventArgs> ProgressChanged;

		// Token: 0x06000459 RID: 1113 RVA: 0x00017E98 File Offset: 0x00016098
		protected void UpdateProgress(double progress)
		{
			this.progressArgs.Progress = progress;
			bool flag = this.ProgressChanged != null;
			if (flag)
			{
				this.ProgressChanged(this, this.progressArgs);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00017ED4 File Offset: 0x000160D4
		public byte[][,] Apply(byte[][,] imageData, int newWidth, int newHeight)
		{
			this._newHeight = newHeight;
			this._newWidth = newWidth;
			this._color = (imageData.Length != 1);
			this._destinationData = Image.CreateRaster(newWidth, newHeight, imageData.Length);
			this._sourceData = imageData;
			this.ApplyFilter();
			return this._destinationData;
		}

		// Token: 0x0600045B RID: 1115
		protected abstract void ApplyFilter();

		// Token: 0x0400028E RID: 654
		protected int _newWidth;

		// Token: 0x0400028F RID: 655
		protected int _newHeight;

		// Token: 0x04000290 RID: 656
		protected byte[][,] _sourceData;

		// Token: 0x04000291 RID: 657
		protected byte[][,] _destinationData;

		// Token: 0x04000292 RID: 658
		protected bool _color;

		// Token: 0x04000293 RID: 659
		private FilterProgressEventArgs progressArgs = new FilterProgressEventArgs();
	}
}
