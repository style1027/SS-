using System;
using Engine;

namespace Game
{
	// Token: 0x020000B0 RID: 176
	public class MalachiteChunkBlock : ChunkBlock
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x00017FB8 File Offset: 0x000161B8
		public MalachiteChunkBlock() : base(Matrix.CreateRotationX(2f) * Matrix.CreateRotationZ(3f), Matrix.CreateTranslation(0.1875f, 0.6875f, 0f), new Color(255, 255, 255), false)
		{
		}

		// Token: 0x040001D1 RID: 465
		public const int Index = 43;
	}
}
