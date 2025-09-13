using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B2C RID: 2860
	[Flags]
	internal enum NSEventModifierMask : uint
	{
		// Token: 0x0400B5DD RID: 46557
		AlphaShiftKeyMask = 65536U,
		// Token: 0x0400B5DE RID: 46558
		ShiftKeyMask = 131072U,
		// Token: 0x0400B5DF RID: 46559
		ControlKeyMask = 262144U,
		// Token: 0x0400B5E0 RID: 46560
		AlternateKeyMask = 524288U,
		// Token: 0x0400B5E1 RID: 46561
		CommandKeyMask = 1048576U,
		// Token: 0x0400B5E2 RID: 46562
		NumericPadKeyMask = 2097152U,
		// Token: 0x0400B5E3 RID: 46563
		HelpKeyMask = 4194304U,
		// Token: 0x0400B5E4 RID: 46564
		FunctionKeyMask = 8388608U,
		// Token: 0x0400B5E5 RID: 46565
		DeviceIndependentModifierFlagsMask = 4294901760U
	}
}
