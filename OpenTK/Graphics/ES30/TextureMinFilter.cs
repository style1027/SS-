using System;

namespace OpenTK.Graphics.ES30
{
	// Token: 0x020008B8 RID: 2232
	public enum TextureMinFilter
	{
		// Token: 0x04008E55 RID: 36437
		Nearest = 9728,
		// Token: 0x04008E56 RID: 36438
		Linear,
		// Token: 0x04008E57 RID: 36439
		NearestMipmapNearest = 9984,
		// Token: 0x04008E58 RID: 36440
		LinearMipmapNearest,
		// Token: 0x04008E59 RID: 36441
		NearestMipmapLinear,
		// Token: 0x04008E5A RID: 36442
		LinearMipmapLinear,
		// Token: 0x04008E5B RID: 36443
		Filter4Sgis = 33094,
		// Token: 0x04008E5C RID: 36444
		LinearClipmapLinearSgix = 33136,
		// Token: 0x04008E5D RID: 36445
		PixelTexGenQCeilingSgix = 33156,
		// Token: 0x04008E5E RID: 36446
		PixelTexGenQRoundSgix,
		// Token: 0x04008E5F RID: 36447
		PixelTexGenQFloorSgix,
		// Token: 0x04008E60 RID: 36448
		NearestClipmapNearestSgix = 33869,
		// Token: 0x04008E61 RID: 36449
		NearestClipmapLinearSgix,
		// Token: 0x04008E62 RID: 36450
		LinearClipmapNearestSgix
	}
}
