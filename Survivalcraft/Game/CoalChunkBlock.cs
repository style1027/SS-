using System;
using Engine;

namespace Game
{
	// Token: 0x02000037 RID: 55
	public class CoalChunkBlock : ChunkBlock
	{
		// Token: 0x06000194 RID: 404 RVA: 0x0000D410 File Offset: 0x0000B610
		public CoalChunkBlock() : base(Matrix.CreateRotationX(1f) * Matrix.CreateRotationZ(2f), Matrix.CreateTranslation(0.875f, 0.1875f, 0f), new Color(255, 255, 255), false)
		{
		}

		// Token: 0x040000DC RID: 220
		public const int Index = 22;
	}
}
