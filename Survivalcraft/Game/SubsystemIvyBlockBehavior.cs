using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001DE RID: 478
	public class SubsystemIvyBlockBehavior : SubsystemPollableBlockBehavior, IUpdateable
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000E1C RID: 3612 RVA: 0x0008C203 File Offset: 0x0008A403
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x0008C206 File Offset: 0x0008A406
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0008C210 File Offset: 0x0008A410
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(60.0, 0.0))
			{
				foreach (KeyValuePair<Point3, int> item in this.m_toUpdate)
				{
					if (base.SubsystemTerrain.Terrain.GetCellContents(item.Key.X, item.Key.Y, item.Key.Z) == 0)
					{
						base.SubsystemTerrain.ChangeCell(item.Key.X, item.Key.Y, item.Key.Z, item.Value, true, null);
					}
				}
				this.m_toUpdate.Clear();
			}
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0008C2F8 File Offset: 0x0008A4F8
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int face = IvyBlock.GetFace(Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z)));
			bool flag = false;
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z);
			if (Terrain.ExtractContents(cellValue) == 197 && IvyBlock.GetFace(Terrain.ExtractData(cellValue)) == face)
			{
				flag = true;
			}
			if (!flag)
			{
				Point3 point = CellFace.FaceToPoint3(face);
				int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x + point.X, y + point.Y, z + point.Z);
				if (!BlocksManager.Blocks[Terrain.ExtractContents(cellValue2)].IsCollidable)
				{
					base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, true, false, null);
				}
			}
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x0008C3B4 File Offset: 0x0008A5B4
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_random.Float(0f, 1f) < 0.5f && !IvyBlock.IsGrowthStopCell(x, y, z) && Terrain.ExtractContents(base.SubsystemTerrain.Terrain.GetCellValue(x, y - 1, z)) == 0)
			{
				this.m_toUpdate[new Point3(x, y - 1, z)] = value;
			}
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0008C41C File Offset: 0x0008A61C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
		}

		// Token: 0x0400084D RID: 2125
		public SubsystemTime m_subsystemTime;

		// Token: 0x0400084E RID: 2126
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400084F RID: 2127
		public Dictionary<Point3, int> m_toUpdate = new Dictionary<Point3, int>();
	}
}
