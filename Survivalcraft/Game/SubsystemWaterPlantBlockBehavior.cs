using System;

namespace Game
{
	// Token: 0x0200020C RID: 524
	public class SubsystemWaterPlantBlockBehavior : SubsystemInWaterBlockBehavior
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x000A29A1 File Offset: 0x000A0BA1
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x000A29AC File Offset: 0x000A0BAC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			base.OnNeighborBlockChanged(x, y, z, neighborX, neighborY, neighborZ);
			int num = Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z));
			int num2 = Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z));
			if (num2 != 2 && num2 != 7 && num2 != 72 && num2 != num)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}
	}
}
