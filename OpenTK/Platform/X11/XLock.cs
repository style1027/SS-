using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200012B RID: 299
	internal struct XLock : IDisposable
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00020CFC File Offset: 0x0001EEFC
		// (set) Token: 0x06000AA0 RID: 2720 RVA: 0x00020D24 File Offset: 0x0001EF24
		public IntPtr Display
		{
			get
			{
				if (this._display == IntPtr.Zero)
				{
					throw new InvalidOperationException("Internal error (XLockDisplay with IntPtr.Zero). Please report this at http://www.opentk.com/node/add/project-issue/opentk");
				}
				return this._display;
			}
			set
			{
				if (value == IntPtr.Zero)
				{
					throw new ArgumentException();
				}
				this._display = value;
			}
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00020D40 File Offset: 0x0001EF40
		public XLock(IntPtr display)
		{
			this = default(XLock);
			this.Display = display;
			Functions.XLockDisplay(this.Display);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00020D5C File Offset: 0x0001EF5C
		public void Dispose()
		{
			Functions.XUnlockDisplay(this.Display);
		}

		// Token: 0x04000BE9 RID: 3049
		private IntPtr _display;
	}
}
