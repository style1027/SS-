using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D0 RID: 464
	public class SubsystemFireBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x00086627 File Offset: 0x00084827
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0008662A File Offset: 0x0008482A
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					104
				};
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00086638 File Offset: 0x00084838
		public bool IsCellOnFire(int x, int y, int z)
		{
			for (int i = 0; i < 4; i++)
			{
				Point3 point = CellFace.FaceToPoint3(i);
				int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x + point.X, y + point.Y, z + point.Z);
				if (Terrain.ExtractContents(cellValue) == 104)
				{
					int num = Terrain.ExtractData(cellValue);
					int num2 = CellFace.OppositeFace(i);
					if ((num & 1 << num2) != 0)
					{
						return true;
					}
				}
			}
			int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x, y + 1, z);
			return Terrain.ExtractContents(cellValue2) == 104 && Terrain.ExtractData(cellValue2) == 0;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000866D4 File Offset: 0x000848D4
		public bool SetCellOnFire(int x, int y, int z, float fireExpandability, ComponentMiner miner = null)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy) && (miner == null || !SubsystemBedrockBlockBehavior.AllowPlayerAction(miner.ComponentPlayer, territoriy)))
			{
				if (miner != null)
				{
					miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("领地范围内不可点火", Color.Yellow, false, true);
				}
				return false;
			}
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractContents(cellValue);
			if (BlocksManager.Blocks[num].FireDuration == 0f)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < 5; i++)
			{
				Point3 point = CellFace.FaceToPoint3(i);
				int cellValue2 = base.SubsystemTerrain.Terrain.GetCellValue(x + point.X, y + point.Y, z + point.Z);
				int num2 = Terrain.ExtractContents(cellValue2);
				if (num2 == 0 || num2 == 104 || num2 == 61)
				{
					int num3 = (num2 == 104) ? Terrain.ExtractData(cellValue2) : 0;
					int num4 = CellFace.OppositeFace(i);
					num3 |= (1 << num4 & 15);
					cellValue = Terrain.ReplaceData(Terrain.ReplaceContents(0, 104), num3);
					this.AddFire(x + point.X, y + point.Y, z + point.Z, fireExpandability);
					base.SubsystemTerrain.ChangeCell(x + point.X, y + point.Y, z + point.Z, cellValue, true, null);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00086848 File Offset: 0x00084A48
		public void Update(float dt)
		{
			if (this.m_firePointsCopy.Count == 0)
			{
				this.m_firePointsCopy.Count += this.m_fireData.Count;
				this.m_fireData.Keys.CopyTo(this.m_firePointsCopy.Array, 0);
				this.m_copyIndex = 0;
				this.m_lastScanDuration = (float)(this.m_subsystemTime.GameTime - this.m_lastScanTime);
				this.m_lastScanTime = this.m_subsystemTime.GameTime;
				if (this.m_firePointsCopy.Count == 0)
				{
					this.m_fireSoundVolume = 0f;
				}
			}
			if (this.m_firePointsCopy.Count > 0)
			{
				float num = MathUtils.Min(1f * dt * (float)this.m_firePointsCopy.Count + this.m_remainderToScan, 50f);
				int num2 = (int)num;
				this.m_remainderToScan = num - (float)num2;
				int num3 = MathUtils.Min(this.m_copyIndex + num2, this.m_firePointsCopy.Count);
				while (this.m_copyIndex < num3)
				{
					SubsystemFireBlockBehavior.FireData value;
					if (this.m_fireData.TryGetValue(this.m_firePointsCopy.Array[this.m_copyIndex], out value))
					{
						int x = value.Point.X;
						int y = value.Point.Y;
						int z = value.Point.Z;
						int num4 = Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z));
						this.m_fireSoundIntensity += 1f / (this.m_subsystemAudio.CalculateListenerDistanceSquared(new Vector3((float)x, (float)y, (float)z)) + 0.01f);
						if ((num4 & 1) != 0)
						{
							value.Time0 -= this.m_lastScanDuration;
							if (value.Time0 <= 0f)
							{
								this.QueueBurnAway(x, y, z + 1, value.FireExpandability * 0.85f);
							}
							foreach (KeyValuePair<Point3, float> expansionProbability in this.m_expansionProbabilities)
							{
								if (this.m_random.Float(0f, 1f) < expansionProbability.Value * this.m_lastScanDuration * value.FireExpandability)
								{
									this.m_toExpand[new Point3(x + expansionProbability.Key.X, y + expansionProbability.Key.Y, z + 1 + expansionProbability.Key.Z)] = value.FireExpandability * 0.85f;
								}
							}
						}
						if ((num4 & 2) != 0)
						{
							value.Time1 -= this.m_lastScanDuration;
							if (value.Time1 <= 0f)
							{
								this.QueueBurnAway(x + 1, y, z, value.FireExpandability * 0.85f);
							}
							foreach (KeyValuePair<Point3, float> expansionProbability2 in this.m_expansionProbabilities)
							{
								if (this.m_random.Float(0f, 1f) < expansionProbability2.Value * this.m_lastScanDuration * value.FireExpandability)
								{
									this.m_toExpand[new Point3(x + 1 + expansionProbability2.Key.X, y + expansionProbability2.Key.Y, z + expansionProbability2.Key.Z)] = value.FireExpandability * 0.85f;
								}
							}
						}
						if ((num4 & 4) != 0)
						{
							value.Time2 -= this.m_lastScanDuration;
							if (value.Time2 <= 0f)
							{
								this.QueueBurnAway(x, y, z - 1, value.FireExpandability * 0.85f);
							}
							foreach (KeyValuePair<Point3, float> expansionProbability3 in this.m_expansionProbabilities)
							{
								if (this.m_random.Float(0f, 1f) < expansionProbability3.Value * this.m_lastScanDuration * value.FireExpandability)
								{
									this.m_toExpand[new Point3(x + expansionProbability3.Key.X, y + expansionProbability3.Key.Y, z - 1 + expansionProbability3.Key.Z)] = value.FireExpandability * 0.85f;
								}
							}
						}
						if ((num4 & 8) != 0)
						{
							value.Time3 -= this.m_lastScanDuration;
							if (value.Time3 <= 0f)
							{
								this.QueueBurnAway(x - 1, y, z, value.FireExpandability * 0.85f);
							}
							foreach (KeyValuePair<Point3, float> expansionProbability4 in this.m_expansionProbabilities)
							{
								if (this.m_random.Float(0f, 1f) < expansionProbability4.Value * this.m_lastScanDuration * value.FireExpandability)
								{
									this.m_toExpand[new Point3(x - 1 + expansionProbability4.Key.X, y + expansionProbability4.Key.Y, z + expansionProbability4.Key.Z)] = value.FireExpandability * 0.85f;
								}
							}
						}
						if (num4 == 0)
						{
							value.Time5 -= this.m_lastScanDuration;
							if (value.Time5 <= 0f)
							{
								this.QueueBurnAway(x, y - 1, z, value.FireExpandability * 0.85f);
							}
						}
					}
					this.m_copyIndex++;
				}
				if (this.m_copyIndex >= this.m_firePointsCopy.Count)
				{
					this.m_fireSoundVolume = 0.75f * this.m_fireSoundIntensity;
					this.m_firePointsCopy.Clear();
					this.m_fireSoundIntensity = 0f;
				}
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(5.0, 0.0))
			{
				int num5 = 0;
				int num6 = 0;
				foreach (KeyValuePair<Point3, float> item in this.m_toBurnAway)
				{
					Point3 key = item.Key;
					float value2 = item.Value;
					base.SubsystemTerrain.ChangeCell(key.X, key.Y, key.Z, Terrain.ReplaceContents(0, 0), true, null);
					if (value2 > 0.25f)
					{
						for (int i = 0; i < 5; i++)
						{
							Point3 point = CellFace.FaceToPoint3(i);
							this.SetCellOnFire(key.X + point.X, key.Y + point.Y, key.Z + point.Z, value2, null);
						}
					}
					float num7 = this.m_subsystemViews.CalculateDistanceFromNearestView(new Vector3(key));
					if (num5 < 15 && num7 < 24f)
					{
						this.m_subsystemParticles.AddParticleSystem(new BurntDebrisParticleSystem(base.SubsystemTerrain, key.X, key.Y, key.Z));
						num5++;
					}
					if (num6 < 4 && num7 < 16f)
					{
						this.m_subsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, this.m_random.Float(-0.25f, 0.25f), new Vector3((float)key.X, (float)key.Y, (float)key.Z), 3f, true);
						num6++;
					}
				}
				foreach (KeyValuePair<Point3, float> item2 in this.m_toExpand)
				{
					this.SetCellOnFire(item2.Key.X, item2.Key.Y, item2.Key.Z, item2.Value, null);
				}
				this.m_toBurnAway.Clear();
				this.m_toExpand.Clear();
			}
			this.m_subsystemAmbientSounds.FireSoundVolume = MathUtils.Max(this.m_subsystemAmbientSounds.FireSoundVolume, this.m_fireSoundVolume);
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x00087118 File Offset: 0x00085318
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int num = Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z));
			if ((num & 1) != 0 && BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(x, y, z + 1)].FireDuration == 0f)
			{
				num &= -2;
			}
			if ((num & 2) != 0 && BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(x + 1, y, z)].FireDuration == 0f)
			{
				num &= -3;
			}
			if ((num & 4) != 0 && BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(x, y, z - 1)].FireDuration == 0f)
			{
				num &= -5;
			}
			if ((num & 8) != 0 && BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(x - 1, y, z)].FireDuration == 0f)
			{
				num &= -9;
			}
			SubsystemFireBlockBehavior.FireData value;
			if (this.m_fireData.TryGetValue(new Point3(x, y, z), out value))
			{
				if ((num & 1) != 0 && neighborX == x && neighborY == y && neighborZ == z + 1)
				{
					this.InitializeFireDataTime(value, 0);
				}
				if ((num & 2) != 0 && neighborX == x + 1 && neighborY == y && neighborZ == z)
				{
					this.InitializeFireDataTime(value, 1);
				}
				if ((num & 4) != 0 && neighborX == x && neighborY == y && neighborZ == z - 1)
				{
					this.InitializeFireDataTime(value, 2);
				}
				if ((num & 8) != 0 && neighborX == x - 1 && neighborY == y && neighborZ == z)
				{
					this.InitializeFireDataTime(value, 3);
				}
				if (num == 0 && neighborX == x && neighborY == y - 1 && neighborZ == z)
				{
					this.InitializeFireDataTime(value, 5);
				}
			}
			int contents = 104;
			if (num == 0 && BlocksManager.Blocks[base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z)].FireDuration == 0f)
			{
				contents = 0;
			}
			int value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, contents), num);
			base.SubsystemTerrain.ChangeCell(x, y, z, value2, true, null);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x000872FE File Offset: 0x000854FE
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.AddFire(x, y, z, 1f);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x00087310 File Offset: 0x00085510
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.RemoveFire(x, y, z);
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0008731D File Offset: 0x0008551D
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.AddFire(x, y, z, 1f);
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x00087330 File Offset: 0x00085530
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_fireData.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.RemoveFire(item.X, item.Y, item.Z);
			}
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x00087434 File Offset: 0x00085634
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemViews = base.Project.FindSubsystem<SubsystemGameWidgets>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemAmbientSounds = base.Project.FindSubsystem<SubsystemAmbientSounds>(true);
			for (int i = -2; i <= 2; i++)
			{
				for (int j = -1; j <= 2; j++)
				{
					for (int k = -2; k <= 2; k++)
					{
						if (i != 0 || j != 0 || k != 0)
						{
							float num = (j < 0) ? 1.5f : 2.5f;
							if (MathUtils.Sqrt((float)(i * i + j * j + k * k)) <= num)
							{
								float num2 = MathUtils.Sqrt((float)(i * i + k * k));
								float num3 = (j > 0) ? (0.5f * (float)j) : ((float)(-(float)j));
								this.m_expansionProbabilities[new Point3(i, j, k)] = 0.02f / (num2 + num3);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0008753F File Offset: 0x0008573F
		private void AddFire(int x, int y, int z, float expandability)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ComponentOnFirePackage(x, y, z, expandability));
				this.AddFireNet(x, y, z, expandability);
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x00087568 File Offset: 0x00085768
		public void AddFireNet(int x, int y, int z, float expandability)
		{
			Point3 point = new Point3(x, y, z);
			if (!this.m_fireData.ContainsKey(point))
			{
				SubsystemFireBlockBehavior.FireData fireData = new SubsystemFireBlockBehavior.FireData();
				fireData.Point = point;
				fireData.FireExpandability = expandability;
				this.InitializeFireDataTimes(fireData);
				this.m_fireData[point] = fireData;
			}
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x000875B6 File Offset: 0x000857B6
		private void RemoveFire(int x, int y, int z)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				CommonLib.Net.QueuePackage(new ComponentOnFirePackage(x, y, z));
				this.RemoveFireNet(x, y, z);
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x000875DC File Offset: 0x000857DC
		public void RemoveFireNet(int x, int y, int z)
		{
			Point3 key = new Point3(x, y, z);
			this.m_fireData.Remove(key);
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00087600 File Offset: 0x00085800
		private void InitializeFireDataTimes(SubsystemFireBlockBehavior.FireData fireData)
		{
			this.InitializeFireDataTime(fireData, 0);
			this.InitializeFireDataTime(fireData, 1);
			this.InitializeFireDataTime(fireData, 2);
			this.InitializeFireDataTime(fireData, 3);
			this.InitializeFireDataTime(fireData, 5);
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0008762C File Offset: 0x0008582C
		private void InitializeFireDataTime(SubsystemFireBlockBehavior.FireData fireData, int face)
		{
			Point3 point = CellFace.FaceToPoint3(face);
			int x = fireData.Point.X + point.X;
			int y = fireData.Point.Y + point.Y;
			int z = fireData.Point.Z + point.Z;
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y, z);
			Block block = BlocksManager.Blocks[cellContents];
			switch (face)
			{
			case 0:
				fireData.Time0 = block.FireDuration * this.m_random.Float(0.75f, 1.25f);
				return;
			case 1:
				fireData.Time1 = block.FireDuration * this.m_random.Float(0.75f, 1.25f);
				return;
			case 2:
				fireData.Time2 = block.FireDuration * this.m_random.Float(0.75f, 1.25f);
				return;
			case 3:
				fireData.Time3 = block.FireDuration * this.m_random.Float(0.75f, 1.25f);
				return;
			case 4:
				break;
			case 5:
				fireData.Time5 = block.FireDuration * this.m_random.Float(0.75f, 1.25f);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0008776C File Offset: 0x0008596C
		private void QueueBurnAway(int x, int y, int z, float expandability)
		{
			Point3 key = new Point3(x, y, z);
			if (!this.m_toBurnAway.ContainsKey(key))
			{
				this.m_toBurnAway.Add(key, expandability);
			}
		}

		// Token: 0x04000801 RID: 2049
		private SubsystemTime m_subsystemTime;

		// Token: 0x04000802 RID: 2050
		private SubsystemGameWidgets m_subsystemViews;

		// Token: 0x04000803 RID: 2051
		private SubsystemParticles m_subsystemParticles;

		// Token: 0x04000804 RID: 2052
		private SubsystemAudio m_subsystemAudio;

		// Token: 0x04000805 RID: 2053
		private SubsystemAmbientSounds m_subsystemAmbientSounds;

		// Token: 0x04000806 RID: 2054
		private Dictionary<Point3, float> m_expansionProbabilities = new Dictionary<Point3, float>();

		// Token: 0x04000807 RID: 2055
		private Dictionary<Point3, SubsystemFireBlockBehavior.FireData> m_fireData = new Dictionary<Point3, SubsystemFireBlockBehavior.FireData>();

		// Token: 0x04000808 RID: 2056
		private DynamicArray<Point3> m_firePointsCopy = new DynamicArray<Point3>();

		// Token: 0x04000809 RID: 2057
		private Dictionary<Point3, float> m_toBurnAway = new Dictionary<Point3, float>();

		// Token: 0x0400080A RID: 2058
		private Dictionary<Point3, float> m_toExpand = new Dictionary<Point3, float>();

		// Token: 0x0400080B RID: 2059
		private int m_copyIndex;

		// Token: 0x0400080C RID: 2060
		private float m_remainderToScan;

		// Token: 0x0400080D RID: 2061
		private double m_lastScanTime;

		// Token: 0x0400080E RID: 2062
		private float m_lastScanDuration;

		// Token: 0x0400080F RID: 2063
		private Game.Random m_random = new Game.Random();

		// Token: 0x04000810 RID: 2064
		private float m_fireSoundVolume;

		// Token: 0x04000811 RID: 2065
		private float m_fireSoundIntensity;

		// Token: 0x020005CF RID: 1487
		private class FireData
		{
			// Token: 0x04001F89 RID: 8073
			public Point3 Point;

			// Token: 0x04001F8A RID: 8074
			public float Time0;

			// Token: 0x04001F8B RID: 8075
			public float Time1;

			// Token: 0x04001F8C RID: 8076
			public float Time2;

			// Token: 0x04001F8D RID: 8077
			public float Time3;

			// Token: 0x04001F8E RID: 8078
			public float Time5;

			// Token: 0x04001F8F RID: 8079
			public float FireExpandability;
		}
	}
}
