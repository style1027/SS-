using System;
using Engine;

namespace Game
{
	// Token: 0x02000020 RID: 32
	public abstract class BottomSuckerBlock : WaterBlock
	{
		// Token: 0x06000129 RID: 297 RVA: 0x0000B3B4 File Offset: 0x000095B4
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Point3 point = raycastResult.CellFace.Point + CellFace.FaceToPoint3(raycastResult.CellFace.Face);
			int cellValue = subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
			int num = Terrain.ExtractContents(cellValue);
			int data = Terrain.ExtractData(cellValue);
			Block obj = BlocksManager.Blocks[num];
			int face = Time.FrameIndex % 4;
			if (obj is WaterBlock)
			{
				return new BlockPlacementData
				{
					CellFace = raycastResult.CellFace,
					Value = Terrain.MakeBlockValue(this.BlockIndex, 0, BottomSuckerBlock.SetSubvariant(BottomSuckerBlock.SetFace(data, raycastResult.CellFace.Face), face))
				};
			}
			return default(BlockPlacementData);
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000B47A File Offset: 0x0000967A
		public static int GetFace(int data)
		{
			return data >> 8 & 7;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000B481 File Offset: 0x00009681
		public static int SetFace(int data, int face)
		{
			return (data & -1793) | (face & 7) << 8;
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000B490 File Offset: 0x00009690
		public static int GetSubvariant(int data)
		{
			return data >> 11 & 3;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000B498 File Offset: 0x00009698
		public static int SetSubvariant(int data, int face)
		{
			return (data & -6145) | (face & 3) << 11;
		}
	}
}
