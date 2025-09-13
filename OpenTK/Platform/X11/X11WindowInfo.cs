using System;
using System.Runtime.InteropServices;
using OpenTK.Graphics;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000104 RID: 260
	internal sealed class X11WindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x0600098D RID: 2445 RVA: 0x00020394 File Offset: 0x0001E594
		public X11WindowInfo()
		{
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x0002039C File Offset: 0x0001E59C
		public X11WindowInfo(IntPtr handle, X11WindowInfo parent)
		{
			this.handle = handle;
			this.parent = parent;
			if (parent != null)
			{
				this.rootWindow = parent.rootWindow;
				this.display = parent.display;
				this.screen = parent.screen;
				this.visualInfo = parent.visualInfo;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x000203F0 File Offset: 0x0001E5F0
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x000203F8 File Offset: 0x0001E5F8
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x00020404 File Offset: 0x0001E604
		// (set) Token: 0x06000992 RID: 2450 RVA: 0x0002040C File Offset: 0x0001E60C
		public X11WindowInfo Parent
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000993 RID: 2451 RVA: 0x00020418 File Offset: 0x0001E618
		// (set) Token: 0x06000994 RID: 2452 RVA: 0x00020420 File Offset: 0x0001E620
		public IntPtr RootWindow
		{
			get
			{
				return this.rootWindow;
			}
			set
			{
				this.rootWindow = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002042C File Offset: 0x0001E62C
		// (set) Token: 0x06000996 RID: 2454 RVA: 0x00020434 File Offset: 0x0001E634
		public IntPtr Display
		{
			get
			{
				return this.display;
			}
			set
			{
				this.display = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00020440 File Offset: 0x0001E640
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x00020448 File Offset: 0x0001E648
		public int Screen
		{
			get
			{
				return this.screen;
			}
			set
			{
				this.screen = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x00020454 File Offset: 0x0001E654
		public XVisualInfo VisualInfo
		{
			get
			{
				if (this.Visual != IntPtr.Zero)
				{
					return (XVisualInfo)Marshal.PtrToStructure(this.Visual, typeof(XVisualInfo));
				}
				return default(XVisualInfo);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x00020498 File Offset: 0x0001E698
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x000204A0 File Offset: 0x0001E6A0
		public EventMask EventMask
		{
			get
			{
				return this.eventMask;
			}
			set
			{
				this.eventMask = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x000204AC File Offset: 0x0001E6AC
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x000204B4 File Offset: 0x0001E6B4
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x000204C0 File Offset: 0x0001E6C0
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x000204C8 File Offset: 0x0001E6C8
		public IntPtr Visual { get; set; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000204D4 File Offset: 0x0001E6D4
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x000204DC File Offset: 0x0001E6DC
		public IntPtr FBConfig { get; set; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x000204E8 File Offset: 0x0001E6E8
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x000204F0 File Offset: 0x0001E6F0
		public GraphicsMode GraphicsMode { get; set; }

		// Token: 0x060009A4 RID: 2468 RVA: 0x000204FC File Offset: 0x0001E6FC
		public void Dispose()
		{
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00020500 File Offset: 0x0001E700
		public override string ToString()
		{
			return string.Format("X11.WindowInfo: Display {0}, Screen {1}, Handle {2}, Parent: ({3})", new object[]
			{
				this.Display,
				this.Screen,
				this.Handle,
				(this.Parent != null) ? this.Parent.ToString() : "null"
			});
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00020568 File Offset: 0x0001E768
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
			X11WindowInfo x11WindowInfo = (X11WindowInfo)obj;
			return x11WindowInfo != null && object.Equals(this.display, x11WindowInfo.display) && this.handle.Equals(x11WindowInfo.handle);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000205D4 File Offset: 0x0001E7D4
		public override int GetHashCode()
		{
			return this.handle.GetHashCode() ^ this.display.GetHashCode();
		}

		// Token: 0x0400095F RID: 2399
		private IntPtr handle;

		// Token: 0x04000960 RID: 2400
		private IntPtr rootWindow;

		// Token: 0x04000961 RID: 2401
		private IntPtr display;

		// Token: 0x04000962 RID: 2402
		private X11WindowInfo parent;

		// Token: 0x04000963 RID: 2403
		private int screen;

		// Token: 0x04000964 RID: 2404
		private XVisualInfo visualInfo;

		// Token: 0x04000965 RID: 2405
		private EventMask eventMask;
	}
}
