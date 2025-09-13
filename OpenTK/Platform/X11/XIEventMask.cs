using System;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.X11
{
	// Token: 0x0200019A RID: 410
	internal struct XIEventMask : IDisposable
	{
		// Token: 0x06000B14 RID: 2836 RVA: 0x00025E7C File Offset: 0x0002407C
		public unsafe XIEventMask(int id, XIEventMasks m)
		{
			this.deviceid = id;
			this.mask_len = 4;
			this.mask = (XIEventMasks*)((void*)Marshal.AllocHGlobal(this.mask_len));
			*this.mask = m;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00025EAC File Offset: 0x000240AC
		public unsafe void Dispose()
		{
			Marshal.FreeHGlobal(new IntPtr((void*)this.mask));
		}

		// Token: 0x04001102 RID: 4354
		public int deviceid;

		// Token: 0x04001103 RID: 4355
		private int mask_len;

		// Token: 0x04001104 RID: 4356
		private unsafe XIEventMasks* mask;
	}
}
