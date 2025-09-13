using System;
using System.IO;
using System.Runtime.InteropServices;
using Engine.Media;

namespace Engine.Graphics
{
	// Token: 0x0200013E RID: 318
	public sealed class RenderTarget2D : Texture2D
	{
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0003C38B File Offset: 0x0003A58B
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x0003C393 File Offset: 0x0003A593
		public DepthFormat DepthFormat { get; private set; }

		// Token: 0x06000BDB RID: 3035 RVA: 0x0003C39C File Offset: 0x0003A59C
		public RenderTarget2D(int width, int height, int mipLevelsCount, ColorFormat colorFormat, DepthFormat depthFormat) : base(width, height, mipLevelsCount, colorFormat)
		{
			try
			{
				this.InitializeRenderTarget2D(width, height, mipLevelsCount, colorFormat, depthFormat);
				this.AllocateRenderTarget();
			}
			catch
			{
				this.Dispose();
				throw;
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0003C3EC File Offset: 0x0003A5EC
		public override void Dispose()
		{
			base.Dispose();
			this.DeleteRenderTarget();
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0003C400 File Offset: 0x0003A600
		public void GetData<T>(T[] target, int targetStartIndex, Rectangle sourceRectangle) where T : struct
		{
			this.VerifyParametersGetData<T>(target, targetStartIndex, sourceRectangle);
			GCHandle gCHandle = GCHandle.Alloc(target, GCHandleType.Pinned);
			try
			{
				GLWrapper.BindFramebuffer(this.m_frameBuffer);
			}
			finally
			{
				gCHandle.Free();
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0003C44C File Offset: 0x0003A64C
		public void GenerateMipMaps()
		{
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0003C44F File Offset: 0x0003A64F
		public override void HandleDeviceLost()
		{
			this.DeleteRenderTarget();
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0003C459 File Offset: 0x0003A659
		public override void HandleDeviceReset()
		{
			this.AllocateRenderTarget();
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0003C463 File Offset: 0x0003A663
		private void AllocateRenderTarget()
		{
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0003C468 File Offset: 0x0003A668
		private void DeleteRenderTarget()
		{
			bool flag = this.m_depthBuffer != 0;
			if (flag)
			{
				this.m_depthBuffer = 0;
			}
			bool flag2 = this.m_frameBuffer != 0;
			if (flag2)
			{
				GLWrapper.DeleteFramebuffer(this.m_frameBuffer);
				this.m_frameBuffer = 0;
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0003C4B0 File Offset: 0x0003A6B0
		public static void Save(RenderTarget2D renderTarget, Stream stream, ImageFileFormat format, bool saveAlpha)
		{
			bool flag = renderTarget.ColorFormat > ColorFormat.Rgba8888;
			if (flag)
			{
				throw new InvalidOperationException("Unsupported color format.");
			}
			Image image = new Image(renderTarget.Width, renderTarget.Height);
			renderTarget.GetData<Color>(image.Pixels, 0, new Rectangle(0, 0, renderTarget.Width, renderTarget.Height));
			Image.Save(image, stream, format, saveAlpha);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0003C514 File Offset: 0x0003A714
		public override int GetGpuMemoryUsage()
		{
			return base.GetGpuMemoryUsage() + this.DepthFormat.GetSize() * base.Width * base.Height;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0003C546 File Offset: 0x0003A746
		private void InitializeRenderTarget2D(int width, int height, int mipLevelsCount, ColorFormat colorFormat, DepthFormat depthFormat)
		{
			this.DepthFormat = depthFormat;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0003C554 File Offset: 0x0003A754
		private void VerifyParametersGetData<T>(T[] target, int targetStartIndex, Rectangle sourceRectangle) where T : struct
		{
			base.VerifyNotDisposed();
			int size = base.ColorFormat.GetSize();
			int num = Utilities.SizeOf<T>();
			bool flag = target == null;
			if (flag)
			{
				throw new ArgumentNullException("target");
			}
			bool flag2 = num > size;
			if (flag2)
			{
				throw new ArgumentNullException("Target array element size is larger than pixel size.");
			}
			bool flag3 = size % num != 0;
			if (flag3)
			{
				throw new ArgumentNullException("Pixel size is not an integer multiple of target array element size.");
			}
			bool flag4 = sourceRectangle.Left < 0 || sourceRectangle.Width <= 0 || sourceRectangle.Top < 0 || sourceRectangle.Height <= 0 || sourceRectangle.Left + sourceRectangle.Width > base.Width || sourceRectangle.Top + sourceRectangle.Height > base.Height;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("sourceRectangle");
			}
			bool flag5 = targetStartIndex < 0 || targetStartIndex >= target.Length;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("targetStartIndex");
			}
			bool flag6 = (target.Length - targetStartIndex) * num < sourceRectangle.Width * sourceRectangle.Height * size;
			if (flag6)
			{
				throw new InvalidOperationException("Not enough space in target array.");
			}
		}

		// Token: 0x0400055B RID: 1371
		internal int m_frameBuffer;

		// Token: 0x0400055C RID: 1372
		internal int m_depthBuffer;
	}
}
