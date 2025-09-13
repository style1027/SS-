using System;
using Engine;

namespace Game
{
	// Token: 0x02000309 RID: 777
	public abstract class MountedElectricElement : ElectricElement
	{
		// Token: 0x06001A30 RID: 6704 RVA: 0x000F2864 File Offset: 0x000F0A64
		public MountedElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000F2870 File Offset: 0x000F0A70
		public override void OnNeighborBlockChanged(CellFace cellFace, int neighborX, int neighborY, int neighborZ)
		{
			Point3 point = CellFace.FaceToPoint3(cellFace.Face);
			int x = cellFace.X - point.X;
			int y = cellFace.Y - point.Y;
			int z = cellFace.Z - point.Z;
			if (base.SubsystemElectricity.SubsystemTerrain.Terrain.IsCellValid(x, y, z))
			{
				int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
				Block block = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)];
				if ((!block.IsCollidable || block.IsFaceTransparent(base.SubsystemElectricity.SubsystemTerrain, cellFace.Face, cellValue)) && (cellFace.Face != 4 || !(block is FenceBlock)))
				{
					base.SubsystemElectricity.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, 0, false, false, null);
				}
			}
		}
	}
}
