using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B2F RID: 2863
	internal sealed class CarbonWindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x06005A99 RID: 23193 RVA: 0x000F64E0 File Offset: 0x000F46E0
		public CarbonWindowInfo(IntPtr windowRef, bool ownHandle, bool isControl)
		{
			this.windowRef = windowRef;
			this.ownHandle = ownHandle;
			this.isControl = isControl;
		}

		// Token: 0x06005A9A RID: 23194 RVA: 0x000F6504 File Offset: 0x000F4704
		public CarbonWindowInfo(IntPtr windowRef, bool ownHandle, bool isControl, GetInt getX, GetInt getY) : this(windowRef, ownHandle, isControl)
		{
			this.xOffset = getX;
			this.yOffset = getY;
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06005A9B RID: 23195 RVA: 0x000F6520 File Offset: 0x000F4720
		// (set) Token: 0x06005A9C RID: 23196 RVA: 0x000F6528 File Offset: 0x000F4728
		public IntPtr Handle
		{
			get
			{
				return this.windowRef;
			}
			set
			{
				this.windowRef = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06005A9D RID: 23197 RVA: 0x000F6534 File Offset: 0x000F4734
		// (set) Token: 0x06005A9E RID: 23198 RVA: 0x000F653C File Offset: 0x000F473C
		internal bool GoFullScreenHack
		{
			get
			{
				return this.goFullScreenHack;
			}
			set
			{
				this.goFullScreenHack = value;
			}
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06005A9F RID: 23199 RVA: 0x000F6548 File Offset: 0x000F4748
		// (set) Token: 0x06005AA0 RID: 23200 RVA: 0x000F6550 File Offset: 0x000F4750
		internal bool GoWindowedHack
		{
			get
			{
				return this.goWindowedHack;
			}
			set
			{
				this.goWindowedHack = value;
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06005AA1 RID: 23201 RVA: 0x000F655C File Offset: 0x000F475C
		public bool IsControl
		{
			get
			{
				return this.isControl;
			}
		}

		// Token: 0x06005AA2 RID: 23202 RVA: 0x000F6564 File Offset: 0x000F4764
		public override string ToString()
		{
			return string.Format("MacOS.CarbonWindowInfo: Handle {0}", this.Handle);
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06005AA3 RID: 23203 RVA: 0x000F657C File Offset: 0x000F477C
		// (set) Token: 0x06005AA4 RID: 23204 RVA: 0x000F6584 File Offset: 0x000F4784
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

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06005AA5 RID: 23205 RVA: 0x000F6590 File Offset: 0x000F4790
		// (set) Token: 0x06005AA6 RID: 23206 RVA: 0x000F6598 File Offset: 0x000F4798
		public GetInt XOffset
		{
			get
			{
				return this.xOffset;
			}
			set
			{
				this.xOffset = value;
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06005AA7 RID: 23207 RVA: 0x000F65A4 File Offset: 0x000F47A4
		// (set) Token: 0x06005AA8 RID: 23208 RVA: 0x000F65AC File Offset: 0x000F47AC
		public GetInt YOffset
		{
			get
			{
				return this.yOffset;
			}
			set
			{
				this.yOffset = value;
			}
		}

		// Token: 0x06005AA9 RID: 23209 RVA: 0x000F65B8 File Offset: 0x000F47B8
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06005AAA RID: 23210 RVA: 0x000F65C4 File Offset: 0x000F47C4
		private void Dispose(bool disposing)
		{
			if (this.disposed)
			{
				return;
			}
			if (this.ownHandle)
			{
				this.windowRef = IntPtr.Zero;
			}
			this.disposed = true;
		}

		// Token: 0x06005AAB RID: 23211 RVA: 0x000F65EC File Offset: 0x000F47EC
		~CarbonWindowInfo()
		{
			this.Dispose(false);
		}

		// Token: 0x0400B5FF RID: 46591
		private IntPtr windowRef;

		// Token: 0x0400B600 RID: 46592
		private bool ownHandle;

		// Token: 0x0400B601 RID: 46593
		private bool disposed;

		// Token: 0x0400B602 RID: 46594
		private bool isControl = true;

		// Token: 0x0400B603 RID: 46595
		private bool goFullScreenHack;

		// Token: 0x0400B604 RID: 46596
		private bool goWindowedHack;

		// Token: 0x0400B605 RID: 46597
		private GetInt xOffset;

		// Token: 0x0400B606 RID: 46598
		private GetInt yOffset;
	}
}
