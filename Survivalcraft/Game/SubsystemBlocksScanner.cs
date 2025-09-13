using System;
using System.Linq;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001B3 RID: 435
	public class SubsystemBlocksScanner : Subsystem, IUpdateable
	{
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00074488 File Offset: 0x00072688
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.BlocksScanner;
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000B6B RID: 2923 RVA: 0x0007448C File Offset: 0x0007268C
		// (remove) Token: 0x06000B6C RID: 2924 RVA: 0x000744C4 File Offset: 0x000726C4
		public event Action<TerrainChunk> ScanningChunkCompleted;

		// Token: 0x06000B6D RID: 2925 RVA: 0x000744FC File Offset: 0x000726FC
		public void Update(float dt)
		{
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			this.m_pollCount += (float)(terrain.AllocatedChunks.Length * 16 * 16) * dt / 60f;
			this.m_pollCount = MathUtils.Clamp(this.m_pollCount, 0f, 200f);
			TerrainChunk nextChunk = terrain.GetNextChunk(this.m_pollChunkCoordinates.X, this.m_pollChunkCoordinates.Y);
			if (nextChunk == null)
			{
				return;
			}
			while (this.m_pollCount >= 1f)
			{
				if (nextChunk.State <= TerrainChunkState.InvalidContents4)
				{
					this.m_pollCount -= 65536f;
				}
				else
				{
					while (this.m_pollX < 16)
					{
						while (this.m_pollZ < 16)
						{
							if (this.m_pollCount < 1f)
							{
								return;
							}
							this.m_pollCount -= 1f;
							int topHeightFast = nextChunk.GetTopHeightFast(this.m_pollX, this.m_pollZ);
							int num = TerrainChunk.CalculateCellIndex(this.m_pollX, 0, this.m_pollZ);
							int num2 = 0;
							while (num2 <= topHeightFast)
							{
								if (num < 0 || num > 131072)
								{
								}
								int cellValueFast = nextChunk.GetCellValueFast(num);
								int num3 = Terrain.ExtractContents(cellValueFast);
								if (num3 != 0)
								{
									SubsystemPollableBlockBehavior[] array = this.m_pollableBehaviorsByContents[num3];
									for (int i = 0; i < array.Length; i++)
									{
										array[i].OnPoll(cellValueFast, nextChunk.Origin.X + this.m_pollX, num2, nextChunk.Origin.Y + this.m_pollZ, this.m_pollPass);
									}
								}
								num2++;
								num++;
							}
							this.m_pollZ++;
						}
						this.m_pollZ = 0;
						this.m_pollX++;
					}
					this.m_pollX = 0;
				}
				Action<TerrainChunk> scanningChunkCompleted = this.ScanningChunkCompleted;
				if (scanningChunkCompleted != null)
				{
					scanningChunkCompleted(nextChunk);
				}
				nextChunk = terrain.GetNextChunk(nextChunk.Coords.X + 1, nextChunk.Coords.Y);
				if (nextChunk == null)
				{
					break;
				}
				if (Terrain.ComparePoints(nextChunk.Coords, this.m_pollChunkCoordinates) < 0)
				{
					this.m_pollPass++;
				}
				this.m_pollChunkCoordinates = nextChunk.Coords;
			}
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0007472C File Offset: 0x0007292C
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemBlockBehaviors = base.Project.FindSubsystem<SubsystemBlockBehaviors>(true);
			this.m_pollChunkCoordinates = valuesDictionary.GetValue<Point2>("PollChunkCoordinates");
			Point2 value = valuesDictionary.GetValue<Point2>("PollPoint");
			this.m_pollX = value.X;
			this.m_pollZ = value.Y;
			this.m_pollPass = valuesDictionary.GetValue<int>("PollPass");
			this.m_pollableBehaviorsByContents = new SubsystemPollableBlockBehavior[BlocksManager.Blocks.Length][];
			for (int i = 0; i < this.m_pollableBehaviorsByContents.Length; i++)
			{
				this.m_pollableBehaviorsByContents[i] = (from s in this.m_subsystemBlockBehaviors.GetBlockBehaviors(i, null, null)
				where s is SubsystemPollableBlockBehavior
				select (SubsystemPollableBlockBehavior)s).ToArray<SubsystemPollableBlockBehavior>();
			}
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00074833 File Offset: 0x00072A33
		public override void Save(ValuesDictionary valuesDictionary)
		{
			valuesDictionary.SetValue<Point2>("PollChunkCoordinates", this.m_pollChunkCoordinates);
			valuesDictionary.SetValue<Point2>("PollPoint", new Point2(this.m_pollX, this.m_pollZ));
			valuesDictionary.SetValue<int>("PollPass", this.m_pollPass);
		}

		// Token: 0x04000755 RID: 1877
		public const float ScanPeriod = 60f;

		// Token: 0x04000756 RID: 1878
		public SubsystemPollableBlockBehavior[][] m_pollableBehaviorsByContents;

		// Token: 0x04000757 RID: 1879
		public Point2 m_pollChunkCoordinates;

		// Token: 0x04000758 RID: 1880
		public int m_pollX;

		// Token: 0x04000759 RID: 1881
		public int m_pollZ;

		// Token: 0x0400075A RID: 1882
		public int m_pollPass;

		// Token: 0x0400075B RID: 1883
		public float m_pollCount;

		// Token: 0x0400075C RID: 1884
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0400075D RID: 1885
		public SubsystemBlockBehaviors m_subsystemBlockBehaviors;
	}
}
