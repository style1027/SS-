using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.Linux
{
	// Token: 0x02000B71 RID: 2929
	internal struct ModeInfo
	{
		// Token: 0x0400B821 RID: 47137
		public uint clock;

		// Token: 0x0400B822 RID: 47138
		public ushort hdisplay;

		// Token: 0x0400B823 RID: 47139
		public ushort hsync_start;

		// Token: 0x0400B824 RID: 47140
		public ushort hsync_end;

		// Token: 0x0400B825 RID: 47141
		public ushort htotal;

		// Token: 0x0400B826 RID: 47142
		public ushort hskew;

		// Token: 0x0400B827 RID: 47143
		public ushort vdisplay;

		// Token: 0x0400B828 RID: 47144
		public ushort vsync_start;

		// Token: 0x0400B829 RID: 47145
		public ushort vsync_end;

		// Token: 0x0400B82A RID: 47146
		public ushort vtotal;

		// Token: 0x0400B82B RID: 47147
		public ushort vscan;

		// Token: 0x0400B82C RID: 47148
		public int vrefresh;

		// Token: 0x0400B82D RID: 47149
		public uint flags;

		// Token: 0x0400B82E RID: 47150
		public uint type;

		// Token: 0x0400B82F RID: 47151
		[FixedBuffer(typeof(sbyte), 32)]
		public ModeInfo.<name>e__FixedBuffer9 name;

		// Token: 0x02000B72 RID: 2930
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 32)]
		public struct <name>e__FixedBuffer9
		{
			// Token: 0x0400B830 RID: 47152
			public sbyte FixedElementField;
		}
	}
}
