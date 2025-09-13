using System;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x020001B8 RID: 440
	public class SubsystemBottomSuckerBlockBehavior : SubsystemInWaterBlockBehavior
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000757A3 File Offset: 0x000739A3
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x000757AC File Offset: 0x000739AC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			base.OnNeighborBlockChanged(x, y, z, neighborX, neighborY, neighborZ);
			int face = BottomSuckerBlock.GetFace(Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z)));
			Point3 point = CellFace.FaceToPoint3(CellFace.OppositeFace(face));
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x + point.X, y + point.Y, z + point.Z);
			if (!this.IsSupport(cellValue, face))
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00075838 File Offset: 0x00073A38
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			if (Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z)) == 226 && CommonLib.WorkType != WorkType.Client)
			{
				ComponentCreature componentCreature = componentBody.Entity.FindComponent<ComponentCreature>();
				if (componentCreature == null)
				{
					return;
				}
				componentCreature.ComponentHealth.Injure(0.01f * MathUtils.Abs(velocity), null, false, "Spiked by a sea creature");
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000758A8 File Offset: 0x00073AA8
		public bool IsSupport(int value, int face)
		{
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
			return block.IsCollidable && !block.IsFaceTransparent(base.SubsystemTerrain, CellFace.OppositeFace(face), value);
		}
	}
}
