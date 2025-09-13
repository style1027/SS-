using System;
using Engine;

namespace Game
{
	// Token: 0x0200007A RID: 122
	public class GermaniumOreChunkBlock : ChunkBlock
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x000143BC File Offset: 0x000125BC
		public GermaniumOreChunkBlock() : base(Matrix.CreateRotationX(-1f) * Matrix.CreateRotationZ(1f), Matrix.CreateTranslation(0.0625f, 0.4375f, 0f), new Color(204, 181, 162), false)
		{
		}

		// Token: 0x0400016D RID: 365
		public const int Index = 250;
	}
}
