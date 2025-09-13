using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000175 RID: 373
	public class SubsystemDeciduousLeavesBlockBehavior : SubsystemPollableBlockBehavior, IUpdateable
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000313B7 File Offset: 0x0002F5B7
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x000313BF File Offset: 0x0002F5BF
		UpdateOrder IUpdateable.UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000313C4 File Offset: 0x0002F5C4
		public void CreateFallenLeaves(Point3 p, bool applyImmediately)
		{
			int? num = null;
			while (p.Y >= 1 && p.Y < 256)
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(p.X, p.Y, p.Z);
				if (num != null)
				{
					if (SubsystemFallenLeavesBlockBehavior.CanSupportFallenLeaves(cellValue) && SubsystemFallenLeavesBlockBehavior.CanBeReplacedByFallenLeaves(num.Value))
					{
						this.m_subsystemCellChangeQueue.QueueCellChange(p.X, p.Y + 1, p.Z, Terrain.MakeBlockValue(261), applyImmediately);
						return;
					}
					if (SubsystemFallenLeavesBlockBehavior.StopsFallenLeaves(cellValue))
					{
						break;
					}
				}
				num = new int?(cellValue);
				p.Y--;
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00031480 File Offset: 0x0002F680
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.UpdateTimeOfYear(value, x, y, z, true);
			this.QueueLeafParticles(value, x, y, z);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00031499 File Offset: 0x0002F699
		public override void OnPoll(int value, int x, int y, int z, int pollPass)
		{
			this.UpdateTimeOfYear(value, x, y, z, false);
			this.QueueLeafParticles(value, x, y, z);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000314B4 File Offset: 0x0002F6B4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSeasons = base.Project.FindSubsystem<SubsystemSeasons>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemGameWidgets = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemCellChangeQueue = base.Project.FindSubsystem<SubsystemCellChangeQueue>(true);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00031548 File Offset: 0x0002F748
		void IUpdateable.Update(float dt)
		{
			if (!this.m_subsystemTime.PeriodicGameTimeEvent(1.0, 0.0))
			{
				return;
			}
			foreach (SubsystemDeciduousLeavesBlockBehavior.LeafParticles leafParticle in this.m_leafParticles)
			{
				if (this.m_subsystemTime.GameTime >= leafParticle.Time)
				{
					if (this.m_subsystemGameWidgets.CalculateDistanceFromNearestView(new Vector3(leafParticle.Position)) < 32f)
					{
						int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(leafParticle.Position.X, leafParticle.Position.Y, leafParticle.Position.Z);
						int num = Terrain.ExtractContents(cellValue);
						DeciduousLeavesBlock deciduousLeavesBlock = BlocksManager.Blocks[num] as DeciduousLeavesBlock;
						if (deciduousLeavesBlock != null && deciduousLeavesBlock.GetLeafDropProbability(cellValue) > 0f)
						{
							this.m_subsystemParticles.AddParticleSystem(new LeavesParticleSystem(this.m_subsystemTerrain, leafParticle.Position, this.m_random.Int(1, 2), true, false, cellValue));
						}
					}
				}
				else
				{
					this.m_tmpLeafParticles.Add(leafParticle);
				}
			}
			Utilities.Swap<DynamicArray<SubsystemDeciduousLeavesBlockBehavior.LeafParticles>>(ref this.m_leafParticles, ref this.m_tmpLeafParticles);
			this.m_tmpLeafParticles.Clear();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000316A0 File Offset: 0x0002F8A0
		public void UpdateTimeOfYear(int value, int x, int y, int z, bool applyImmediately)
		{
			float num = 0.03f * MathUtils.Hash((uint)(x + y * 59 + z * 3319)) / 4.2949673E+09f;
			float timeOfYear = IntervalUtils.Normalize(this.m_subsystemGameInfo.WorldSettings.TimeOfYear + num);
			DeciduousLeavesBlock obj = (DeciduousLeavesBlock)BlocksManager.Blocks[Terrain.ExtractContents(value)];
			int num2 = Terrain.ExtractData(value);
			int num3 = obj.SetTimeOfYear(num2, timeOfYear);
			if (num3 != num2)
			{
				int value2 = Terrain.ReplaceData(value, num3);
				this.m_subsystemCellChangeQueue.QueueCellChange(x, y, z, value2, applyImmediately);
				Season season = DeciduousLeavesBlock.GetSeason(num2);
				if (DeciduousLeavesBlock.GetSeason(num3) == Season.Winter && season != Season.Winter)
				{
					this.CreateFallenLeaves(new Point3(x, y, z), applyImmediately);
				}
			}
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00031758 File Offset: 0x0002F958
		public void QueueLeafParticles(int value, int x, int y, int z)
		{
			DeciduousLeavesBlock deciduousLeavesBlock = (DeciduousLeavesBlock)BlocksManager.Blocks[Terrain.ExtractContents(value)];
			if (this.m_leafParticles.Count < 30000 && this.m_random.Bool(deciduousLeavesBlock.GetLeafDropProbability(value) / 60f * 60f) && this.m_subsystemGameWidgets.CalculateDistanceFromNearestView(new Vector3((float)x, (float)y, (float)z)) < 128f)
			{
				this.m_leafParticles.Add(new SubsystemDeciduousLeavesBlockBehavior.LeafParticles
				{
					Position = new Point3(x, y, z),
					Time = this.m_subsystemTime.GameTime + (double)this.m_random.Float(0f, 60f)
				});
			}
		}

		// Token: 0x040003D9 RID: 985
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x040003DA RID: 986
		public SubsystemSeasons m_subsystemSeasons;

		// Token: 0x040003DB RID: 987
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040003DC RID: 988
		public SubsystemTime m_subsystemTime;

		// Token: 0x040003DD RID: 989
		public SubsystemGameWidgets m_subsystemGameWidgets;

		// Token: 0x040003DE RID: 990
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040003DF RID: 991
		public SubsystemCellChangeQueue m_subsystemCellChangeQueue;

		// Token: 0x040003E0 RID: 992
		public Game.Random m_random = new Game.Random();

		// Token: 0x040003E1 RID: 993
		public DynamicArray<SubsystemDeciduousLeavesBlockBehavior.LeafParticles> m_leafParticles = new DynamicArray<SubsystemDeciduousLeavesBlockBehavior.LeafParticles>();

		// Token: 0x040003E2 RID: 994
		public DynamicArray<SubsystemDeciduousLeavesBlockBehavior.LeafParticles> m_tmpLeafParticles = new DynamicArray<SubsystemDeciduousLeavesBlockBehavior.LeafParticles>();

		// Token: 0x02000551 RID: 1361
		public struct LeafParticles
		{
			// Token: 0x04001DD3 RID: 7635
			public double Time;

			// Token: 0x04001DD4 RID: 7636
			public Point3 Position;
		}
	}
}
