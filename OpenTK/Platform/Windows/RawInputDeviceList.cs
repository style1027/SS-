using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x02000093 RID: 147
	internal struct RawInputDeviceList
	{
		// Token: 0x0600083D RID: 2109 RVA: 0x0001ABC8 File Offset: 0x00018DC8
		public override string ToString()
		{
			return string.Format("{0}, Handle: {1}", this.Type, this.Device);
		}

		// Token: 0x040003A4 RID: 932
		internal IntPtr Device;

		// Token: 0x040003A5 RID: 933
		internal RawInputDeviceType Type;
	}
}
