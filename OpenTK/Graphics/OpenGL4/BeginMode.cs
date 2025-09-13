using System;

namespace OpenTK.Graphics.OpenGL4
{
	// Token: 0x02000673 RID: 1651
	public enum BeginMode
	{
		// Token: 0x04006395 RID: 25493
		Points,
		// Token: 0x04006396 RID: 25494
		Lines,
		// Token: 0x04006397 RID: 25495
		LineLoop,
		// Token: 0x04006398 RID: 25496
		LineStrip,
		// Token: 0x04006399 RID: 25497
		Triangles,
		// Token: 0x0400639A RID: 25498
		TriangleStrip,
		// Token: 0x0400639B RID: 25499
		TriangleFan,
		// Token: 0x0400639C RID: 25500
		Quads,
		// Token: 0x0400639D RID: 25501
		QuadStrip,
		// Token: 0x0400639E RID: 25502
		Polygon,
		// Token: 0x0400639F RID: 25503
		Patches = 14,
		// Token: 0x040063A0 RID: 25504
		LinesAdjacency = 10,
		// Token: 0x040063A1 RID: 25505
		LineStripAdjacency,
		// Token: 0x040063A2 RID: 25506
		TrianglesAdjacency,
		// Token: 0x040063A3 RID: 25507
		TriangleStripAdjacency
	}
}
