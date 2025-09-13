using System;

namespace OpenTK.Graphics.OpenGL
{
	// Token: 0x02000483 RID: 1155
	public enum TextureMinFilter
	{
		// Token: 0x040042A7 RID: 17063
		Nearest = 9728,
		// Token: 0x040042A8 RID: 17064
		Linear,
		// Token: 0x040042A9 RID: 17065
		NearestMipmapNearest = 9984,
		// Token: 0x040042AA RID: 17066
		LinearMipmapNearest,
		// Token: 0x040042AB RID: 17067
		NearestMipmapLinear,
		// Token: 0x040042AC RID: 17068
		LinearMipmapLinear,
		// Token: 0x040042AD RID: 17069
		Filter4Sgis = 33094,
		// Token: 0x040042AE RID: 17070
		LinearClipmapLinearSgix = 33136,
		// Token: 0x040042AF RID: 17071
		PixelTexGenQCeilingSgix = 33156,
		// Token: 0x040042B0 RID: 17072
		PixelTexGenQRoundSgix,
		// Token: 0x040042B1 RID: 17073
		PixelTexGenQFloorSgix,
		// Token: 0x040042B2 RID: 17074
		NearestClipmapNearestSgix = 33869,
		// Token: 0x040042B3 RID: 17075
		NearestClipmapLinearSgix,
		// Token: 0x040042B4 RID: 17076
		LinearClipmapNearestSgix
	}
}
