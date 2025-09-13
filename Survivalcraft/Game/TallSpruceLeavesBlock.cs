using System;
using Engine;

namespace Game
{
	// Token: 0x02000119 RID: 281
	public class TallSpruceLeavesBlock : EvergreenLeavesBlock
	{
		// Token: 0x060005B0 RID: 1456 RVA: 0x00021374 File Offset: 0x0001F574
		public override Color GetLeavesBlockColor(int value, Terrain terrain, int x, int y, int z)
		{
			return BlockColorsMap.TallSpruceLeavesColorsMap.Lookup(terrain, x, y, z);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00021386 File Offset: 0x0001F586
		public override Color GetLeavesItemColor(int value, DrawBlockEnvironmentData environmentData)
		{
			return BlockColorsMap.TallSpruceLeavesColorsMap.Lookup(environmentData);
		}

		// Token: 0x04000297 RID: 663
		public const int Index = 225;
	}
}
