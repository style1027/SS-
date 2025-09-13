using System;
using Engine;

namespace Game
{
	// Token: 0x020000C4 RID: 196
	public class OakLeavesBlock : DeciduousLeavesBlock
	{
		// Token: 0x06000409 RID: 1033 RVA: 0x00018EA0 File Offset: 0x000170A0
		public OakLeavesBlock() : base(0f, 0.25f, 0.54f, 0.85f, BlockColorsMap.OakLeavesColorsMap, new Color(230, 80, 0), new Color(255, 130, 20), 2f)
		{
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00018EF0 File Offset: 0x000170F0
		public override int GetFaceTextureSlot(int face, int value)
		{
			Season season = DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(value));
			if (season == Season.Winter)
			{
				return 106;
			}
			if (season != Season.Spring)
			{
				return base.GetFaceTextureSlot(face, value);
			}
			return 107;
		}

		// Token: 0x040001F0 RID: 496
		public const int Index = 12;
	}
}
