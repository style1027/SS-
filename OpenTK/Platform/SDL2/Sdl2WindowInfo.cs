using System;

namespace OpenTK.Platform.SDL2
{
	// Token: 0x020005A9 RID: 1449
	internal class Sdl2WindowInfo : IWindowInfo, IDisposable
	{
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x000C3154 File Offset: 0x000C1354
		// (set) Token: 0x06004678 RID: 18040 RVA: 0x000C315C File Offset: 0x000C135C
		public IntPtr Handle { get; set; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x000C3168 File Offset: 0x000C1368
		// (set) Token: 0x0600467A RID: 18042 RVA: 0x000C3170 File Offset: 0x000C1370
		public Sdl2WindowInfo Parent { get; set; }

		// Token: 0x0600467B RID: 18043 RVA: 0x000C317C File Offset: 0x000C137C
		public Sdl2WindowInfo()
		{
		}

		// Token: 0x0600467C RID: 18044 RVA: 0x000C3184 File Offset: 0x000C1384
		public Sdl2WindowInfo(IntPtr handle, Sdl2WindowInfo parent)
		{
			this.Handle = handle;
			this.Parent = parent;
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x000C319C File Offset: 0x000C139C
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x000C31A4 File Offset: 0x000C13A4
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

		// Token: 0x0600467F RID: 18047 RVA: 0x000C31B0 File Offset: 0x000C13B0
		public void Dispose()
		{
		}
	}
}
