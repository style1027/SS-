using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000D6 RID: 214
	internal sealed class WinWindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x06000919 RID: 2329 RVA: 0x0001E178 File Offset: 0x0001C378
		public WinWindowInfo()
		{
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x0001E180 File Offset: 0x0001C380
		public WinWindowInfo(IntPtr handle, WinWindowInfo parent)
		{
			this.handle = handle;
			this.parent = parent;
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001E198 File Offset: 0x0001C398
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0001E1A0 File Offset: 0x0001C3A0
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

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0001E1AC File Offset: 0x0001C3AC
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0001E1B4 File Offset: 0x0001C3B4
		public WinWindowInfo Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001E1C0 File Offset: 0x0001C3C0
		public IntPtr DeviceContext
		{
			get
			{
				if (this.dc == IntPtr.Zero)
				{
					this.dc = Functions.GetDC(this.Handle);
				}
				return this.dc;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001E1EC File Offset: 0x0001C3EC
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0001E1F4 File Offset: 0x0001C3F4
		public IntPtr WindowHandle
		{
			get
			{
				return this.Handle;
			}
			set
			{
				this.Handle = value;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0001E200 File Offset: 0x0001C400
		public override string ToString()
		{
			return string.Format("Windows.WindowInfo: Handle {0}, Parent ({1})", this.Handle, (this.Parent != null) ? this.Parent.ToString() : "null");
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0001E234 File Offset: 0x0001C434
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.GetType() != obj.GetType())
			{
				return false;
			}
			WinWindowInfo winWindowInfo = (WinWindowInfo)obj;
			return winWindowInfo != null && this.handle.Equals(winWindowInfo.handle);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0001E280 File Offset: 0x0001C480
		public override int GetHashCode()
		{
			return this.handle.GetHashCode();
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0001E294 File Offset: 0x0001C494
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0001E2A4 File Offset: 0x0001C4A4
		private void Dispose(bool manual)
		{
			if (!this.disposed)
			{
				if (this.dc != IntPtr.Zero)
				{
					Functions.ReleaseDC(this.handle, this.dc);
				}
				if (manual && this.parent != null)
				{
					this.parent.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0001E2FC File Offset: 0x0001C4FC
		~WinWindowInfo()
		{
			this.Dispose(false);
		}

		// Token: 0x0400073F RID: 1855
		private IntPtr handle;

		// Token: 0x04000740 RID: 1856
		private IntPtr dc;

		// Token: 0x04000741 RID: 1857
		private WinWindowInfo parent;

		// Token: 0x04000742 RID: 1858
		private bool disposed;
	}
}
