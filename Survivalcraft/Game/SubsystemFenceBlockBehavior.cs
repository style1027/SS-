using System;

namespace Game
{
	// Token: 0x020001CD RID: 461
	public class SubsystemFenceBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x000860B5 File Offset: 0x000842B5
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x000860C0 File Offset: 0x000842C0
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			this.UpdateVariant(cellValue, x, y, z);
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x000860EB File Offset: 0x000842EB
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.UpdateVariant(value, x, y, z);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x000860FC File Offset: 0x000842FC
		public void UpdateVariant(int value, int x, int y, int z)
		{
			int num = Terrain.ExtractContents(value);
			FenceBlock fenceBlock = BlocksManager.Blocks[num] as FenceBlock;
			if (fenceBlock != null)
			{
				int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x + 1, y, z);
				int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x - 1, y, z);
				int cellValue3 = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z + 1);
				int cellValue4 = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z - 1);
				int num2 = 0;
				if (fenceBlock.ShouldConnectTo(cellValue))
				{
					num2++;
				}
				if (fenceBlock.ShouldConnectTo(cellValue2))
				{
					num2 += 2;
				}
				if (fenceBlock.ShouldConnectTo(cellValue3))
				{
					num2 += 4;
				}
				if (fenceBlock.ShouldConnectTo(cellValue4))
				{
					num2 += 8;
				}
				int data = Terrain.ExtractData(value);
				int value2 = Terrain.ReplaceData(value, FenceBlock.SetVariant(data, num2));
				base.SubsystemTerrain.ChangeCell(x, y, z, value2, true, null);
			}
		}
	}
}
