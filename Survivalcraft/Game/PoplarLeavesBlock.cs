using System;
using Engine;

namespace Game
{
	// Token: 0x020000D1 RID: 209
	public class PoplarLeavesBlock : DeciduousLeavesBlock
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x0001A784 File Offset: 0x00018984
		public PoplarLeavesBlock() : base(0.97f, 0.17f, 0.52f, 0.84f, BlockColorsMap.PoplarLeavesColorsMap, new Color(220, 130, 20), new Color(255, 190, 60), 1.5f)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001A7D8 File Offset: 0x000189D8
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

		// Token: 0x0400020B RID: 523
		public const int Index = 263;
	}
}
