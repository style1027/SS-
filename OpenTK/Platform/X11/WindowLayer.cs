using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000122 RID: 290
	internal enum WindowLayer
	{
		// Token: 0x04000A31 RID: 2609
		Desktop,
		// Token: 0x04000A32 RID: 2610
		Below = 2,
		// Token: 0x04000A33 RID: 2611
		Normal = 4,
		// Token: 0x04000A34 RID: 2612
		OnTop = 6,
		// Token: 0x04000A35 RID: 2613
		Dock = 8,
		// Token: 0x04000A36 RID: 2614
		AboveDock = 10,
		// Token: 0x04000A37 RID: 2615
		Menu = 12
	}
}
