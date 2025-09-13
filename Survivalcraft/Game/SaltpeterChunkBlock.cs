using System;
using Engine;

namespace Game
{
	// Token: 0x020000EC RID: 236
	public class SaltpeterChunkBlock : ChunkBlock
	{
		// Token: 0x060004E0 RID: 1248 RVA: 0x0001CA48 File Offset: 0x0001AC48
		public SaltpeterChunkBlock() : base(Matrix.CreateRotationX(1f) * Matrix.CreateRotationZ(0f), Matrix.CreateTranslation(0.0625f, 0.4375f, 0f), new Color(255, 255, 255), false)
		{
		}

		// Token: 0x04000242 RID: 578
		public const int Index = 102;
	}
}
