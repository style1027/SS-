using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B57 RID: 2903
	internal struct XkbKeyName
	{
		// Token: 0x0400B77F RID: 46975
		[FixedBuffer(typeof(byte), 4)]
		internal XkbKeyName.<name>e__FixedBuffer8 name;

		// Token: 0x02000B58 RID: 2904
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		public struct <name>e__FixedBuffer8
		{
			// Token: 0x0400B780 RID: 46976
			public byte FixedElementField;
		}
	}
}
