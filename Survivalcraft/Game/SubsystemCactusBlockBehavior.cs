using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BC RID: 444
	public class SubsystemCactusBlockBehavior : SubsystemPollableBlockBehavior, IUpdateable
	{
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0007679A File Offset: 0x0007499A
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					127
				};
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000767A7 File Offset: 0x000749A7
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x000767AC File Offset: 0x000749AC
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (cellContents != 7 && cellContents != 127)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000767EC File Offset: 0x000749EC
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode != EnvironmentBehaviorMode.Living)
			{
				return;
			}
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z);
			if (Terrain.ExtractContents(cellValue) == 0 && Terrain.ExtractLight(cellValue) >= 12)
			{
				int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
				int cellContents2 = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 2, z);
				if ((cellContents != 127 || cellContents2 != 127) && this.m_random.Float(0f, 1f) < 0.25f)
				{
					this.m_toUpdate[new Point3(x, y + 1, z)] = Terrain.MakeBlockValue(127, 0, 0);
				}
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x000768A8 File Offset: 0x00074AA8
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			ComponentCreature creature = componentBody.Entity.FindComponent<ComponentCreature>();
			if (creature != null)
			{
				string cuase = "被仙人掌刺入";
				float amount = 0.01f * MathUtils.Abs(velocity);
				if (CommonLib.WorkType != WorkType.Client)
				{
					creature.ComponentHealth.Injure(amount, null, false, cuase);
					return;
				}
				CommonLib.Net.QueuePackage(new ComponentHealthPackage(creature.ComponentHealth, null, amount, cuase, false, true, ComponentHealthPackage.RequestInjureType.Cactus));
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0007690A File Offset: 0x00074B0A
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			base.Load(valuesDictionary);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00076938 File Offset: 0x00074B38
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

		// Token: 0x04000781 RID: 1921
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000782 RID: 1922
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000783 RID: 1923
		public Dictionary<Point3, int> m_toUpdate = new Dictionary<Point3, int>();

		// Token: 0x04000784 RID: 1924
		public Game.Random m_random = new Game.Random();
	}
}
