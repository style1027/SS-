using System;
using Engine;

namespace Game
{
	// Token: 0x02000316 RID: 790
	public class Particle
	{
		// Token: 0x040011F3 RID: 4595
		public bool IsActive;

		// Token: 0x040011F4 RID: 4596
		public Vector3 Position;

		// Token: 0x040011F5 RID: 4597
		public Vector2 Size;

		// Token: 0x040011F6 RID: 4598
		public Vector3 Right;

		// Token: 0x040011F7 RID: 4599
		public Vector3 Up;

		// Token: 0x040011F8 RID: 4600
		public float Rotation;

		// Token: 0x040011F9 RID: 4601
		public Color Color;

		// Token: 0x040011FA RID: 4602
		public int TextureSlot;

		// Token: 0x040011FB RID: 4603
		public bool UseAdditiveBlending;

		// Token: 0x040011FC RID: 4604
		public bool FlipX;

		// Token: 0x040011FD RID: 4605
		public bool FlipY;

		// Token: 0x040011FE RID: 4606
		public ParticleBillboardingMode BillboardingMode;
	}
}
