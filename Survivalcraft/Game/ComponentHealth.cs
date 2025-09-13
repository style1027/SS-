using System;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.Event;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000239 RID: 569
	public class ComponentHealth : Component, IUpdateable
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x000BA1AD File Offset: 0x000B83AD
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x000BA1B5 File Offset: 0x000B83B5
		public string CauseOfDeath { get; set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x000BA1BE File Offset: 0x000B83BE
		// (set) Token: 0x06001333 RID: 4915 RVA: 0x000BA1C6 File Offset: 0x000B83C6
		public bool IsInvulnerable { get; set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x000BA1CF File Offset: 0x000B83CF
		// (set) Token: 0x06001335 RID: 4917 RVA: 0x000BA1DC File Offset: 0x000B83DC
		public float Health
		{
			get
			{
				return this.m_health.Get();
			}
			set
			{
				this.m_health.Set(value);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x000BA1EA File Offset: 0x000B83EA
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x000BA1F2 File Offset: 0x000B83F2
		public float HealthChange { get; set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x000BA1FB File Offset: 0x000B83FB
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x000BA203 File Offset: 0x000B8403
		public BreathingMode BreathingMode { get; set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x000BA20C File Offset: 0x000B840C
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x000BA214 File Offset: 0x000B8414
		public float Air { get; set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x000BA21D File Offset: 0x000B841D
		// (set) Token: 0x0600133D RID: 4925 RVA: 0x000BA225 File Offset: 0x000B8425
		public float AirCapacity { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600133E RID: 4926 RVA: 0x000BA22E File Offset: 0x000B842E
		// (set) Token: 0x0600133F RID: 4927 RVA: 0x000BA236 File Offset: 0x000B8436
		public bool CanStrand { get; set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06001340 RID: 4928 RVA: 0x000BA23F File Offset: 0x000B843F
		// (set) Token: 0x06001341 RID: 4929 RVA: 0x000BA24C File Offset: 0x000B844C
		public float AttackResilience
		{
			get
			{
				return this.m_attackResilice.Get();
			}
			set
			{
				this.m_attackResilice.Set(value);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x000BA25A File Offset: 0x000B845A
		// (set) Token: 0x06001343 RID: 4931 RVA: 0x000BA267 File Offset: 0x000B8467
		public float FallResilience
		{
			get
			{
				return this.m_fallResilience.Get();
			}
			set
			{
				this.m_fallResilience.Set(value);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x000BA275 File Offset: 0x000B8475
		// (set) Token: 0x06001345 RID: 4933 RVA: 0x000BA282 File Offset: 0x000B8482
		public float FireResilience
		{
			get
			{
				return this.m_fireResilience.Get();
			}
			set
			{
				this.m_fireResilience.Set(value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x000BA290 File Offset: 0x000B8490
		// (set) Token: 0x06001347 RID: 4935 RVA: 0x000BA298 File Offset: 0x000B8498
		public double? DeathTime { get; set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x000BA2A1 File Offset: 0x000B84A1
		// (set) Token: 0x06001349 RID: 4937 RVA: 0x000BA2A9 File Offset: 0x000B84A9
		public float CorpseDuration { get; set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000BA2B2 File Offset: 0x000B84B2
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600134B RID: 4939 RVA: 0x000BA2B8 File Offset: 0x000B84B8
		// (remove) Token: 0x0600134C RID: 4940 RVA: 0x000BA2F0 File Offset: 0x000B84F0
		public event Action<ComponentCreature> Attacked;

		// Token: 0x0600134D RID: 4941 RVA: 0x000BA328 File Offset: 0x000B8528
		public void Heal(float amount)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (CommonLib.WorkType == WorkType.Server && this.m_componentPlayer != null && this.m_componentPlayer.ComponentSleep.m_subsystemUpdate.UpdatesPerFrame == 1 && this.m_componentPlayer.ComponentSleep.IsSleeping)
			{
				amount *= this.m_subsystemGameInfo.WorldSettings.RecoverFator;
			}
			if (!CreatureHealthEventManager.Heal(this, amount))
			{
				return;
			}
			if (amount > 0f)
			{
				this.Health = MathUtils.Min(this.Health + amount, 1f);
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000BA3B8 File Offset: 0x000B85B8
		public void Injure(float amount, ComponentCreature attacker, bool ignoreInvulnerability, string cause)
		{
			bool pass = false;
			ModsManager.HookAction("OnCreatureInjure", delegate(ModLoader loader)
			{
				bool Skip;
				loader.OnCreatureInjure(this, amount, attacker, ignoreInvulnerability, cause, out Skip);
				pass = (pass || Skip);
				return false;
			});
			if (pass)
			{
				return;
			}
			if (amount <= 0f || (!ignoreInvulnerability && this.IsInvulnerable) || CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			if (!CreatureHealthEventManager.Injure(this, amount, attacker, cause))
			{
				return;
			}
			this.NetInjure(amount, attacker, cause);
			CommonLib.Net.QueuePackage(new ComponentHealthPackage(this, attacker, amount, cause, ignoreInvulnerability, false, ComponentHealthPackage.RequestInjureType.Unkonw));
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x000BA498 File Offset: 0x000B8698
		public void NetInjure(float amount, ComponentCreature attacker, string cause)
		{
			if (this.Health > 0f)
			{
				if (this.m_componentCreature.PlayerStats != null)
				{
					if (attacker != null)
					{
						this.m_componentCreature.PlayerStats.HitsReceived += 1L;
					}
					this.m_componentCreature.PlayerStats.TotalHealthLost += (double)MathUtils.Min(amount, this.Health);
				}
				this.Health = MathUtils.Max(this.Health - amount, 0f);
				if (this.Health == 0f)
				{
					this.CauseOfDeath = cause;
					if (CommonLib.WorkType != WorkType.Client)
					{
						ComponentHealthPackage componentHealthPackage = new ComponentHealthPackage(this);
						componentHealthPackage.m_cuase = this.CauseOfDeath;
						CommonLib.Net.QueuePackage(componentHealthPackage);
					}
					if (attacker != null)
					{
						ComponentPlayer player = base.Entity.FindComponent<ComponentPlayer>();
						ComponentPlayer player2 = attacker.Entity.FindComponent<ComponentPlayer>();
						if (player != null && player2 != null)
						{
							this.CauseOfDeath = string.Concat(new string[]
							{
								" 被 ",
								player2.PlayerData.Name,
								"(",
								player2.PlayerData.Client.CommunityAccountId,
								") 噶了"
							});
						}
					}
					if (this.m_componentCreature.PlayerStats != null)
					{
						this.m_componentCreature.PlayerStats.AddDeathRecord(new PlayerStats.DeathRecord
						{
							Day = this.m_subsystemTimeOfDay.Day,
							Location = this.m_componentCreature.ComponentBody.Position,
							Cause = cause
						});
					}
					if (attacker != null)
					{
						ComponentPlayer componentPlayer = attacker.Entity.FindComponent<ComponentPlayer>();
						if (componentPlayer != null)
						{
							if (this.m_componentPlayer != null)
							{
								componentPlayer.PlayerStats.PlayerKills += 1L;
							}
							else if (this.m_componentCreature.Category == CreatureCategory.LandPredator || this.m_componentCreature.Category == CreatureCategory.LandOther)
							{
								componentPlayer.PlayerStats.LandCreatureKills += 1L;
							}
							else if (this.m_componentCreature.Category == CreatureCategory.WaterPredator || this.m_componentCreature.Category == CreatureCategory.WaterOther)
							{
								componentPlayer.PlayerStats.WaterCreatureKills += 1L;
							}
							else
							{
								componentPlayer.PlayerStats.AirCreatureKills += 1L;
							}
							int num = (int)MathUtils.Ceiling(this.m_componentCreature.ComponentHealth.AttackResilience / 12f);
							for (int i = 0; i < num; i++)
							{
								Vector2 vector = this.m_random.Vector2(2.5f, 3.5f);
								this.m_subsystemPickables.AddPickable(248, 1, this.m_componentCreature.ComponentBody.Position, new Vector3?(new Vector3(vector.X, 6f, vector.Y)), null);
							}
						}
					}
				}
			}
			if (attacker != null)
			{
				Action<ComponentCreature> attacked = this.Attacked;
				if (attacked == null)
				{
					return;
				}
				attacked(attacker);
			}
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x000BA770 File Offset: 0x000B8970
		public void Update(float dt)
		{
			Vector3 position = this.m_componentCreature.ComponentBody.Position;
			if (this.Health > 0f && this.Health < 1f)
			{
				if (CommonLib.WorkType != WorkType.Client && Time.PeriodicEvent(2.0, 0.0))
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(this));
				}
				float num = 0f;
				if (this.m_componentPlayer != null)
				{
					if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless)
					{
						num = 0.016666668f;
					}
					else if (this.m_componentPlayer.ComponentSleep.SleepFactor == 1f && this.m_componentPlayer.ComponentVitalStats.Food > 0f)
					{
						num = 0.0016666667f;
					}
					else if (this.m_componentPlayer.ComponentVitalStats.Food > 0.5f)
					{
						num = 0.0011111111f;
					}
				}
				else
				{
					num = 0.0011111111f;
				}
				this.Heal(this.m_subsystemGameInfo.TotalElapsedGameTimeDelta * num);
			}
			if (this.BreathingMode == BreathingMode.Air)
			{
				int cellContents = this.m_subsystemTerrain.Terrain.GetCellContents(Terrain.ToCell(position.X), Terrain.ToCell(this.m_componentCreature.ComponentCreatureModel.EyePosition.Y), Terrain.ToCell(position.Z));
				this.Air = ((BlocksManager.Blocks[cellContents] is FluidBlock || position.Y > 259f) ? MathUtils.Saturate(this.Air - dt / this.AirCapacity) : 1f);
			}
			else if (this.BreathingMode == BreathingMode.Water)
			{
				this.Air = ((this.m_componentCreature.ComponentBody.ImmersionFactor > 0.25f) ? 1f : MathUtils.Saturate(this.Air - dt / this.AirCapacity));
			}
			if (this.m_componentCreature.ComponentBody.ImmersionFactor > 0f && this.m_componentCreature.ComponentBody.ImmersionFluidBlock is MagmaBlock)
			{
				string cause = LanguageControl.Get(ComponentHealth.fName, 1);
				this.Injure(2f * this.m_componentCreature.ComponentBody.ImmersionFactor * dt, null, false, cause);
				float num2 = 1.1f + 0.1f * (float)MathUtils.Sin(12.0 * this.m_subsystemTime.GameTime);
				this.m_redScreenFactor = MathUtils.Max(this.m_redScreenFactor, num2 * 1.5f * this.m_componentCreature.ComponentBody.ImmersionFactor);
			}
			float num3 = MathUtils.Abs(this.m_componentCreature.ComponentBody.CollisionVelocityChange.Y);
			if (!this.m_wasStanding && num3 > this.FallResilience)
			{
				float num4 = MathUtils.Sqr(MathUtils.Max(num3 - this.FallResilience, 0f)) / 15f;
				if (this.m_componentPlayer != null)
				{
					num4 /= this.m_componentPlayer.ComponentLevel.ResilienceFactor;
				}
				string cuase = LanguageControl.Get(ComponentHealth.fName, 2);
				bool flagMainRider = this.m_componentCreature.ComponentBody.ChildBodies.Count > 0 && this.m_componentCreature.ComponentBody.ChildBodies[0].Player != null && this.m_componentCreature.ComponentBody.ChildBodies[0].Player.PlayerData.IsMainPlayer;
				bool flagMainPlayer = this.m_componentPlayer != null && this.m_componentPlayer.PlayerData.IsMainPlayer;
				bool flagNoRider = this.m_componentCreature.ComponentBody.ChildBodies.Count == 0;
				if (CommonLib.WorkType == WorkType.Local)
				{
					this.Injure(num4, null, false, cuase);
				}
				if (CommonLib.WorkType == WorkType.Server)
				{
					if (flagMainPlayer || flagMainRider || flagNoRider)
					{
						this.Injure(num4, null, false, cuase);
					}
				}
				else if (flagMainPlayer || flagMainRider)
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(this, null, num4, cuase, false, true, ComponentHealthPackage.RequestInjureType.Fall));
				}
			}
			this.m_wasStanding = (this.m_componentCreature.ComponentBody.StandingOnValue != null || this.m_componentCreature.ComponentBody.StandingOnBody != null);
			if (position.Y < 0f && this.m_subsystemTime.PeriodicGameTimeEvent(2.0, 0.0))
			{
				this.Injure(0.1f, null, true, LanguageControl.Get(ComponentHealth.fName, 3));
				ComponentPlayer componentPlayer = this.m_componentPlayer;
				if (componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentHealth.fName, 4), Color.White, true, false);
				}
			}
			bool num5 = this.m_subsystemTime.PeriodicGameTimeEvent(1.0, 0.0);
			if (num5 && this.Air == 0f)
			{
				float num6 = 0.12f;
				if (this.m_componentPlayer != null)
				{
					num6 /= this.m_componentPlayer.ComponentLevel.ResilienceFactor;
				}
				this.Injure(num6, null, false, LanguageControl.Get(ComponentHealth.fName, 7));
			}
			if (num5 && (this.m_componentOnFire.IsOnFire || this.m_componentOnFire.TouchesFire))
			{
				bool flagMainRider2 = this.m_componentCreature.ComponentBody.ChildBodies.Count > 0 && this.m_componentCreature.ComponentBody.ChildBodies[0].Player != null && this.m_componentCreature.ComponentBody.ChildBodies[0].Player.PlayerData.IsMainPlayer;
				bool flagMainPlayer2 = this.m_componentPlayer != null && this.m_componentPlayer.PlayerData.IsMainPlayer;
				bool flagNoRider2 = this.m_componentCreature.ComponentBody.ChildBodies.Count == 0;
				float num7 = 1f / this.FireResilience;
				if (this.m_componentPlayer != null)
				{
					num7 /= this.m_componentPlayer.ComponentLevel.ResilienceFactor;
				}
				string cuase2 = LanguageControl.Get(ComponentHealth.fName, 5);
				if (CommonLib.WorkType == WorkType.Client && (flagMainPlayer2 || flagMainRider2))
				{
					CommonLib.Net.QueuePackage(new ComponentHealthPackage(this, null, num7, cuase2, false, true, ComponentHealthPackage.RequestInjureType.Fire));
				}
				if (CommonLib.WorkType == WorkType.Server)
				{
					if (flagMainPlayer2 || flagMainRider2 || flagNoRider2)
					{
						this.Injure(num7, this.m_componentOnFire.Attacker, false, LanguageControl.Get(ComponentHealth.fName, 5));
					}
				}
				else
				{
					this.Injure(num7, this.m_componentOnFire.Attacker, false, LanguageControl.Get(ComponentHealth.fName, 5));
				}
			}
			if (num5 && this.CanStrand && this.m_componentCreature.ComponentBody.ImmersionFactor < 0.25f)
			{
				int? standingOnValue = this.m_componentCreature.ComponentBody.StandingOnValue;
				int num8 = 0;
				if (!(standingOnValue.GetValueOrDefault() == num8 & standingOnValue != null) || this.m_componentCreature.ComponentBody.StandingOnBody != null)
				{
					this.Injure(0.05f, null, false, LanguageControl.Get(ComponentHealth.fName, 6));
				}
			}
			this.HealthChange = this.Health - this.m_lastHealth;
			this.m_lastHealth = this.Health;
			if (this.m_redScreenFactor > 0.01f)
			{
				this.m_redScreenFactor *= MathUtils.Pow(0.2f, dt);
			}
			else
			{
				this.m_redScreenFactor = 0f;
			}
			if (this.HealthChange < 0f)
			{
				this.m_componentCreature.ComponentCreatureSounds.PlayPainSound();
				this.m_redScreenFactor += -4f * this.HealthChange;
				ComponentPlayer componentPlayer2 = this.m_componentPlayer;
				if (componentPlayer2 != null)
				{
					componentPlayer2.ComponentGui.HealthBarWidget.Flash(MathUtils.Clamp((int)((0f - this.HealthChange) * 30f), 0, 10));
				}
			}
			if (this.m_componentPlayer != null)
			{
				this.m_componentPlayer.ComponentScreenOverlays.RedoutFactor = MathUtils.Max(this.m_componentPlayer.ComponentScreenOverlays.RedoutFactor, this.m_redScreenFactor);
			}
			if (this.m_componentPlayer != null)
			{
				this.m_componentPlayer.ComponentGui.HealthBarWidget.Value = this.Health;
			}
			if (this.Health == 0f && this.HealthChange < 0f)
			{
				bool pass = false;
				ModsManager.HookAction("DeadBeforeDrops", delegate(ModLoader loader)
				{
					bool Skip;
					loader.DeadBeforeDrops(this, out Skip);
					pass = (pass || Skip);
					return false;
				});
				if (!pass)
				{
					Vector3 position2 = this.m_componentCreature.ComponentBody.Position + new Vector3(0f, this.m_componentCreature.ComponentBody.BoxSize.Y / 2f, 0f);
					float x = this.m_componentCreature.ComponentBody.StanceBoxSize.X;
					this.m_subsystemParticles.AddParticleSystem(new KillParticleSystem(this.m_subsystemTerrain, position2, x));
					Vector3 position3 = (this.m_componentCreature.ComponentBody.BoundingBox.Min + this.m_componentCreature.ComponentBody.BoundingBox.Max) / 2f;
					foreach (IInventory item in base.Entity.FindComponents<IInventory>())
					{
						item.DropAllItems(position3);
					}
					this.DeathTime = new double?(this.m_subsystemGameInfo.TotalElapsedGameTime);
				}
			}
			if (this.Health <= 0f && this.CorpseDuration > 0f)
			{
				double? num9 = this.m_subsystemGameInfo.TotalElapsedGameTime - this.DeathTime;
				double num10 = (double)this.CorpseDuration;
				if (num9.GetValueOrDefault() > num10 & num9 != null)
				{
					this.m_componentCreature.ComponentSpawn.Despawn();
				}
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x000BB178 File Offset: 0x000B9378
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTimeOfDay = base.Project.FindSubsystem<SubsystemTimeOfDay>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>();
			this.m_componentOnFire = base.Entity.FindComponent<ComponentOnFire>(true);
			this.AttackResilience = valuesDictionary.GetValue<float>("AttackResilience");
			this.FallResilience = valuesDictionary.GetValue<float>("FallResilience");
			this.FireResilience = valuesDictionary.GetValue<float>("FireResilience");
			this.CorpseDuration = valuesDictionary.GetValue<float>("CorpseDuration");
			this.BreathingMode = valuesDictionary.GetValue<BreathingMode>("BreathingMode");
			this.CanStrand = valuesDictionary.GetValue<bool>("CanStrand");
			this.Health = valuesDictionary.GetValue<float>("Health");
			this.Air = valuesDictionary.GetValue<float>("Air");
			this.AirCapacity = valuesDictionary.GetValue<float>("AirCapacity");
			double value = valuesDictionary.GetValue<double>("DeathTime");
			this.DeathTime = ((value >= 0.0) ? new double?(value) : null);
			this.CauseOfDeath = valuesDictionary.GetValue<string>("CauseOfDeath");
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative && base.Entity.FindComponent<ComponentPlayer>() != null)
			{
				this.IsInvulnerable = true;
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000BB328 File Offset: 0x000B9528
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("Health", this.Health);
			valuesDictionary.SetValue<float>("Air", this.Air);
			if (this.DeathTime != null)
			{
				valuesDictionary.SetValue<double?>("DeathTime", this.DeathTime);
			}
			if (!string.IsNullOrEmpty(this.CauseOfDeath))
			{
				valuesDictionary.SetValue<string>("CauseOfDeath", this.CauseOfDeath);
			}
		}

		// Token: 0x04000C42 RID: 3138
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000C43 RID: 3139
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x04000C44 RID: 3140
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000C45 RID: 3141
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000C46 RID: 3142
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000C47 RID: 3143
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000C48 RID: 3144
		public ComponentCreature m_componentCreature;

		// Token: 0x04000C49 RID: 3145
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000C4A RID: 3146
		public ComponentOnFire m_componentOnFire;

		// Token: 0x04000C4B RID: 3147
		public float m_lastHealth;

		// Token: 0x04000C4C RID: 3148
		public bool m_wasStanding;

		// Token: 0x04000C4D RID: 3149
		public float m_redScreenFactor;

		// Token: 0x04000C4E RID: 3150
		public static string fName = "ComponentHealth";

		// Token: 0x04000C4F RID: 3151
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000C52 RID: 3154
		private SafeFloat m_health = new SafeFloat();

		// Token: 0x04000C58 RID: 3160
		private SafeFloat m_attackResilice = new SafeFloat();

		// Token: 0x04000C59 RID: 3161
		private SafeFloat m_fallResilience = new SafeFloat();

		// Token: 0x04000C5A RID: 3162
		private SafeFloat m_fireResilience = new SafeFloat();
	}
}
