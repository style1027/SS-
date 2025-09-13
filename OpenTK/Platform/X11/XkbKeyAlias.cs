using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B54 RID: 2900
	internal struct XkbKeyAlias
	{
		// Token: 0x0400B77B RID: 46971
		[FixedBuffer(typeof(byte), 4)]
		internal XkbKeyAlias.<real>e__FixedBuffer6 real;

		// Token: 0x0400B77C RID: 46972
		[FixedBuffer(typeof(byte), 4)]
		internal XkbKeyAlias.<alias>e__FixedBuffer7 alias;

		// Token: 0x02000B55 RID: 2901
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		public struct <real>e__FixedBuffer6
		{
			// Token: 0x0400B77D RID: 46973
			public byte FixedElementField;
		}

		// Token: 0x02000B56 RID: 2902
		[CompilerGenerated]
		[UnsafeValueType]
		[StructLayout(LayoutKind.Sequential, Size = 4)]
		public struct <alias>e__FixedBuffer7
		{
			// Token: 0x0400B77E RID: 46974
			public byte FixedElementField;
		}
	}
}
