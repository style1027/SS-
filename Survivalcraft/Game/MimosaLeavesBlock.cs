using System;
using Engine;

namespace Game
{
	// Token: 0x020000B9 RID: 185
	public class MimosaLeavesBlock : DeciduousLeavesBlock
	{
		// Token: 0x060003D4 RID: 980 RVA: 0x0001826C File Offset: 0x0001646C
		public MimosaLeavesBlock() : base(0f, 0.25f, 0.54f, 0.85f, BlockColorsMap.MimosaLeavesColorsMap, new Color(192, 100, 0), new Color(192, 150, 0), 1.25f)
		{
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x000182BA File Offset: 0x000164BA
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (DeciduousLeavesBlock.GetSeason(Terrain.ExtractData(value)) == Season.Winter)
			{
				return 106;
			}
			return base.GetFaceTextureSlot(face, value);
		}

		// Token: 0x040001DB RID: 475
		public const int Index = 256;
	}
}
