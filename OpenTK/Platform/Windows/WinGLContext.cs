using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using OpenTK.Graphics;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000D7 RID: 215
	internal sealed class WinGLContext : DesktopGraphicsContext
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x0001E32C File Offset: 0x0001C52C
		public WinGLContext(GraphicsMode format, WinWindowInfo window, IGraphicsContext sharedContext, int major, int minor, GraphicsContextFlags flags)
		{
			lock (WinGLContext.LoadLock)
			{
				if (window == null)
				{
					throw new ArgumentNullException("window", "Must point to a valid window.");
				}
				if (window.Handle == IntPtr.Zero)
				{
					throw new ArgumentException("window", "Must be a valid window.");
				}
				IntPtr currentContext = Wgl.GetCurrentContext();
				INativeWindow nativeWindow = null;
				WinGLContext.TemporaryContext temporaryContext = null;
				try
				{
					if (currentContext == IntPtr.Zero)
					{
						nativeWindow = new NativeWindow();
						temporaryContext = new WinGLContext.TemporaryContext(nativeWindow);
						currentContext = Wgl.GetCurrentContext();
						if (currentContext != IntPtr.Zero && currentContext == temporaryContext.Context.Handle)
						{
							new Wgl().LoadEntryPoints();
						}
					}
					this.ModeSelector = new WinGraphicsMode(window.DeviceContext);
					this.Mode = WinGLContext.SetGraphicsModePFD(this.ModeSelector, format, window);
					if (Wgl.SupportsFunction("wglCreateContextAttribsARB"))
					{
						try
						{
							List<int> list = new List<int>();
							list.Add(8337);
							list.Add(major);
							list.Add(8338);
							list.Add(minor);
							if (flags != GraphicsContextFlags.Default)
							{
								list.Add(8340);
								list.Add((int)WinGLContext.GetARBContextFlags(flags));
								list.Add(37158);
								list.Add((int)WinGLContext.GetARBContextProfile(flags));
							}
							list.Add(0);
							list.Add(0);
							this.Handle = new ContextHandle(Wgl.Arb.CreateContextAttribs(window.DeviceContext, (sharedContext != null) ? (sharedContext as IGraphicsContextInternal).Context.Handle : IntPtr.Zero, list.ToArray()));
							this.Handle == ContextHandle.Zero;
						}
						catch (Exception)
						{
						}
					}
					if (this.Handle == ContextHandle.Zero)
					{
						this.Handle = new ContextHandle(Wgl.CreateContext(window.DeviceContext));
						if (this.Handle == ContextHandle.Zero)
						{
							this.Handle = new ContextHandle(Wgl.CreateContext(window.DeviceContext));
						}
						if (this.Handle == ContextHandle.Zero)
						{
							throw new GraphicsContextException(string.Format("Context creation failed. Wgl.CreateContext() error: {0}.", Marshal.GetLastWin32Error()));
						}
					}
				}
				finally
				{
					if (temporaryContext != null)
					{
						temporaryContext.Dispose();
						temporaryContext = null;
					}
					if (nativeWindow != null)
					{
						nativeWindow.Dispose();
						nativeWindow = null;
					}
				}
			}
			this.MakeCurrent(window);
			new Wgl().LoadEntryPoints();
			if (sharedContext != null)
			{
				Marshal.GetLastWin32Error();
				Wgl.ShareLists((sharedContext as IGraphicsContextInternal).Context.Handle, this.Handle.Handle);
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		private static ArbCreateContext GetARBContextFlags(GraphicsContextFlags flags)
		{
			ArbCreateContext arbCreateContext = (ArbCreateContext)0;
			return arbCreateContext | (((flags & GraphicsContextFlags.ForwardCompatible) != GraphicsContextFlags.Default) ? ArbCreateContext.CoreProfileBit : ArbCreateContext.CompatibilityProfileBit);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001E60C File Offset: 0x0001C80C
		private static ArbCreateContext GetARBContextProfile(GraphicsContextFlags flags)
		{
			ArbCreateContext arbCreateContext = (ArbCreateContext)0;
			return arbCreateContext | (((flags & GraphicsContextFlags.Debug) != GraphicsContextFlags.Default) ? ArbCreateContext.CoreProfileBit : ((ArbCreateContext)0));
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0001E628 File Offset: 0x0001C828
		public WinGLContext(ContextHandle handle, WinWindowInfo window, IGraphicsContext sharedContext, int major, int minor, GraphicsContextFlags flags)
		{
			if (handle == ContextHandle.Zero)
			{
				throw new ArgumentException("handle");
			}
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			this.Handle = handle;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0001E660 File Offset: 0x0001C860
		public override void SwapBuffers()
		{
			if (!Functions.SwapBuffers(this.DeviceContext))
			{
				throw new GraphicsContextException(string.Format("Failed to swap buffers for context {0} current. Error: {1}", this, Marshal.GetLastWin32Error()));
			}
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0001E68C File Offset: 0x0001C88C
		public override void MakeCurrent(IWindowInfo window)
		{
			lock (WinGLContext.LoadLock)
			{
				WinWindowInfo winWindowInfo = window as WinWindowInfo;
				bool flag;
				if (winWindowInfo != null)
				{
					if (winWindowInfo.Handle == IntPtr.Zero)
					{
						throw new ArgumentException("window", "Must point to a valid window.");
					}
					flag = Wgl.MakeCurrent(winWindowInfo.DeviceContext, this.Handle.Handle);
					this.device_context = winWindowInfo.DeviceContext;
				}
				else
				{
					flag = Wgl.MakeCurrent(IntPtr.Zero, IntPtr.Zero);
					this.device_context = IntPtr.Zero;
				}
				if (!flag)
				{
					throw new GraphicsContextException(string.Format("Failed to make context {0} current. Error: {1}", this, Marshal.GetLastWin32Error()));
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001E748 File Offset: 0x0001C948
		public override bool IsCurrent
		{
			get
			{
				return Wgl.GetCurrentContext() == this.Handle.Handle;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x0001E760 File Offset: 0x0001C960
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x0001E7A8 File Offset: 0x0001C9A8
		public override int SwapInterval
		{
			get
			{
				int result;
				lock (WinGLContext.LoadLock)
				{
					if (this.vsync_supported)
					{
						result = Wgl.Ext.GetSwapInterval();
					}
					else
					{
						result = 0;
					}
				}
				return result;
			}
			set
			{
				lock (WinGLContext.LoadLock)
				{
					if (this.vsync_supported)
					{
						if (value < 0 && !this.vsync_tear_supported)
						{
							value = 1;
						}
						Wgl.Ext.SwapInterval(value);
					}
				}
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0001E7F8 File Offset: 0x0001C9F8
		public override void LoadAll()
		{
			lock (WinGLContext.LoadLock)
			{
				new Wgl().LoadEntryPoints();
				this.vsync_supported = (Wgl.SupportsExtension(this.DeviceContext, "WGL_EXT_swap_control") && Wgl.SupportsFunction("wglGetSwapIntervalEXT") && Wgl.SupportsFunction("wglSwapIntervalEXT"));
				this.vsync_tear_supported = Wgl.SupportsExtension(this.DeviceContext, "WGL_EXT_swap_control_tear");
			}
			base.LoadAll();
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0001E884 File Offset: 0x0001CA84
		public override IntPtr GetAddress(IntPtr function_string)
		{
			IntPtr procAddress = Wgl.GetProcAddress(function_string);
			if (!WinGLContext.IsValid(procAddress))
			{
				procAddress = Functions.GetProcAddress(WinFactory.OpenGLHandle, function_string);
			}
			return procAddress;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0001E8B0 File Offset: 0x0001CAB0
		private static bool IsValid(IntPtr address)
		{
			long num = address.ToInt64();
			return num < -1L || num > 3L;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0001E8D4 File Offset: 0x0001CAD4
		internal static GraphicsMode SetGraphicsModePFD(WinGraphicsMode mode_selector, GraphicsMode mode, WinWindowInfo window)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window", "Must point to a valid window.");
			}
			if (mode.Index == null)
			{
				mode = mode_selector.SelectGraphicsMode(mode.ColorFormat, mode.Depth, mode.Stencil, mode.Samples, mode.AccumulatorFormat, mode.Buffers, mode.Stereo);
			}
			PixelFormatDescriptor pixelFormatDescriptor = default(PixelFormatDescriptor);
			Functions.DescribePixelFormat(window.DeviceContext, (int)mode.Index.Value, (int)API.PixelFormatDescriptorSize, ref pixelFormatDescriptor);
			if (!Functions.SetPixelFormat(window.DeviceContext, (int)mode.Index.Value, ref pixelFormatDescriptor))
			{
				throw new GraphicsContextException(string.Format("Requested GraphicsMode not available. SetPixelFormat error: {0}", Marshal.GetLastWin32Error()));
			}
			return mode;
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0001E9A4 File Offset: 0x0001CBA4
		internal IntPtr DeviceContext
		{
			get
			{
				return this.device_context;
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0001E9AC File Offset: 0x0001CBAC
		public override string ToString()
		{
			return ((IGraphicsContextInternal)this).Context.ToString();
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0001E9D0 File Offset: 0x0001CBD0
		protected override void Dispose(bool calledManually)
		{
			if (!base.IsDisposed)
			{
				if (calledManually)
				{
					this.DestroyContext();
				}
				base.IsDisposed = true;
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0001E9EC File Offset: 0x0001CBEC
		private void DestroyContext()
		{
			if (this.Handle != ContextHandle.Zero)
			{
				try
				{
					Wgl.DeleteContext(this.Handle.Handle);
				}
				catch (AccessViolationException)
				{
				}
				this.Handle = ContextHandle.Zero;
			}
		}

		// Token: 0x04000743 RID: 1859
		private static readonly object LoadLock = new object();

		// Token: 0x04000744 RID: 1860
		private IntPtr device_context;

		// Token: 0x04000745 RID: 1861
		private bool vsync_supported;

		// Token: 0x04000746 RID: 1862
		private bool vsync_tear_supported;

		// Token: 0x04000747 RID: 1863
		private readonly WinGraphicsMode ModeSelector;

		// Token: 0x020000D8 RID: 216
		private class TemporaryContext : IDisposable
		{
			// Token: 0x0600093A RID: 2362 RVA: 0x0001EA48 File Offset: 0x0001CC48
			public TemporaryContext(INativeWindow native)
			{
				if (native == null)
				{
					throw new ArgumentNullException();
				}
				WinWindowInfo winWindowInfo = native.WindowInfo as WinWindowInfo;
				WinGraphicsMode mode_selector = new WinGraphicsMode(winWindowInfo.DeviceContext);
				WinGLContext.SetGraphicsModePFD(mode_selector, GraphicsMode.Default, winWindowInfo);
				bool flag = false;
				this.Context = new ContextHandle(Wgl.CreateContext(winWindowInfo.DeviceContext));
				if (this.Context != ContextHandle.Zero)
				{
					int num = 0;
					while (num < 5 && !flag)
					{
						flag = Wgl.MakeCurrent(winWindowInfo.DeviceContext, this.Context.Handle);
						if (!flag)
						{
							Thread.Sleep(10);
						}
						num++;
					}
				}
			}

			// Token: 0x0600093B RID: 2363 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
			public void Dispose()
			{
				if (this.Context != ContextHandle.Zero)
				{
					Wgl.MakeCurrent(IntPtr.Zero, IntPtr.Zero);
					Wgl.DeleteContext(this.Context.Handle);
				}
			}

			// Token: 0x04000748 RID: 1864
			public ContextHandle Context;
		}
	}
}
