using System;
using Engine;

namespace Game
{
	// Token: 0x0200001C RID: 28
	public class BirchLeavesBlock : DeciduousLeavesBlock
	{
		// Token: 0x0600011E RID: 286 RVA: 0x0000B16C File Offset: 0x0000936C
		public BirchLeavesBlock() : base(0.95f, 0.1f, 0.5f, 0.83f, BlockColorsMap.BirchLeavesColorsMap, new Color(220, 170, 30), new Color(255, 230, 70), 1.25f)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000B1BF File Offset: 0x000093BF
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(value)) == Season.Winter)
			{
				return 106;
			}
			return base.GetFaceTextureSlot(face, value);
		}

		// Token: 0x040000A5 RID: 165
		public const int Index = 13;
	}
}
