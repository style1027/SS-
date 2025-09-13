using System;
using Engine;

namespace Game
{
	// Token: 0x02000081 RID: 129
	public class GunpowderBlock : ChunkBlock
	{
		// Token: 0x06000316 RID: 790 RVA: 0x00014DB0 File Offset: 0x00012FB0
		public GunpowderBlock() : base(Matrix.CreateScale(0.75f) * Matrix.CreateRotationX(4f) * Matrix.CreateRotationZ(3f), Matrix.CreateScale(1f) * Matrix.CreateTranslation(0.0625f, 0.875f, 0f), new Color(255, 255, 255), false)
		{
		}

		// Token: 0x0400017A RID: 378
		public const int Index = 109;
	}
}
