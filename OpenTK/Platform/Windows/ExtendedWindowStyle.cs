using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000B1 RID: 177
	[Flags]
	internal enum ExtendedWindowStyle : uint
	{
		// Token: 0x04000451 RID: 1105
		DialogModalFrame = 1U,
		// Token: 0x04000452 RID: 1106
		NoParentNotify = 4U,
		// Token: 0x04000453 RID: 1107
		Topmost = 8U,
		// Token: 0x04000454 RID: 1108
		AcceptFiles = 16U,
		// Token: 0x04000455 RID: 1109
		Transparent = 32U,
		// Token: 0x04000456 RID: 1110
		MdiChild = 64U,
		// Token: 0x04000457 RID: 1111
		ToolWindow = 128U,
		// Token: 0x04000458 RID: 1112
		WindowEdge = 256U,
		// Token: 0x04000459 RID: 1113
		ClientEdge = 512U,
		// Token: 0x0400045A RID: 1114
		ContextHelp = 1024U,
		// Token: 0x0400045B RID: 1115
		Right = 4096U,
		// Token: 0x0400045C RID: 1116
		Left = 0U,
		// Token: 0x0400045D RID: 1117
		RightToLeftReading = 8192U,
		// Token: 0x0400045E RID: 1118
		LeftToRightReading = 0U,
		// Token: 0x0400045F RID: 1119
		LeftScrollbar = 16384U,
		// Token: 0x04000460 RID: 1120
		RightScrollbar = 0U,
		// Token: 0x04000461 RID: 1121
		ControlParent = 65536U,
		// Token: 0x04000462 RID: 1122
		StaticEdge = 131072U,
		// Token: 0x04000463 RID: 1123
		ApplicationWindow = 262144U,
		// Token: 0x04000464 RID: 1124
		OverlappedWindow = 768U,
		// Token: 0x04000465 RID: 1125
		PaletteWindow = 392U,
		// Token: 0x04000466 RID: 1126
		Layered = 524288U,
		// Token: 0x04000467 RID: 1127
		NoInheritLayout = 1048576U,
		// Token: 0x04000468 RID: 1128
		RightToLeftLayout = 4194304U,
		// Token: 0x04000469 RID: 1129
		Composited = 33554432U,
		// Token: 0x0400046A RID: 1130
		NoActivate = 134217728U
	}
}
