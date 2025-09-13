using System;

namespace Engine.Graphics
{
	// Token: 0x02000145 RID: 325
	[Flags]
	public enum TextAnchor
	{
		// Token: 0x04000593 RID: 1427
		Default = 0,
		// Token: 0x04000594 RID: 1428
		Left = 0,
		// Token: 0x04000595 RID: 1429
		Top = 0,
		// Token: 0x04000596 RID: 1430
		HorizontalCenter = 1,
		// Token: 0x04000597 RID: 1431
		VerticalCenter = 2,
		// Token: 0x04000598 RID: 1432
		Right = 4,
		// Token: 0x04000599 RID: 1433
		Bottom = 8,
		// Token: 0x0400059A RID: 1434
		DisableSnapToPixels = 16
	}
}
