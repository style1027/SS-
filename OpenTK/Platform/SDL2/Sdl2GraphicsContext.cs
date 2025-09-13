using System;
using System.Diagnostics;
using OpenTK.Graphics;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A2 RID: 1442
	internal class Sdl2GraphicsContext : DesktopGraphicsContext
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06004619 RID: 17945 RVA: 0x000C0C94 File Offset: 0x000BEE94
		// (set) Token: 0x0600461A RID: 17946 RVA: 0x000C0C9C File Offset: 0x000BEE9C
		private IWindowInfo Window { get; set; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600461B RID: 17947 RVA: 0x000C0CA8 File Offset: 0x000BEEA8
		// (set) Token: 0x0600461C RID: 17948 RVA: 0x000C0CB0 File Offset: 0x000BEEB0
		private ContextHandle SdlContext { get; set; }

		// Token: 0x0600461D RID: 17949 RVA: 0x000C0CBC File Offset: 0x000BEEBC
		private Sdl2GraphicsContext(IWindowInfo window)
		{
			if (window is Sdl2WindowInfo)
			{
				this.Window = window;
				return;
			}
			this.Window = new Sdl2WindowInfo(SDL.CreateWindowFrom(window.Handle), null);
		}

		// Token: 0x0600461E RID: 17950 RVA: 0x000C0CEC File Offset: 0x000BEEEC
		public Sdl2GraphicsContext(GraphicsMode mode, IWindowInfo win, IGraphicsContext shareContext, int major, int minor, GraphicsContextFlags flags) : this(win)
		{
			lock (SDL.Sync)
			{
				do
				{
					Sdl2GraphicsContext.SetGLAttributes(mode, shareContext, major, minor, flags);
					this.SdlContext = new ContextHandle(SDL.GL.CreateContext(this.Window.Handle));
				}
				while (this.SdlContext == ContextHandle.Zero && Utilities.RelaxGraphicsMode(ref mode));
				if (this.SdlContext == ContextHandle.Zero)
				{
					string error = SDL.GetError();
					throw new GraphicsContextException(error);
				}
				this.Mode = Sdl2GraphicsContext.GetGLAttributes(this.SdlContext, out flags);
			}
			this.Handle = GraphicsContext.GetCurrentContext();
		}

		// Token: 0x0600461F RID: 17951 RVA: 0x000C0DB4 File Offset: 0x000BEFB4
		private static GraphicsMode GetGLAttributes(ContextHandle sdlContext, out GraphicsContextFlags context_flags)
		{
			context_flags = GraphicsContextFlags.Default;
			int red;
			SDL.GL.GetAttribute(ContextAttribute.ACCUM_RED_SIZE, out red);
			int green;
			SDL.GL.GetAttribute(ContextAttribute.ACCUM_GREEN_SIZE, out green);
			int blue;
			SDL.GL.GetAttribute(ContextAttribute.ACCUM_BLUE_SIZE, out blue);
			int alpha;
			SDL.GL.GetAttribute(ContextAttribute.ACCUM_ALPHA_SIZE, out alpha);
			int num;
			SDL.GL.GetAttribute(ContextAttribute.DOUBLEBUFFER, out num);
			num++;
			int red2;
			SDL.GL.GetAttribute(ContextAttribute.RED_SIZE, out red2);
			int green2;
			SDL.GL.GetAttribute(ContextAttribute.GREEN_SIZE, out green2);
			int blue2;
			SDL.GL.GetAttribute(ContextAttribute.BLUE_SIZE, out blue2);
			int alpha2;
			SDL.GL.GetAttribute(ContextAttribute.ALPHA_SIZE, out alpha2);
			int depth;
			SDL.GL.GetAttribute(ContextAttribute.DEPTH_SIZE, out depth);
			int stencil;
			SDL.GL.GetAttribute(ContextAttribute.STENCIL_SIZE, out stencil);
			int samples;
			SDL.GL.GetAttribute(ContextAttribute.MULTISAMPLESAMPLES, out samples);
			int stereo;
			SDL.GL.GetAttribute(ContextAttribute.STEREO, out stereo);
			int num2;
			SDL.GL.GetAttribute(ContextAttribute.CONTEXT_MAJOR_VERSION, out num2);
			int num3;
			SDL.GL.GetAttribute(ContextAttribute.CONTEXT_MINOR_VERSION, out num3);
			int num4;
			SDL.GL.GetAttribute(ContextAttribute.CONTEXT_FLAGS, out num4);
			int num5;
			SDL.GL.GetAttribute(ContextAttribute.CONTEXT_EGL, out num5);
			int num6;
			SDL.GL.GetAttribute(ContextAttribute.CONTEXT_PROFILE_MASK, out num6);
			if (num5 != 0 && (num6 & 4) != 0)
			{
				context_flags |= GraphicsContextFlags.Embedded;
			}
			if ((num4 & 1) != 0)
			{
				context_flags |= GraphicsContextFlags.Debug;
			}
			if ((num6 & 1) != 0)
			{
				context_flags |= GraphicsContextFlags.ForwardCompatible;
			}
			return new GraphicsMode(new ColorFormat(red2, green2, blue2, alpha2), depth, stencil, samples, new ColorFormat(red, green, blue, alpha), num, stereo != 0);
		}

		// Token: 0x06004620 RID: 17952 RVA: 0x000C0ECC File Offset: 0x000BF0CC
		private static void ClearGLAttributes()
		{
			SDL.GL.SetAttribute(ContextAttribute.ACCUM_ALPHA_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.ACCUM_RED_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.ACCUM_GREEN_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.ACCUM_BLUE_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.DOUBLEBUFFER, 0);
			SDL.GL.SetAttribute(ContextAttribute.ALPHA_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.RED_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.GREEN_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.BLUE_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.DEPTH_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.MULTISAMPLEBUFFERS, 0);
			SDL.GL.SetAttribute(ContextAttribute.MULTISAMPLESAMPLES, 0);
			SDL.GL.SetAttribute(ContextAttribute.STENCIL_SIZE, 0);
			SDL.GL.SetAttribute(ContextAttribute.STEREO, 0);
			SDL.GL.SetAttribute(ContextAttribute.CONTEXT_MAJOR_VERSION, 1);
			SDL.GL.SetAttribute(ContextAttribute.CONTEXT_MINOR_VERSION, 0);
			SDL.GL.SetAttribute(ContextAttribute.CONTEXT_FLAGS, 0);
			SDL.GL.SetAttribute(ContextAttribute.CONTEXT_EGL, 0);
			SDL.GL.SetAttribute(ContextAttribute.CONTEXT_PROFILE_MASK, 0);
			SDL.GL.SetAttribute(ContextAttribute.SHARE_WITH_CURRENT_CONTEXT, 0);
		}

		// Token: 0x06004621 RID: 17953 RVA: 0x000C0F88 File Offset: 0x000BF188
		private static void SetGLAttributes(GraphicsMode mode, IGraphicsContext shareContext, int major, int minor, GraphicsContextFlags flags)
		{
			ContextProfileFlags contextProfileFlags = (ContextProfileFlags)0;
			Sdl2GraphicsContext.ClearGLAttributes();
			if (mode.AccumulatorFormat.BitsPerPixel > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.ACCUM_ALPHA_SIZE, mode.AccumulatorFormat.Alpha);
				SDL.GL.SetAttribute(ContextAttribute.ACCUM_RED_SIZE, mode.AccumulatorFormat.Red);
				SDL.GL.SetAttribute(ContextAttribute.ACCUM_GREEN_SIZE, mode.AccumulatorFormat.Green);
				SDL.GL.SetAttribute(ContextAttribute.ACCUM_BLUE_SIZE, mode.AccumulatorFormat.Blue);
			}
			if (mode.Buffers > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.DOUBLEBUFFER, (mode.Buffers > 1) ? 1 : 0);
			}
			if (mode.ColorFormat > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.ALPHA_SIZE, mode.ColorFormat.Alpha);
				SDL.GL.SetAttribute(ContextAttribute.RED_SIZE, mode.ColorFormat.Red);
				SDL.GL.SetAttribute(ContextAttribute.GREEN_SIZE, mode.ColorFormat.Green);
				SDL.GL.SetAttribute(ContextAttribute.BLUE_SIZE, mode.ColorFormat.Blue);
			}
			if (mode.Depth > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.DEPTH_SIZE, mode.Depth);
			}
			if (mode.Samples > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.MULTISAMPLEBUFFERS, 1);
				SDL.GL.SetAttribute(ContextAttribute.MULTISAMPLESAMPLES, mode.Samples);
			}
			if (mode.Stencil > 0)
			{
				SDL.GL.SetAttribute(ContextAttribute.STENCIL_SIZE, mode.Stereo ? 1 : 0);
			}
			if (mode.Stereo)
			{
				SDL.GL.SetAttribute(ContextAttribute.STEREO, 1);
			}
			if (major > 0)
			{
				if (Configuration.RunningOnMacOS && major >= 3 && (flags & GraphicsContextFlags.Embedded) == GraphicsContextFlags.Default)
				{
					contextProfileFlags |= ContextProfileFlags.CORE;
					if (major == 3 && minor < 2)
					{
						minor = 2;
					}
				}
				SDL.GL.SetAttribute(ContextAttribute.CONTEXT_MAJOR_VERSION, major);
				SDL.GL.SetAttribute(ContextAttribute.CONTEXT_MINOR_VERSION, minor);
			}
			if ((flags & GraphicsContextFlags.Debug) != GraphicsContextFlags.Default)
			{
				SDL.GL.SetAttribute(ContextAttribute.CONTEXT_FLAGS, ContextFlags.DEBUG);
			}
			if ((flags & GraphicsContextFlags.Embedded) != GraphicsContextFlags.Default)
			{
				contextProfileFlags |= ContextProfileFlags.ES;
				SDL.GL.SetAttribute(ContextAttribute.CONTEXT_EGL, 1);
			}
			if ((flags & GraphicsContextFlags.ForwardCompatible) != GraphicsContextFlags.Default)
			{
				contextProfileFlags |= ContextProfileFlags.CORE;
			}
			if (contextProfileFlags != (ContextProfileFlags)0)
			{
				SDL.GL.SetAttribute(ContextAttribute.CONTEXT_PROFILE_MASK, contextProfileFlags);
			}
			if (shareContext != null)
			{
				if (shareContext.IsCurrent)
				{
					SDL.GL.SetAttribute(ContextAttribute.SHARE_WITH_CURRENT_CONTEXT, 1);
					return;
				}
				Trace.WriteLine("Warning: SDL2 requires a shared context to be current before sharing. Sharing failed.");
			}
		}

		// Token: 0x06004622 RID: 17954 RVA: 0x000C1180 File Offset: 0x000BF380
		public static ContextHandle GetCurrentContext()
		{
			return new ContextHandle(SDL.GL.GetCurrentContext());
		}

		// Token: 0x06004623 RID: 17955 RVA: 0x000C118C File Offset: 0x000BF38C
		public override void SwapBuffers()
		{
			SDL.GL.SwapWindow(this.Window.Handle);
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x000C11A0 File Offset: 0x000BF3A0
		public override void MakeCurrent(IWindowInfo window)
		{
			if (window != null)
			{
				int num = SDL.GL.MakeCurrent(window.Handle, this.SdlContext.Handle);
			}
			else
			{
				int num = SDL.GL.MakeCurrent(IntPtr.Zero, IntPtr.Zero);
			}
		}

		// Token: 0x06004625 RID: 17957 RVA: 0x000C11E4 File Offset: 0x000BF3E4
		public override IntPtr GetAddress(IntPtr function)
		{
			return SDL.GL.GetProcAddress(function);
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06004626 RID: 17958 RVA: 0x000C11EC File Offset: 0x000BF3EC
		public override bool IsCurrent
		{
			get
			{
				return GraphicsContext.GetCurrentContext() == base.Context;
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06004627 RID: 17959 RVA: 0x000C1204 File Offset: 0x000BF404
		// (set) Token: 0x06004628 RID: 17960 RVA: 0x000C120C File Offset: 0x000BF40C
		public override int SwapInterval
		{
			get
			{
				return SDL.GL.GetSwapInterval();
			}
			set
			{
				SDL.GL.SetSwapInterval(value);
			}
		}

		// Token: 0x06004629 RID: 17961 RVA: 0x000C1218 File Offset: 0x000BF418
		protected override void Dispose(bool manual)
		{
			if (!base.IsDisposed)
			{
				if (manual)
				{
					lock (SDL.Sync)
					{
						SDL.GL.DeleteContext(this.SdlContext.Handle);
					}
				}
				base.IsDisposed = true;
			}
		}
	}
}
