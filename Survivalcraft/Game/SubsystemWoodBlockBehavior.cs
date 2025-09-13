using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200020F RID: 527
	public class SubsystemWoodBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x000A42BA File Offset: 0x000A24BA
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x000A42C2 File Offset: 0x000A24C2
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x000A42C8 File Offset: 0x000A24C8
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			if (this.m_subsystemGameInfo.WorldSettings.EnvironmentBehaviorMode != EnvironmentBehaviorMode.Living || this.m_leavesToCheck.Count >= 5000 || !(BlocksManager.Blocks[Terrain.ExtractContents(value)] is WoodBlock))
			{
				return;
			}
			int num = x - 3;
			int num2 = MathUtils.Max(y - 3, 0);
			int num3 = z - 3;
			int num4 = x + 3;
			int num5 = MathUtils.Min(y + 3, 255);
			int num6 = z + 3;
			for (int i = num; i <= num4; i++)
			{
				for (int j = num3; j <= num6; j++)
				{
					TerrainChunk chunkAtCell = base.SubsystemTerrain.Terrain.GetChunkAtCell(i, j);
					if (chunkAtCell != null)
					{
						int num7 = TerrainChunk.CalculateCellIndex(i & 15, 0, j & 15);
						for (int k = num2; k <= num5; k++)
						{
							int num8 = Terrain.ExtractContents(chunkAtCell.GetCellValueFast(num7 + k));
							if (num8 != 0 && BlocksManager.Blocks[num8] is LeavesBlock24)
							{
								this.m_leavesToCheck.Add(new Point3(i, k, j));
							}
						}
					}
				}
			}
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x000A43E4 File Offset: 0x000A25E4
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			int num = chunk.Origin.X - 16;
			int num2 = chunk.Origin.Y - 16;
			int num3 = chunk.Origin.X + 32;
			int num4 = chunk.Origin.Y + 32;
			List<Point3> list = new List<Point3>();
			foreach (Point3 item in this.m_leavesToCheck)
			{
				if (item.X >= num && item.X < num3 && item.Z >= num2 && item.Z < num4)
				{
					list.Add(item);
				}
			}
			foreach (Point3 item2 in list)
			{
				this.DecayLeavesIfNeeded(item2);
			}
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x000A44E8 File Offset: 0x000A26E8
		public void Update(float dt)
		{
			if (this.m_leavesToCheck.Count <= 0 || !this.m_subsystemTime.PeriodicGameTimeEvent(20.0, 0.0))
			{
				return;
			}
			int num = MathUtils.Min(MathUtils.Max((int)((float)this.m_leavesToCheck.Count * 0.1f), 10), 200);
			int i = 0;
			while (i < num && this.m_leavesToCheck.Count > 0)
			{
				this.DecayLeavesIfNeeded(this.m_leavesToCheck.First<Point3>());
				i++;
			}
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x000A4574 File Offset: 0x000A2774
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			string value = valuesDictionary.GetValue<string>("LeavesToCheck");
			Point3[] array = HumanReadableConverter.ValuesListFromString<Point3>(';', value);
			foreach (Point3 item in array)
			{
				this.m_leavesToCheck.Add(item);
			}
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x000A45E8 File Offset: 0x000A27E8
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			string value = HumanReadableConverter.ValuesListToString<Point3>(';', this.m_leavesToCheck.ToArray<Point3>());
			valuesDictionary.SetValue<string>("LeavesToCheck", value);
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x000A461C File Offset: 0x000A281C
		public void DecayLeavesIfNeeded(Point3 p)
		{
			this.m_leavesToCheck.Remove(p);
			if (!(BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(p.X, p.Y, p.Z)] is LeavesBlock24))
			{
				return;
			}
			bool flag = false;
			int num = p.X - 3;
			int num2 = MathUtils.Max(p.Y - 3, 0);
			int num3 = p.Z - 3;
			int num4 = p.X + 3;
			int num5 = MathUtils.Min(p.Y + 3, 255);
			int num6 = p.Z + 3;
			for (int i = num; i <= num4; i++)
			{
				for (int j = num3; j <= num6; j++)
				{
					TerrainChunk chunkAtCell = base.SubsystemTerrain.Terrain.GetChunkAtCell(i, j);
					if (chunkAtCell != null)
					{
						int num7 = TerrainChunk.CalculateCellIndex(i & 15, 0, j & 15);
						for (int num8 = num2; num8 <= num5; num8++)
						{
							int num9 = Terrain.ExtractContents(chunkAtCell.GetCellValueFast(num7 + num8));
							if (num9 != 0 && BlocksManager.Blocks[num9] is WoodBlock)
							{
								flag = true;
								goto IL_119;
							}
						}
					}
				}
			}
			IL_119:
			if (!flag)
			{
				base.SubsystemTerrain.ChangeCell(p.X, p.Y, p.Z, 0, true, null);
			}
		}

		// Token: 0x040009E1 RID: 2529
		public const int m_radius = 3;

		// Token: 0x040009E2 RID: 2530
		public const int m_maxLeavesToCheck = 5000;

		// Token: 0x040009E3 RID: 2531
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040009E4 RID: 2532
		public SubsystemTime m_subsystemTime;

		// Token: 0x040009E5 RID: 2533
		public HashSet<Point3> m_leavesToCheck = new HashSet<Point3>();
	}
}
