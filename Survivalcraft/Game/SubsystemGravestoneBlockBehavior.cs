using System;

namespace Game
{
	// Token: 0x020001D9 RID: 473
	public class SubsystemGravestoneBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0008BB3A File Offset: 0x00089D3A
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					189
				};
			}
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0008BB4C File Offset: 0x00089D4C
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}
	}
}
