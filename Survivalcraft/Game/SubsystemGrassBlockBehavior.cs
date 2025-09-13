using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D7 RID: 471
	public class SubsystemGrassBlockBehavior : SubsystemPollableBlockBehavior, IUpdateable
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0008B407 File Offset: 0x00089607
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					8
				};
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0008B413 File Offset: 0x00089613
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0008B418 File Offset: 0x00089618
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			if (Terrain.ExtractData(value) != 0 || this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode != EnvironmentBehaviorMode.Living)
			{
				return;
			}
			int num = Terrain.ExtractLight(base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z));
			if (num == 0)
			{
				this.m_toUpdate[new Point3(x, y, z)] = Terrain.ReplaceContents(value, 8);
			}
			if (num < 13)
			{
				return;
			}
			for (int i = x - 1; i <= x + 1; i++)
			{
				for (int j = z - 1; j <= z + 1; j++)
				{
					for (int k = y - 2; k <= y + 1; k++)
					{
						int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(i, k, j);
						if (Terrain.ExtractContents(cellValue) == 2)
						{
							int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(i, k + 1, j);
							if (!this.KillsGrassIfOnTopOfIt(cellValue2) && Terrain.ExtractLight(cellValue2) >= 13 && this.m_random.Float(0f, 1f) < 0.1f)
							{
								int num2 = Terrain.ReplaceContents(cellValue, 8);
								this.m_toUpdate[new Point3(i, k, j)] = num2;
								if (Terrain.ExtractContents(cellValue2) == 0)
								{
									int temperature = base.SubsystemTerrain.Terrain.GetTemperature(i, j);
									int humidity = base.SubsystemTerrain.Terrain.GetHumidity(i, j);
									int num3 = PlantsManager.GenerateRandomPlantValue(this.m_random, num2, temperature, humidity, k + 1);
									if (num3 != 0)
									{
										this.m_toUpdate[new Point3(i, k + 1, j)] = num3;
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0008B5B8 File Offset: 0x000897B8
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z);
			if (Terrain.ExtractContents(cellValue) == 61)
			{
				int cellValueFast = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z);
				cellValueFast = Terrain.ReplaceData(cellValueFast, 1);
				base.SubsystemTerrain.ChangeCell(x, y, z, cellValueFast, true, null);
			}
			else
			{
				int cellValueFast2 = base.SubsystemTerrain.Terrain.GetCellValueFast(x, y, z);
				cellValueFast2 = Terrain.ReplaceData(cellValueFast2, 0);
				base.SubsystemTerrain.ChangeCell(x, y, z, cellValueFast2, true, null);
			}
			if (this.KillsGrassIfOnTopOfIt(cellValue))
			{
				base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(2, 0, 0), true, null);
			}
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0008B662 File Offset: 0x00089862
		public override void OnExplosion(int value, int x, int y, int z, float damage)
		{
			if (damage > BlocksManager.Blocks[8].ExplosionResilience * SubsystemExplosions.m_random.Float(0f, 1f))
			{
				base.SubsystemTerrain.ChangeCell(x, y, z, Terrain.MakeBlockValue(2, 0, 0), true, null);
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0008B6A2 File Offset: 0x000898A2
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			base.Load(valuesDictionary);
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0008B6D0 File Offset: 0x000898D0
		public void NetUpdate()
		{
			foreach (KeyValuePair<Point3, int> item in this.m_toUpdate)
			{
				if (Terrain.ExtractContents(item.Value) == 8)
				{
					if (base.SubsystemTerrain.Terrain.GetCellContents(item.Key.X, item.Key.Y, item.Key.Z) != 2)
					{
						continue;
					}
				}
				else
				{
					int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(item.Key.X, item.Key.Y - 1, item.Key.Z);
					if ((cellContents != 8 && cellContents != 2) || base.SubsystemTerrain.Terrain.GetCellContents(item.Key.X, item.Key.Y, item.Key.Z) != 0)
					{
						continue;
					}
				}
				base.SubsystemTerrain.ChangeCell(item.Key.X, item.Key.Y, item.Key.Z, item.Value, true, null);
			}
			this.m_toUpdate.Clear();
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0008B834 File Offset: 0x00089A34
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(60.0, 0.0) && CommonLib.WorkType == WorkType.Server)
			{
				this.NetUpdate();
			}
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0008B86C File Offset: 0x00089A6C
		public bool KillsGrassIfOnTopOfIt(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return block is FluidBlock || (!block.IsFaceTransparent(base.SubsystemTerrain, 5, value) && block.IsCollidable);
		}

		// Token: 0x04000841 RID: 2113
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000842 RID: 2114
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000843 RID: 2115
		public Dictionary<Point3, int> m_toUpdate = new Dictionary<Point3, int>();

		// Token: 0x04000844 RID: 2116
		public Game.Random m_random = new Game.Random();
	}
}
