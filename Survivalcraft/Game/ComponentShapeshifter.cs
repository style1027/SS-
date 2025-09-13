using System;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000256 RID: 598
	public class ComponentShapeshifter : Component, IUpdateable
	{
		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x000CC72C File Offset: 0x000CA92C
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x000CC734 File Offset: 0x000CA934
		public bool IsEnabled { get; set; }

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x000CC73D File Offset: 0x000CA93D
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000CC740 File Offset: 0x000CA940
		public void Update(float dt)
		{
			bool areSupernaturalCreaturesEnabled = this.m_subsystemGameInfo.WorldSettings.AreSupernaturalCreaturesEnabled;
			if (this.IsEnabled && !this.m_componentSpawn.IsDespawning && this.m_componentHealth.Health > 0f)
			{
				if (!areSupernaturalCreaturesEnabled && !string.IsNullOrEmpty(this.m_dayEntityTemplateName))
				{
					this.ShapeshiftTo(this.m_dayEntityTemplateName);
				}
				else if (this.m_subsystemSky.SkyLightIntensity > 0.25f && !string.IsNullOrEmpty(this.m_dayEntityTemplateName))
				{
					this.m_timeToSwitch -= 2f * dt;
					if (this.m_timeToSwitch <= 0f)
					{
						this.ShapeshiftTo(this.m_dayEntityTemplateName);
					}
				}
				else if (areSupernaturalCreaturesEnabled && this.m_subsystemSky.SkyLightIntensity < 0.1f && (this.m_subsystemSky.MoonPhase == 0 || this.m_subsystemSky.MoonPhase == 4) && !string.IsNullOrEmpty(this.m_nightEntityTemplateName))
				{
					this.m_timeToSwitch -= dt;
					if (this.m_timeToSwitch <= 0f)
					{
						this.ShapeshiftTo(this.m_nightEntityTemplateName);
					}
				}
			}
			if (!string.IsNullOrEmpty(this.m_spawnEntityTemplateName))
			{
				if (this.m_particleSystem == null)
				{
					this.m_particleSystem = new ShapeshiftParticleSystem();
					this.m_subsystemParticles.AddParticleSystem(this.m_particleSystem);
				}
				this.m_particleSystem.BoundingBox = this.m_componentBody.BoundingBox;
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x000CC8A8 File Offset: 0x000CAAA8
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_componentSpawn = base.Entity.FindComponent<ComponentSpawn>(true);
			this.m_componentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.m_componentHealth = base.Entity.FindComponent<ComponentHealth>(true);
			this.m_dayEntityTemplateName = valuesDictionary.GetValue<string>("DayEntityTemplateName");
			this.m_nightEntityTemplateName = valuesDictionary.GetValue<string>("NightEntityTemplateName");
			float value = valuesDictionary.GetValue<float>("Probability");
			if (!string.IsNullOrEmpty(this.m_dayEntityTemplateName))
			{
				DatabaseManager.FindEntityValuesDictionary(this.m_dayEntityTemplateName, true);
			}
			if (!string.IsNullOrEmpty(this.m_nightEntityTemplateName))
			{
				DatabaseManager.FindEntityValuesDictionary(this.m_nightEntityTemplateName, true);
			}
			this.m_timeToSwitch = ComponentShapeshifter.s_random.Float(3f, 15f);
			this.IsEnabled = (ComponentShapeshifter.s_random.Float(0f, 1f) < value);
			this.m_componentSpawn.Despawned += this.ComponentSpawn_Despawned;
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x000CC9E4 File Offset: 0x000CABE4
		public void ShapeshiftTo(string entityTemplateName)
		{
			if (string.IsNullOrEmpty(this.m_spawnEntityTemplateName))
			{
				this.m_spawnEntityTemplateName = entityTemplateName;
				this.m_componentSpawn.DespawnDuration = 3f;
				this.m_componentSpawn.Despawn();
				this.m_subsystemAudio.PlaySound("Audio/Shapeshift", 1f, 0f, this.m_componentBody.Position, 3f, true);
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x000CCA4C File Offset: 0x000CAC4C
		public void ComponentSpawn_Despawned(ComponentSpawn componentSpawn)
		{
			if (this.m_componentHealth.Health > 0f && !string.IsNullOrEmpty(this.m_spawnEntityTemplateName) && CommonLib.WorkType != WorkType.Client)
			{
				Entity entity = DatabaseManager.CreateEntity(base.Project, this.m_spawnEntityTemplateName, true);
				ComponentBody componentBody = entity.FindComponent<ComponentBody>(true);
				componentBody.Position = this.m_componentBody.Position;
				componentBody.Rotation = this.m_componentBody.Rotation;
				componentBody.Velocity = this.m_componentBody.Velocity;
				entity.FindComponent<ComponentSpawn>(true).SpawnDuration = 0.5f;
				base.Project.AddEntity(entity);
			}
			if (this.m_particleSystem != null)
			{
				this.m_particleSystem.Stopped = true;
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x000CCB02 File Offset: 0x000CAD02
		public override void OnEntityRemoved()
		{
			if (this.m_particleSystem != null)
			{
				this.m_particleSystem.Stopped = true;
			}
		}

		// Token: 0x04000DFB RID: 3579
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000DFC RID: 3580
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000DFD RID: 3581
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000DFE RID: 3582
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000DFF RID: 3583
		public ComponentSpawn m_componentSpawn;

		// Token: 0x04000E00 RID: 3584
		public ComponentBody m_componentBody;

		// Token: 0x04000E01 RID: 3585
		public ComponentHealth m_componentHealth;

		// Token: 0x04000E02 RID: 3586
		public ShapeshiftParticleSystem m_particleSystem;

		// Token: 0x04000E03 RID: 3587
		public string m_nightEntityTemplateName;

		// Token: 0x04000E04 RID: 3588
		public string m_dayEntityTemplateName;

		// Token: 0x04000E05 RID: 3589
		public float m_timeToSwitch;

		// Token: 0x04000E06 RID: 3590
		public string m_spawnEntityTemplateName;

		// Token: 0x04000E07 RID: 3591
		public static Random s_random = new Random();
	}
}
