using System;

namespace Engine.Graphics
{
	// Token: 0x02000149 RID: 329
	public enum TextureFilterMode
	{
		// Token: 0x040005A5 RID: 1445
		Point,
		// Token: 0x040005A6 RID: 1446
		Linear,
		// Token: 0x040005A7 RID: 1447
		Anisotropic,
		// Token: 0x040005A8 RID: 1448
		PointMipLinear,
		// Token: 0x040005A9 RID: 1449
		LinearMipPoint,
		// Token: 0x040005AA RID: 1450
		MinPointMagLinearMipPoint,
		// Token: 0x040005AB RID: 1451
		MinPointMagLinearMipLinear,
		// Token: 0x040005AC RID: 1452
		MinLinearMagPointMipPoint,
		// Token: 0x040005AD RID: 1453
		MinLinearMagPointMipLinear
	}
}
