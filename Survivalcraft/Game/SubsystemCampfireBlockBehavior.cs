using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001BD RID: 445
	public class SubsystemCampfireBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x00076A3E File Offset: 0x00074C3E
		public Dictionary<Point3, FireParticleSystem>.KeyCollection Campfires
		{
			get
			{
				return this.m_particleSystemsByCell.Keys;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00076A4B File Offset: 0x00074C4B
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00076A4E File Offset: 0x00074C4E
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00076A58 File Offset: 0x00074C58
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(5.0, 0.0))
			{
				this.m_updateIndex++;
				foreach (Point3 key in this.m_particleSystemsByCell.Keys)
				{
					PrecipitationShaftInfo precipitationShaftInfo = this.m_subsystemWeather.GetPrecipitationShaftInfo(key.X, key.Z);
					if ((precipitationShaftInfo.Intensity > 0f && key.Y >= precipitationShaftInfo.YLimit - 1) || this.m_updateIndex % 5 == 0)
					{
						this.m_toReduce.Add(key);
					}
				}
				foreach (Point3 item in this.m_toReduce)
				{
					this.ResizeCampfire(item.X, item.Y, item.Z, -1, true);
				}
				this.m_toReduce.Clear();
			}
			if (Time.PeriodicEvent(0.5, 0.0))
			{
				float num = float.MaxValue;
				foreach (Point3 key2 in this.m_particleSystemsByCell.Keys)
				{
					float x = this.m_subsystemAmbientSounds.SubsystemAudio.CalculateListenerDistanceSquared(new Vector3((float)key2.X, (float)key2.Y, (float)key2.Z));
					num = MathUtils.Min(num, x);
				}
				this.m_fireSoundVolume = this.m_subsystemAmbientSounds.SubsystemAudio.CalculateVolume(MathUtils.Sqrt(num), 2f, 2f);
			}
			this.m_subsystemAmbientSounds.FireSoundVolume = MathUtils.Max(this.m_subsystemAmbientSounds.FireSoundVolume, this.m_fireSoundVolume);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00076C70 File Offset: 0x00074E70
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			int cellContents = base.SubsystemTerrain.Terrain.GetCellContents(x, y - 1, z);
			if (BlocksManager.Blocks[cellContents].IsTransparent)
			{
				base.SubsystemTerrain.DestroyCell(0, x, y, z, 0, false, false, null);
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00076CB4 File Offset: 0x00074EB4
		public override void OnBlockAdded(int value, int oldValue, int x, int y, int z)
		{
			this.AddCampfireParticleSystem(value, x, y, z);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00076CC2 File Offset: 0x00074EC2
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			this.RemoveCampfireParticleSystem(x, y, z);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x00076CCF File Offset: 0x00074ECF
		public override void OnBlockModified(int value, int oldValue, int x, int y, int z)
		{
			this.RemoveCampfireParticleSystem(x, y, z);
			this.AddCampfireParticleSystem(value, x, y, z);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00076CE8 File Offset: 0x00074EE8
		public override void OnBlockGenerated(int value, int x, int y, int z, bool isLoaded)
		{
			this.AddCampfireParticleSystem(value, x, y, z);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00076CF8 File Offset: 0x00074EF8
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_particleSystemsByCell.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.ResizeCampfire(item.X, item.Y, item.Z, -15, false);
				this.RemoveCampfireParticleSystem(item.X, item.Y, item.Z);
			}
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00076E1C File Offset: 0x0007501C
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			if (!worldItem.ToRemove)
			{
				int x = cellFace.X;
				int y = cellFace.Y;
				int z = cellFace.Z;
				int value = worldItem.Value;
				Pickable pickable = worldItem as Pickable;
				if (this.AddFuel(x, y, z, value, (pickable != null) ? pickable.Count : 1))
				{
					worldItem.ToRemove = true;
				}
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00076E6A File Offset: 0x0007506A
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			if (this.AddFuel(raycastResult.CellFace.X, raycastResult.CellFace.Y, raycastResult.CellFace.Z, componentMiner.ActiveBlockValue, 1))
			{
				componentMiner.RemoveActiveTool(1);
			}
			return true;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00076EA4 File Offset: 0x000750A4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			this.m_subsystemAmbientSounds = base.Project.FindSubsystem<SubsystemAmbientSounds>(true);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00076F00 File Offset: 0x00075100
		public void AddCampfireParticleSystem(int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num > 0)
			{
				Vector3 v = new Vector3(0.5f, 0.15f, 0.5f);
				float size = MathUtils.Lerp(0.2f, 0.5f, (float)num / 15f);
				FireParticleSystem fireParticleSystem = new FireParticleSystem(new Vector3((float)x, (float)y, (float)z) + v, size, 256f);
				this.m_subsystemParticles.AddParticleSystem(fireParticleSystem);
				this.m_particleSystemsByCell[new Point3(x, y, z)] = fireParticleSystem;
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00076F88 File Offset: 0x00075188
		public void RemoveCampfireParticleSystem(int x, int y, int z)
		{
			Point3 key = new Point3(x, y, z);
			FireParticleSystem value;
			if (this.m_particleSystemsByCell.TryGetValue(key, out value))
			{
				value.IsStopped = true;
				this.m_particleSystemsByCell.Remove(key);
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00076FC4 File Offset: 0x000751C4
		public bool AddFuel(int x, int y, int z, int value, int count)
		{
			if (Terrain.ExtractData(base.SubsystemTerrain.Terrain.GetCellValue(x, y, z)) > 0)
			{
				int num = Terrain.ExtractContents(value);
				Block block = BlocksManager.Blocks[num];
				if (base.Project.FindSubsystem<SubsystemExplosions>(true).TryExplodeBlock(x, y, z, value, null))
				{
					return true;
				}
				if (block is SnowBlock || block is SnowballBlock || block is IceBlock)
				{
					return this.ResizeCampfire(x, y, z, -1, true);
				}
				if (block.FuelHeatLevel > 0f)
				{
					float num2 = (float)count * MathUtils.Min(block.FuelFireDuration, 20f) / 5f;
					int num3 = (int)num2;
					float num4 = num2 - (float)num3;
					if (this.m_random.Float(0f, 1f) < num4)
					{
						num3++;
					}
					return num3 <= 0 || this.ResizeCampfire(x, y, z, num3, true);
				}
			}
			return false;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000770A0 File Offset: 0x000752A0
		public bool ResizeCampfire(int x, int y, int z, int steps, bool playSound)
		{
			int cellValue = base.SubsystemTerrain.Terrain.GetCellValue(x, y, z);
			int num = Terrain.ExtractData(cellValue);
			if (num > 0)
			{
				int num2 = MathUtils.Clamp(num + steps, 0, 15);
				if (num2 != num)
				{
					int value = Terrain.ReplaceData(cellValue, num2);
					base.SubsystemTerrain.ChangeCell(x, y, z, value, true, null);
					if (playSound)
					{
						if (steps >= 0)
						{
							this.m_subsystemAmbientSounds.SubsystemAudio.PlaySound("Audio/BlockPlaced", 1f, 0f, new Vector3((float)x, (float)y, (float)z), 3f, false);
						}
						else
						{
							this.m_subsystemAmbientSounds.SubsystemAudio.PlayRandomSound("Audio/Sizzles", 1f, 0f, new Vector3((float)x, (float)y, (float)z), 3f, true);
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000785 RID: 1925
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000786 RID: 1926
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000787 RID: 1927
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x04000788 RID: 1928
		public SubsystemAmbientSounds m_subsystemAmbientSounds;

		// Token: 0x04000789 RID: 1929
		public Dictionary<Point3, FireParticleSystem> m_particleSystemsByCell = new Dictionary<Point3, FireParticleSystem>();

		// Token: 0x0400078A RID: 1930
		public float m_fireSoundVolume;

		// Token: 0x0400078B RID: 1931
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400078C RID: 1932
		public int m_updateIndex;

		// Token: 0x0400078D RID: 1933
		public List<Point3> m_toReduce = new List<Point3>();
	}
}
