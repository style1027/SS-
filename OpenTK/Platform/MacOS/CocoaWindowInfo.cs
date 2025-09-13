using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B1E RID: 2846
	internal sealed class CocoaWindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x06005A45 RID: 23109 RVA: 0x000F5C74 File Offset: 0x000F3E74
		public CocoaWindowInfo(IntPtr nsWindowRef) : this(nsWindowRef, Cocoa.SendIntPtr(nsWindowRef, CocoaWindowInfo.selContentView))
		{
		}

		// Token: 0x06005A46 RID: 23110 RVA: 0x000F5C88 File Offset: 0x000F3E88
		public CocoaWindowInfo(IntPtr nsWindowRef, IntPtr nsViewRef)
		{
			this.nsWindowRef = nsWindowRef;
			this.nsViewRef = nsViewRef;
			Cocoa.SendVoid(nsWindowRef, Selector.Retain);
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06005A47 RID: 23111 RVA: 0x000F5CAC File Offset: 0x000F3EAC
		public IntPtr Handle
		{
			get
			{
				return this.nsWindowRef;
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06005A48 RID: 23112 RVA: 0x000F5CB4 File Offset: 0x000F3EB4
		public IntPtr ViewHandle
		{
			get
			{
				return this.nsViewRef;
			}
		}

		// Token: 0x06005A49 RID: 23113 RVA: 0x000F5CBC File Offset: 0x000F3EBC
		public override string ToString()
		{
			return string.Format("MacOS.CocoaWindowInfo: NSWindow {0}, NSView {1}", this.nsWindowRef, this.nsViewRef);
		}

		// Token: 0x06005A4A RID: 23114 RVA: 0x000F5CE0 File Offset: 0x000F3EE0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06005A4B RID: 23115 RVA: 0x000F5CEC File Offset: 0x000F3EEC
		private void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (disposing)
			{
				Cocoa.SendVoid(this.nsWindowRef, Selector.Release);
			}
			this.disposed = true;
		}

		// Token: 0x0400B54F RID: 46415
		private static readonly IntPtr selContentView = Selector.Get("contentView");

		// Token: 0x0400B550 RID: 46416
		private IntPtr nsWindowRef;

		// Token: 0x0400B551 RID: 46417
		private IntPtr nsViewRef;

		// Token: 0x0400B552 RID: 46418
		private bool disposed;
	}
}
