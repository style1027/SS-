using System;
using OpenTK.Graphics;

namespace OpenTK.Platform.Egl
{
	// Token: 0x02000071 RID: 113
	internal class EglWindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x00018A1C File Offset: 0x00016C1C
		public EglWindowInfo(IntPtr handle, IntPtr display) : this(handle, display, IntPtr.Zero)
		{
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00018A2C File Offset: 0x00016C2C
		public EglWindowInfo(IntPtr handle, IntPtr display, IntPtr surface)
		{
			this.Handle = handle;
			this.Surface = surface;
			if (display == IntPtr.Zero)
			{
				display = Egl.GetDisplay(IntPtr.Zero);
			}
			this.Display = display;
			int num;
			int num2;
			if (!Egl.Initialize(this.Display, out num, out num2))
			{
				throw new GraphicsContextException(string.Format("Failed to initialize EGL, error {0}.", Egl.GetError()));
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00018A98 File Offset: 0x00016C98
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00018AA0 File Offset: 0x00016CA0
		public IntPtr Handle
		{
			get
			{
				return this.handle;
			}
			set
			{
				this.handle = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00018AAC File Offset: 0x00016CAC
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00018AB4 File Offset: 0x00016CB4
		public IntPtr Display
		{
			get
			{
				return this.display;
			}
			private set
			{
				this.display = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00018AC0 File Offset: 0x00016CC0
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00018AC8 File Offset: 0x00016CC8
		public IntPtr Surface
		{
			get
			{
				return this.surface;
			}
			private set
			{
				this.surface = value;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00018AD4 File Offset: 0x00016CD4
		public void CreateWindowSurface(IntPtr config)
		{
			this.Surface = Egl.CreateWindowSurface(this.Display, config, this.Handle, IntPtr.Zero);
			if (this.Surface == IntPtr.Zero)
			{
				throw new GraphicsContextException(string.Format("[EGL] Failed to create window surface, error {0}.", Egl.GetError()));
			}
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00018B2C File Offset: 0x00016D2C
		public void DestroySurface()
		{
			if (this.Surface != IntPtr.Zero)
			{
				Egl.DestroySurface(this.Display, this.Surface);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x00018B54 File Offset: 0x00016D54
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x00018B64 File Offset: 0x00016D64
		private void Dispose(bool manual)
		{
			if (!this.disposed && manual)
			{
				this.DestroySurface();
				this.disposed = true;
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00018B80 File Offset: 0x00016D80
		~EglWindowInfo()
		{
			this.Dispose(false);
		}

		// Token: 0x040001D9 RID: 473
		private IntPtr handle;

		// Token: 0x040001DA RID: 474
		private IntPtr display;

		// Token: 0x040001DB RID: 475
		private IntPtr surface;

		// Token: 0x040001DC RID: 476
		private bool disposed;
	}
}
