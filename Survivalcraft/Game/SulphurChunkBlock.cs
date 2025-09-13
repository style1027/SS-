using System;
using Engine;

namespace Game
{
	// Token: 0x02000115 RID: 277
	public class SulphurChunkBlock : ChunkBlock
	{
		// Token: 0x06000597 RID: 1431 RVA: 0x00020D18 File Offset: 0x0001EF18
		public SulphurChunkBlock() : base(Matrix.CreateRotationX(2f) * Matrix.CreateRotationZ(1f), Matrix.CreateTranslation(0.0625f, 0.4375f, 0f), new Color(255, 255, 140), true)
		{
		}

		// Token: 0x04000290 RID: 656
		public const int Index = 103;
	}
}
