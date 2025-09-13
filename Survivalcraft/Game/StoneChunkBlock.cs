using System;
using Engine;

namespace Game
{
	// Token: 0x0200010E RID: 270
	public class StoneChunkBlock : ChunkBlock
	{
		// Token: 0x0600058C RID: 1420 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		public StoneChunkBlock() : base(Matrix.CreateScale(0.75f) * Matrix.CreateRotationX(0f) * Matrix.CreateRotationZ(1f), Matrix.CreateScale(0.75f) * Matrix.CreateTranslation(0.1875f, 0.0625f, 0f), new Color(255, 255, 255), true)
		{
		}

		// Token: 0x04000288 RID: 648
		public const int Index = 79;
	}
}
