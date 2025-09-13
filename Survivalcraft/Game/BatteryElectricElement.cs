using System;
using Engine;

namespace Game
{
	// Token: 0x02000274 RID: 628
	public class BatteryElectricElement : ElectricElement
	{
		// Token: 0x06001686 RID: 5766 RVA: 0x000D4390 File Offset: 0x000D2590
		public BatteryElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001687 RID: 5767 RVA: 0x000D439C File Offset: 0x000D259C
		public override float GetOutputVoltage(int face)
		{
			Point3 point = base.CellFaces[0].Point;
			return (float)BatteryBlock.GetVoltageLevel(Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z))) / 15f;
		}

		// Token: 0x06001688 RID: 5768 RVA: 0x000D43FC File Offset: 0x000D25FC
		public override void OnNeighborBlockChanged(CellFace cellFace, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y - 1, cellFace.Z);
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)];
			if (!block.IsCollidable || block.IsTransparent)
			{
				base.SubsystemElectricity.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, 0, false, false, null);
			}
		}
	}
}
