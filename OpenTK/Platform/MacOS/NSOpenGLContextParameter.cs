using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B29 RID: 2857
	internal enum NSOpenGLContextParameter
	{
		// Token: 0x0400B5AA RID: 46506
		[Obsolete]
		SwapRectangle = 200,
		// Token: 0x0400B5AB RID: 46507
		[Obsolete]
		SwapRectangleEnable,
		// Token: 0x0400B5AC RID: 46508
		[Obsolete]
		RasterizationEnable = 221,
		// Token: 0x0400B5AD RID: 46509
		SwapInterval,
		// Token: 0x0400B5AE RID: 46510
		SurfaceOrder = 235,
		// Token: 0x0400B5AF RID: 46511
		SurfaceOpacity,
		// Token: 0x0400B5B0 RID: 46512
		[Obsolete]
		StateValidation = 301,
		// Token: 0x0400B5B1 RID: 46513
		SurfaceBackingSize = 304,
		// Token: 0x0400B5B2 RID: 46514
		[Obsolete]
		SurfaceSurfaceVolatile = 306,
		// Token: 0x0400B5B3 RID: 46515
		ReclaimResources = 308,
		// Token: 0x0400B5B4 RID: 46516
		CurrentRendererID,
		// Token: 0x0400B5B5 RID: 46517
		GpuVertexProcessing,
		// Token: 0x0400B5B6 RID: 46518
		GpuFragmentProcessing,
		// Token: 0x0400B5B7 RID: 46519
		HasDrawable = 314,
		// Token: 0x0400B5B8 RID: 46520
		MpsSwapsInFlight
	}
}
