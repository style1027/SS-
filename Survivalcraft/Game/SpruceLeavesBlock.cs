using System;
using Engine;

namespace Game
{
	// Token: 0x02000104 RID: 260
	public class SpruceLeavesBlock : EvergreenLeavesBlock
	{
		// Token: 0x0600055B RID: 1371 RVA: 0x0001EC85 File Offset: 0x0001CE85
		public override Color GetLeavesBlockColor(int value, Terrain terrain, int x, int y, int z)
		{
			return BlockColorsMap.SpruceLeavesColorsMap.Lookup(terrain, x, y, z);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x0001EC97 File Offset: 0x0001CE97
		public override Color GetLeavesItemColor(int value, DrawBlockEnvironmentData environmentData)
		{
			return BlockColorsMap.SpruceLeavesColorsMap.Lookup(environmentData);
		}

		// Token: 0x04000272 RID: 626
		public const int Index = 14;
	}
}
