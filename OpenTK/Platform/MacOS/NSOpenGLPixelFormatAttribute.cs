using System;

namespace OpenTK.Platform.MacOS
{
	// Token: 0x02000B27 RID: 2855
	internal enum NSOpenGLPixelFormatAttribute
	{
		// Token: 0x0400B57F RID: 46463
		AllRenderers = 1,
		// Token: 0x0400B580 RID: 46464
		TrippleBuffer = 3,
		// Token: 0x0400B581 RID: 46465
		DoubleBuffer = 5,
		// Token: 0x0400B582 RID: 46466
		Stereo,
		// Token: 0x0400B583 RID: 46467
		AuxBuffers,
		// Token: 0x0400B584 RID: 46468
		ColorSize,
		// Token: 0x0400B585 RID: 46469
		AlphaSize = 11,
		// Token: 0x0400B586 RID: 46470
		DepthSize,
		// Token: 0x0400B587 RID: 46471
		StencilSize,
		// Token: 0x0400B588 RID: 46472
		AccumSize,
		// Token: 0x0400B589 RID: 46473
		MinimumPolicy = 51,
		// Token: 0x0400B58A RID: 46474
		MaximumPolicy,
		// Token: 0x0400B58B RID: 46475
		OffScreen,
		// Token: 0x0400B58C RID: 46476
		FullScreen,
		// Token: 0x0400B58D RID: 46477
		SampleBuffers,
		// Token: 0x0400B58E RID: 46478
		Samples,
		// Token: 0x0400B58F RID: 46479
		AuxDepthStencil,
		// Token: 0x0400B590 RID: 46480
		ColorFloat,
		// Token: 0x0400B591 RID: 46481
		Multisample,
		// Token: 0x0400B592 RID: 46482
		Supersample,
		// Token: 0x0400B593 RID: 46483
		SampleAlpha,
		// Token: 0x0400B594 RID: 46484
		RendererID = 70,
		// Token: 0x0400B595 RID: 46485
		SingleRenderer,
		// Token: 0x0400B596 RID: 46486
		NoRecovery,
		// Token: 0x0400B597 RID: 46487
		Accelerated,
		// Token: 0x0400B598 RID: 46488
		ClosestPolicy,
		// Token: 0x0400B599 RID: 46489
		[Obsolete]
		Robust,
		// Token: 0x0400B59A RID: 46490
		BackingStore,
		// Token: 0x0400B59B RID: 46491
		[Obsolete]
		MPSafe = 78,
		// Token: 0x0400B59C RID: 46492
		Window = 80,
		// Token: 0x0400B59D RID: 46493
		[Obsolete]
		MultiScreen,
		// Token: 0x0400B59E RID: 46494
		Compliant = 83,
		// Token: 0x0400B59F RID: 46495
		ScreenMask,
		// Token: 0x0400B5A0 RID: 46496
		PixelBuffer = 90,
		// Token: 0x0400B5A1 RID: 46497
		RemotePixelBuffer,
		// Token: 0x0400B5A2 RID: 46498
		AllowOfflineRenderers = 96,
		// Token: 0x0400B5A3 RID: 46499
		AcceleratedCompute,
		// Token: 0x0400B5A4 RID: 46500
		OpenGLProfile = 99,
		// Token: 0x0400B5A5 RID: 46501
		VirtualScreenCount = 128
	}
}
