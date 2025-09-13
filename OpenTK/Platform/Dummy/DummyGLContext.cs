using System;
using System.Runtime.InteropServices;
using System.Threading;
using OpenTK.Graphics;
using OpenTK.Graphics.ES11;
using OpenTK.Graphics.ES20;
using OpenTK.Graphics.ES30;
using OpenTK.Graphics.OpenGL;
using OpenTK.Graphics.OpenGL4;

namespace OpenTK.Platform.Dummy
{
	// Token: 0x0200006B RID: 107
	internal sealed class DummyGLContext : DesktopGraphicsContext
	{
		// Token: 0x06000709 RID: 1801 RVA: 0x00018274 File Offset: 0x00016474
		public DummyGLContext()
		{
			this.Handle = new ContextHandle(new IntPtr(Interlocked.Increment(ref DummyGLContext.handle_count)));
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00018298 File Offset: 0x00016498
		public DummyGLContext(ContextHandle handle, GraphicsContext.GetAddressDelegate loader) : this()
		{
			if (handle != ContextHandle.Zero)
			{
				this.Handle = handle;
			}
			this.Loader = loader;
			this.Mode = new GraphicsMode(new IntPtr?(new IntPtr(2)), 32, 16, 0, 0, 0, 2, false);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x000182F0 File Offset: 0x000164F0
		public override void SwapBuffers()
		{
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000182F4 File Offset: 0x000164F4
		public override void MakeCurrent(IWindowInfo info)
		{
			Thread currentThread = Thread.CurrentThread;
			if (this.current_thread != null && currentThread != this.current_thread)
			{
				throw new GraphicsContextException("Cannot make context current on two threads at the same time");
			}
			if (info != null)
			{
				this.current_thread = Thread.CurrentThread;
				return;
			}
			this.current_thread = null;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001833C File Offset: 0x0001653C
		public override bool IsCurrent
		{
			get
			{
				return this.current_thread != null && this.current_thread == Thread.CurrentThread;
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00018358 File Offset: 0x00016558
		public override IntPtr GetAddress(IntPtr function)
		{
			string function2 = Marshal.PtrToStringAnsi(function);
			return this.Loader(function2);
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00018378 File Offset: 0x00016578
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00018380 File Offset: 0x00016580
		public override int SwapInterval
		{
			get
			{
				return this.swap_interval;
			}
			set
			{
				this.swap_interval = value;
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001838C File Offset: 0x0001658C
		public override void Update(IWindowInfo window)
		{
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00018390 File Offset: 0x00016590
		public override void LoadAll()
		{
			new OpenTK.Graphics.OpenGL.GL().LoadEntryPoints();
			new OpenTK.Graphics.OpenGL4.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES11.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES20.GL().LoadEntryPoints();
			new OpenTK.Graphics.ES30.GL().LoadEntryPoints();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000183C4 File Offset: 0x000165C4
		protected override void Dispose(bool disposing)
		{
			base.IsDisposed = true;
		}

		// Token: 0x040001CC RID: 460
		private readonly GraphicsContext.GetAddressDelegate Loader;

		// Token: 0x040001CD RID: 461
		private int swap_interval;

		// Token: 0x040001CE RID: 462
		private static int handle_count;

		// Token: 0x040001CF RID: 463
		private Thread current_thread;
	}
}
