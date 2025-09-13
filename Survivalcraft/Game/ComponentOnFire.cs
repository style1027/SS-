using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024C RID: 588
	public class ComponentOnFire : Component, IUpdateable
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000C616C File Offset: 0x000C436C
		// (set) Token: 0x0600148D RID: 5261 RVA: 0x000C6174 File Offset: 0x000C4374
		public ComponentBody ComponentBody { get; set; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600148E RID: 5262 RVA: 0x000C617D File Offset: 0x000C437D
		public bool IsOnFire
		{
			get
			{
				return this.m_fireDuration > 0f;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x000C618C File Offset: 0x000C438C
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x000C6194 File Offset: 0x000C4394
		public bool TouchesFire { get; set; }

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x000C619D File Offset: 0x000C439D
		// (set) Token: 0x06001492 RID: 5266 RVA: 0x000C61A5 File Offset: 0x000C43A5
		public ComponentCreature Attacker { get; set; }

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x000C61AE File Offset: 0x000C43AE
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x000C61B1 File Offset: 0x000C43B1
		public void SetOnFire(ComponentCreature attacker, float duration)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			CommonLib.Net.QueuePackage(new ComponentOnFirePackage(this, attacker, duration));
			this.SetOnFireNet(attacker, duration);
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x000C61D6 File Offset: 0x000C43D6
		public void SetOnFireNet(ComponentCreature attacker, float duration)
		{
			if (!this.IsOnFire)
			{
				this.Attacker = attacker;
			}
			this.m_fireDuration = MathUtils.Max(this.m_fireDuration, duration);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x000C61F9 File Offset: 0x000C43F9
		public void Extinguish()
		{
			this.Attacker = null;
			this.m_fireDuration = 0f;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000C6210 File Offset: 0x000C4410
		public void Update(float dt)
		{
			if (!base.IsAddedToProject)
			{
				return;
			}
			if (this.IsOnFire)
			{
				this.m_fireDuration = MathUtils.Max(this.m_fireDuration - dt, 0f);
				if (this.m_onFireParticleSystem == null)
				{
					this.m_onFireParticleSystem = new OnFireParticleSystem();
					this.m_subsystemParticles.AddParticleSystem(this.m_onFireParticleSystem);
				}
				BoundingBox boundingBox = this.ComponentBody.BoundingBox;
				this.m_onFireParticleSystem.Position = 0.5f * (boundingBox.Min + boundingBox.Max);
				this.m_onFireParticleSystem.Radius = 0.5f * MathUtils.Min(boundingBox.Max.X - boundingBox.Min.X, boundingBox.Max.Z - boundingBox.Min.Z);
				if (this.ComponentBody.ImmersionFactor > 0.5f && this.ComponentBody.ImmersionFluidBlock is WaterBlock)
				{
					this.Extinguish();
					this.m_subsystemAudio.PlaySound("Audio/SizzleLong", 1f, 0f, this.m_onFireParticleSystem.Position, 4f, true);
				}
				if (Time.PeriodicEvent(0.5, 0.0))
				{
					float distance = this.m_subsystemAudio.CalculateListenerDistance(this.ComponentBody.Position);
					this.m_soundVolume = this.m_subsystemAudio.CalculateVolume(distance, 2f, 5f);
				}
				this.m_subsystemAmbientSounds.FireSoundVolume = MathUtils.Max(this.m_subsystemAmbientSounds.FireSoundVolume, this.m_soundVolume);
			}
			else
			{
				if (this.m_onFireParticleSystem != null)
				{
					this.m_onFireParticleSystem.IsStopped = true;
					this.m_onFireParticleSystem = null;
				}
				this.m_soundVolume = 0f;
			}
			if (this.m_subsystemTime.GameTime <= this.m_nextCheckTime)
			{
				return;
			}
			this.m_nextCheckTime = this.m_subsystemTime.GameTime + (double)this.m_random.Float(0.9f, 1.1f);
			this.TouchesFire = this.CheckIfBodyTouchesFire();
			if (this.TouchesFire)
			{
				this.m_fireTouchCount++;
				if (this.m_fireTouchCount >= 5)
				{
					this.SetOnFire(null, this.m_random.Float(12f, 15f));
				}
			}
			else
			{
				this.m_fireTouchCount = 0;
			}
			if (this.ComponentBody.ImmersionFactor > 0.2f && this.ComponentBody.ImmersionFluidBlock is MagmaBlock)
			{
				this.SetOnFire(null, this.m_random.Float(12f, 15f));
			}
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000C64A0 File Offset: 0x000C46A0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemAmbientSounds = base.Project.FindSubsystem<SubsystemAmbientSounds>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.ComponentBody = base.Entity.FindComponent<ComponentBody>();
			float value = valuesDictionary.GetValue<float>("FireDuration");
			if (value > 0f)
			{
				this.SetOnFire(null, value);
			}
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000C6534 File Offset: 0x000C4734
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("FireDuration", this.m_fireDuration);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000C6547 File Offset: 0x000C4747
		public override void OnEntityRemoved()
		{
			if (this.m_onFireParticleSystem != null)
			{
				this.m_onFireParticleSystem.IsStopped = true;
			}
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000C6560 File Offset: 0x000C4760
		public bool CheckIfBodyTouchesFire()
		{
			BoundingBox boundingBox = this.ComponentBody.BoundingBox;
			boundingBox.Min -= new Vector3(0.25f);
			boundingBox.Max += new Vector3(0.25f);
			int num = Terrain.ToCell(boundingBox.Min.X);
			int num2 = Terrain.ToCell(boundingBox.Min.Y);
			int num3 = Terrain.ToCell(boundingBox.Min.Z);
			int num4 = Terrain.ToCell(boundingBox.Max.X);
			int num5 = Terrain.ToCell(boundingBox.Max.Y);
			int num6 = Terrain.ToCell(boundingBox.Max.Z);
			for (int i = num; i <= num4; i++)
			{
				for (int j = num2; j <= num5; j++)
				{
					for (int k = num3; k <= num6; k++)
					{
						int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(i, j, k);
						int num7 = Terrain.ExtractContents(cellValue);
						int num8 = Terrain.ExtractData(cellValue);
						if (num7 != 104)
						{
							if (num7 == 209)
							{
								if (num8 > 0)
								{
									BoundingBox box = new BoundingBox(new Vector3((float)i, (float)j, (float)k) + new Vector3(0.2f), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)) - new Vector3(0.2f));
									if (boundingBox.Intersection(box))
									{
										return true;
									}
								}
							}
						}
						else if (num8 == 0)
						{
							BoundingBox box2 = new BoundingBox(new Vector3((float)i, (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)));
							if (boundingBox.Intersection(box2))
							{
								return true;
							}
						}
						else
						{
							if ((num8 & 1) != 0)
							{
								BoundingBox box3 = new BoundingBox(new Vector3((float)i, (float)j, (float)k + 0.5f), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)));
								if (boundingBox.Intersection(box3))
								{
									return true;
								}
							}
							if ((num8 & 2) != 0)
							{
								BoundingBox box4 = new BoundingBox(new Vector3((float)i + 0.5f, (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)(k + 1)));
								if (boundingBox.Intersection(box4))
								{
									return true;
								}
							}
							if ((num8 & 4) != 0)
							{
								BoundingBox box5 = new BoundingBox(new Vector3((float)i, (float)j, (float)k), new Vector3((float)(i + 1), (float)(j + 1), (float)k + 0.5f));
								if (boundingBox.Intersection(box5))
								{
									return true;
								}
							}
							if ((num8 & 8) != 0)
							{
								BoundingBox box6 = new BoundingBox(new Vector3((float)i, (float)j, (float)k), new Vector3((float)i + 0.5f, (float)(j + 1), (float)(k + 1)));
								if (boundingBox.Intersection(box6))
								{
									return true;
								}
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x04000D4D RID: 3405
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000D4E RID: 3406
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000D4F RID: 3407
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000D50 RID: 3408
		public SubsystemAmbientSounds m_subsystemAmbientSounds;

		// Token: 0x04000D51 RID: 3409
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000D52 RID: 3410
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000D53 RID: 3411
		public double m_nextCheckTime;

		// Token: 0x04000D54 RID: 3412
		public int m_fireTouchCount;

		// Token: 0x04000D55 RID: 3413
		public OnFireParticleSystem m_onFireParticleSystem;

		// Token: 0x04000D56 RID: 3414
		public float m_soundVolume;

		// Token: 0x04000D57 RID: 3415
		public float m_fireDuration;
	}
}
