using System;
using Engine;

namespace Game
{
	// Token: 0x020001DF RID: 479
	public class SubsystemLadderBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0008C455 File Offset: 0x0008A655
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					59,
					213
				};
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x0008C46C File Offset: 0x0008A66C
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int face = LadderBlock.GetFace(Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z)));
			Point3 point = CellFace.FaceToPoint3(face);
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x - point.X, y - point.Y, z - point.Z);
			int num = Terrain.ExtractContents(cellValue);
			if (BlocksManager.Blocks[num].IsFaceTransparent(base.SubsystemTerrain, face, cellValue))
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}
	}
}
