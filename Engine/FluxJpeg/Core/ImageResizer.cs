using System;
using System.Diagnostics;
using FluxJpeg.Core.Filtering;

namespace FluxJpeg.Core
{
	// Token: 0x02000065 RID: 101
	internal class ImageResizer
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000416 RID: 1046 RVA: 0x000164CC File Offset: 0x000146CC
		// (remove) Token: 0x06000417 RID: 1047 RVA: 0x00016504 File Offset: 0x00014704
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event EventHandler<ResizeProgressChangedEventArgs> ProgressChanged;

		// Token: 0x06000418 RID: 1048 RVA: 0x00016539 File Offset: 0x00014739
		public ImageResizer(Image input)
		{
			this._input = input;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00016558 File Offset: 0x00014758
		public static bool ResizeNeeded(Image image, int maxEdgeLength)
		{
			return ((image.Width > image.Height) ? ((double)maxEdgeLength / (double)image.Width) : ((double)maxEdgeLength / (double)image.Height)) < 1.0;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0001659C File Offset: 0x0001479C
		public Image ResizeToScale(int maxEdgeLength, ResamplingFilters technique)
		{
			double num = (this._input.Width <= this._input.Height) ? ((double)maxEdgeLength / (double)this._input.Height) : ((double)maxEdgeLength / (double)this._input.Width);
			bool flag = num >= 1.0;
			if (flag)
			{
				throw new ResizeNotNeededException();
			}
			return this.ResizeToScale(num, technique);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00016614 File Offset: 0x00014814
		public Image ResizeToScale(int maxWidth, int maxHeight, ResamplingFilters technique)
		{
			double num = (double)maxWidth / (double)this._input.Width;
			double num2 = (double)maxHeight / (double)this._input.Height;
			double num3 = (num >= num2) ? num2 : num;
			bool flag = num3 >= 1.0;
			if (flag)
			{
				throw new ResizeNotNeededException();
			}
			return this.ResizeToScale(num3, technique);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00016680 File Offset: 0x00014880
		public Image ResizeToScale(double scale, ResamplingFilters technique)
		{
			int height = (int)(scale * (double)this._input.Height);
			int width = (int)(scale * (double)this._input.Width);
			Filter resizeFilter = this.GetResizeFilter(technique);
			return this.PerformResize(resizeFilter, width, height);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x000166C4 File Offset: 0x000148C4
		private Image PerformResize(Filter resizeFilter, int width, int height)
		{
			return new Image(this._input.ColorModel, resizeFilter.Apply(this._input.Raster, width, height))
			{
				DensityX = this._input.DensityX,
				DensityY = this._input.DensityY
			};
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00016720 File Offset: 0x00014920
		private Filter GetResizeFilter(ResamplingFilters technique)
		{
			Filter filter;
			if (technique != ResamplingFilters.NearestNeighbor)
			{
				if (technique != ResamplingFilters.LowpassAntiAlias)
				{
					throw new NotSupportedException();
				}
				filter = new LowpassResize();
			}
			else
			{
				filter = new NNResize();
			}
			filter.ProgressChanged += this.ResizeProgressChanged;
			return filter;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0001676C File Offset: 0x0001496C
		public Image Resize(int width, int height, ResamplingFilters technique)
		{
			Filter resizeFilter = this.GetResizeFilter(technique);
			return this.PerformResize(resizeFilter, width, height);
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00016790 File Offset: 0x00014990
		private void ResizeProgressChanged(object sender, FilterProgressEventArgs e)
		{
			this.progress.Progress = e.Progress;
			bool flag = this.ProgressChanged != null;
			if (flag)
			{
				this.ProgressChanged(this, this.progress);
			}
		}

		// Token: 0x0400023C RID: 572
		private ResizeProgressChangedEventArgs progress = new ResizeProgressChangedEventArgs();

		// Token: 0x0400023D RID: 573
		private Image _input;
	}
}
