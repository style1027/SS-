using System;
using Engine;

namespace Game
{
	// Token: 0x02000078 RID: 120
	public class GermaniumChunkBlock : ChunkBlock
	{
		// Token: 0x060002F7 RID: 759 RVA: 0x0001435C File Offset: 0x0001255C
		public GermaniumChunkBlock() : base(Matrix.CreateRotationX(3f) * Matrix.CreateRotationZ(2f), Matrix.CreateTranslation(0.875f, 0.25f, 0f), new Color(255, 255, 255), false)
		{
		}

		// Token: 0x0400016B RID: 363
		public const int Index = 149;
	}
}
