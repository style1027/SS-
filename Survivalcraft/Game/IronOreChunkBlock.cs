using System;
using Engine;

namespace Game
{
	// Token: 0x02000097 RID: 151
	public class IronOreChunkBlock : ChunkBlock
	{
		// Token: 0x06000351 RID: 849 RVA: 0x00015A08 File Offset: 0x00013C08
		public IronOreChunkBlock() : base(Matrix.CreateRotationX(0f) * Matrix.CreateRotationZ(2f), Matrix.CreateTranslation(0.9375f, 0.1875f, 0f), new Color(136, 74, 36), false)
		{
		}

		// Token: 0x0400019B RID: 411
		public const int Index = 249;
	}
}
