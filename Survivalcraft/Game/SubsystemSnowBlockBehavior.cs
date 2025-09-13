using System;

namespace Game
{
	// Token: 0x020001FC RID: 508
	public class SubsystemSnowBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x0009D247 File Offset: 0x0009B447
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					61
				};
			}
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0009D254 File Offset: 0x0009B454
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			if (!SubsystemSnowBlockBehavior.CanSupportSnow(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z)))
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0009D290 File Offset: 0x0009B490
		public static bool CanBeReplacedBySnow(int value)
		{
			int num = Terrain.ExtractContents(value);
			return BlocksManager.Blocks[num] is FallenLeavesBlock;
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0009D2B4 File Offset: 0x0009B4B4
		public static bool CanSupportSnow(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return !block.IsTransparent || block is LeavesBlock24;
		}
	}
}
