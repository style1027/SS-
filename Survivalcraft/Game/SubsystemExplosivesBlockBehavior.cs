using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Engine;
using Engine.Audio;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001CC RID: 460
	public class SubsystemExplosivesBlockBehavior : SubsystemBlockBehavior, IUpdateable
	{
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00085A49 File Offset: 0x00083C49
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00085A4C File Offset: 0x00083C4C
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00085A54 File Offset: 0x00083C54
		public bool IgniteFuse(int x, int y, int z, PlayerData miner = null)
		{
			int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(x, y, z);
			if (BlocksManager.Blocks[cellContents] is GunpowderKegBlock)
			{
				this.AddExplosive(new Point3(x, y, z), this.m_random.Float(6f, 7f), miner);
				return true;
			}
			if (BlocksManager.Blocks[cellContents] is DetonatorBlock)
			{
				this.AddExplosive(new Point3(x, y, z), this.m_random.Float(0.8f, 1.2f), miner);
				return true;
			}
			return false;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00085AE0 File Offset: 0x00083CE0
		public void Update(float dt)
		{
			float num = float.MaxValue;
			if (this.m_explosiveDataByPoint.Count > 0)
			{
				SubsystemExplosivesBlockBehavior.ExplosiveData[] array = this.m_explosiveDataByPoint.Values.ToArray<SubsystemExplosivesBlockBehavior.ExplosiveData>();
				foreach (SubsystemExplosivesBlockBehavior.ExplosiveData explosiveData in array)
				{
					Point3 point = explosiveData.Point;
					int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(point.X, point.Y, point.Z);
					int num2 = Terrain.ExtractContents(cellValue);
					Block block = BlocksManager.Blocks[num2];
					if (explosiveData.FuseParticleSystem == null)
					{
						GunpowderKegBlock gunpowderKegBlock = block as GunpowderKegBlock;
						if (gunpowderKegBlock != null)
						{
							explosiveData.FuseParticleSystem = new FuseParticleSystem(new Vector3((float)point.X, (float)point.Y, (float)point.Z) + gunpowderKegBlock.FuseOffset);
							this.m_subsystemParticles.AddParticleSystem(explosiveData.FuseParticleSystem);
						}
					}
					explosiveData.TimeToExplosion -= dt;
					if (explosiveData.TimeToExplosion <= 0f)
					{
						this.m_subsystemExplosions.TryExplodeBlock(explosiveData.Point.X, explosiveData.Point.Y, explosiveData.Point.Z, cellValue, explosiveData.Miner);
					}
					float x = this.m_subsystemAudio.CalculateListenerDistance(new Vector3((float)point.X, (float)point.Y, (float)point.Z) + new Vector3(0.5f));
					num = MathUtils.Min(num, x);
				}
			}
			this.m_fuseSound.Volume = SettingsManager.SoundsVolume * this.m_subsystemAudio.CalculateVolume(num, 2f, 2f);
			if (this.m_fuseSound.Volume > AudioManager.MinAudibleVolume)
			{
				this.m_fuseSound.Play();
				return;
			}
			this.m_fuseSound.Pause();
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00085CB8 File Offset: 0x00083EB8
		public override void OnNeighborBlockChanged(int x, int y, int z, int neighborX, int neighborY, int neighborZ)
		{
			if (this.m_subsystemFireBlockBehavior.IsCellOnFire(x, y, z))
			{
				this.IgniteFuse(x, y, z, null);
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00085CD8 File Offset: 0x00083ED8
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			Point3 point = new Point3(x, y, z);
			this.RemoveExplosive(point);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00085CF8 File Offset: 0x00083EF8
		public override void OnChunkDiscarding(TerrainChunk chunk)
		{
			List<Point3> list = new List<Point3>();
			foreach (Point3 key in this.m_explosiveDataByPoint.Keys)
			{
				if (key.X >= chunk.Origin.X && key.X < chunk.Origin.X + 16 && key.Z >= chunk.Origin.Y && key.Z < chunk.Origin.Y + 16)
				{
					list.Add(key);
				}
			}
			foreach (Point3 item in list)
			{
				this.RemoveExplosive(item);
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00085DE8 File Offset: 0x00083FE8
		public override void OnExplosion(int value, int x, int y, int z, float damage)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			if (block.GetExplosionPressure(value) > 0f && MathUtils.Saturate(damage / block.ExplosionResilience) > 0.01f && SubsystemExplosions.m_random.Float(0f, 1f) < 0.5f)
			{
				this.IgniteFuse(x, y, z, null);
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00085E50 File Offset: 0x00084050
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
			this.m_subsystemFireBlockBehavior = base.Project.FindSubsystem<SubsystemFireBlockBehavior>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_fuseSound = this.m_subsystemAudio.CreateSound("Audio/Fuse");
			this.m_fuseSound.IsLooped = true;
			foreach (object obj in valuesDictionary.GetValue<ValuesDictionary>("Explosives").Values)
			{
				ValuesDictionary value3 = (ValuesDictionary)obj;
				Point3 value4 = value3.GetValue<Point3>("Point");
				float value5 = value3.GetValue<float>("TimeToExplosion");
				this.AddExplosive(value4, value5, null);
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00085F4C File Offset: 0x0008414C
		public override void Save(ValuesDictionary valuesDictionary)
		{
			base.Save(valuesDictionary);
			int num = 0;
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Explosives", valuesDictionary2);
			foreach (SubsystemExplosivesBlockBehavior.ExplosiveData value in this.m_explosiveDataByPoint.Values)
			{
				ValuesDictionary valuesDictionary3 = new ValuesDictionary();
				valuesDictionary2.SetValue<ValuesDictionary>(num++.ToString(CultureInfo.InvariantCulture), valuesDictionary3);
				valuesDictionary3.SetValue<Point3>("Point", value.Point);
				valuesDictionary3.SetValue<float>("TimeToExplosion", value.TimeToExplosion);
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00086000 File Offset: 0x00084200
		public override void Dispose()
		{
			Utilities.Dispose<Sound>(ref this.m_fuseSound);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00086010 File Offset: 0x00084210
		public void AddExplosive(Point3 point, float timeToExplosion, PlayerData miner = null)
		{
			if (!this.m_explosiveDataByPoint.ContainsKey(point))
			{
				SubsystemExplosivesBlockBehavior.ExplosiveData explosiveData = new SubsystemExplosivesBlockBehavior.ExplosiveData
				{
					Point = point,
					Miner = miner,
					TimeToExplosion = timeToExplosion
				};
				this.m_explosiveDataByPoint.Add(point, explosiveData);
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x00086054 File Offset: 0x00084254
		public void RemoveExplosive(Point3 point)
		{
			SubsystemExplosivesBlockBehavior.ExplosiveData value;
			if (this.m_explosiveDataByPoint.TryGetValue(point, out value))
			{
				this.m_explosiveDataByPoint.Remove(point);
				if (value.FuseParticleSystem != null)
				{
					this.m_subsystemParticles.RemoveParticleSystem(value.FuseParticleSystem);
				}
			}
		}

		// Token: 0x040007F4 RID: 2036
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040007F5 RID: 2037
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x040007F6 RID: 2038
		public SubsystemExplosions m_subsystemExplosions;

		// Token: 0x040007F7 RID: 2039
		public SubsystemFireBlockBehavior m_subsystemFireBlockBehavior;

		// Token: 0x040007F8 RID: 2040
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x040007F9 RID: 2041
		public Game.Random m_random = new Game.Random();

		// Token: 0x040007FA RID: 2042
		public Dictionary<Point3, SubsystemExplosivesBlockBehavior.ExplosiveData> m_explosiveDataByPoint = new Dictionary<Point3, SubsystemExplosivesBlockBehavior.ExplosiveData>();

		// Token: 0x040007FB RID: 2043
		public Sound m_fuseSound;

		// Token: 0x020005CE RID: 1486
		public class ExplosiveData
		{
			// Token: 0x04001F85 RID: 8069
			public Point3 Point;

			// Token: 0x04001F86 RID: 8070
			public float TimeToExplosion;

			// Token: 0x04001F87 RID: 8071
			public PlayerData Miner;

			// Token: 0x04001F88 RID: 8072
			public FuseParticleSystem FuseParticleSystem;
		}
	}
}
