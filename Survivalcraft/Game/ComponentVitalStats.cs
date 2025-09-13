using System;
using System.Collections.Generic;
using System.Globalization;
using Engine;
using Engine.Audio;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000262 RID: 610
	public class ComponentVitalStats : Component, IUpdateable
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060015FA RID: 5626 RVA: 0x000CFCCE File Offset: 0x000CDECE
		// (set) Token: 0x060015FB RID: 5627 RVA: 0x000CFCDB File Offset: 0x000CDEDB
		public float Food
		{
			get
			{
				return this.m_food.Get();
			}
			set
			{
				this.m_food.Set(MathUtils.Saturate(value));
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x000CFCEE File Offset: 0x000CDEEE
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x000CFCFB File Offset: 0x000CDEFB
		public float Stamina
		{
			get
			{
				return this.m_stamina.Get();
			}
			set
			{
				this.m_stamina.Set(MathUtils.Saturate(value));
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x000CFD0E File Offset: 0x000CDF0E
		// (set) Token: 0x060015FF RID: 5631 RVA: 0x000CFD1B File Offset: 0x000CDF1B
		public float Sleep
		{
			get
			{
				return this.m_sleep.Get();
			}
			set
			{
				this.m_sleep.Set(MathUtils.Saturate(value));
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001600 RID: 5632 RVA: 0x000CFD2E File Offset: 0x000CDF2E
		// (set) Token: 0x06001601 RID: 5633 RVA: 0x000CFD3B File Offset: 0x000CDF3B
		public float Temperature
		{
			get
			{
				return this.m_temperature.Get();
			}
			set
			{
				this.m_temperature.Set(MathUtils.Clamp(value, 0f, 24f));
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001602 RID: 5634 RVA: 0x000CFD58 File Offset: 0x000CDF58
		// (set) Token: 0x06001603 RID: 5635 RVA: 0x000CFD65 File Offset: 0x000CDF65
		public float Wetness
		{
			get
			{
				return this.m_wetness.Get();
			}
			set
			{
				this.m_wetness.Set(MathUtils.Saturate(value));
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001604 RID: 5636 RVA: 0x000CFD78 File Offset: 0x000CDF78
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000CFD7B File Offset: 0x000CDF7B
		public bool Eat(IInventory inventory, int slotIndex, int value)
		{
			return this.NetEat(inventory, slotIndex, value);
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000CFD88 File Offset: 0x000CDF88
		public bool NetEat(IInventory inventory, int slotIndex, int value)
		{
			int num = Terrain.ExtractContents(value);
			Block obj = BlocksManager.Blocks[num];
			float num2 = obj.GetNutritionalValue(value);
			float sicknessProbability = obj.GetSicknessProbability(value);
			if (num2 <= 0f)
			{
				return false;
			}
			if (this.m_componentPlayer.ComponentSickness.IsSick && sicknessProbability > 0f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 1), Color.White, true, true);
				return false;
			}
			if (this.Food >= 0.98f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 2), Color.White, true, true);
				return false;
			}
			this.m_subsystemAudio.PlayRandomSound("Audio/Creatures/HumanEat", 1f, this.m_random.Float(-0.2f, 0.2f), this.m_componentPlayer.ComponentBody.Position, 2f, 0f);
			if (this.m_componentPlayer.ComponentSickness.IsSick)
			{
				num2 *= 0.75f;
			}
			this.Food += num2;
			float value2;
			this.m_satiation.TryGetValue(num, out value2);
			value2 += MathUtils.Max(num2, 0.5f);
			this.m_satiation[num] = value2;
			if (this.m_componentPlayer.ComponentSickness.IsSick)
			{
				this.m_componentPlayer.ComponentSickness.NauseaEffect();
			}
			else if (sicknessProbability >= 0.5f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 3), Color.White, true, true);
			}
			else if (sicknessProbability > 0f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 4), Color.White, true, true);
			}
			else if (value2 > 2.5f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 5), Color.White, true, true);
			}
			else if (value2 > 2f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 6), Color.White, true, true);
			}
			else if (this.Food > 0.85f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 7), Color.White, true, true);
			}
			else
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 8), Color.White, true, false);
			}
			if (this.m_random.Bool(sicknessProbability) || value2 > 3.5f)
			{
				this.m_componentPlayer.ComponentSickness.StartSickness();
			}
			this.m_componentPlayer.PlayerStats.FoodItemsEaten += 1L;
			return true;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000D003F File Offset: 0x000CE23F
		public void MakeSleepy(float sleepValue)
		{
			this.Sleep = MathUtils.Min(this.Sleep, sleepValue);
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000D0054 File Offset: 0x000CE254
		public void Update(float dt)
		{
			if (this.m_componentPlayer.ComponentHealth.Health > 0f)
			{
				this.UpdateFood();
				this.UpdateStamina();
				this.UpdateSleep();
				this.UpdateTemperature();
				this.UpdateWetness();
				if (CommonLib.WorkType == WorkType.Client)
				{
					if (Time.PeriodicEvent(1.0, 0.5))
					{
						CommonLib.Net.QueuePackage(new ComponentVitalStatPackage(this));
						return;
					}
				}
				else if (Time.PeriodicEvent(1.0, 0.5))
				{
					CommonLib.Net.QueuePackage(new ComponentVitalStatPackage(this));
					return;
				}
			}
			else
			{
				this.DisposeSound();
			}
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x000D00F8 File Offset: 0x000CE2F8
		public void DisposeSound()
		{
			if (this.m_pantingSound != null)
			{
				this.m_pantingSound.Stop();
				this.m_pantingSound.Dispose();
				this.m_pantingSound = null;
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x000D0120 File Offset: 0x000CE320
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemMetersBlockBehavior = base.Project.FindSubsystem<SubsystemMetersBlockBehavior>(true);
			this.m_subsystemWeather = base.Project.FindSubsystem<SubsystemWeather>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.Food = valuesDictionary.GetValue<float>("Food");
			this.Stamina = valuesDictionary.GetValue<float>("Stamina");
			this.Sleep = valuesDictionary.GetValue<float>("Sleep");
			this.Temperature = valuesDictionary.GetValue<float>("Temperature");
			this.Wetness = valuesDictionary.GetValue<float>("Wetness");
			this.m_lastFood = this.Food;
			this.m_lastStamina = this.Stamina;
			this.m_lastSleep = this.Sleep;
			this.m_lastTemperature = this.Temperature;
			this.m_lastWetness = this.Wetness;
			this.m_environmentTemperature = this.Temperature;
			this.m_pantingSound = this.m_subsystemAudio.CreateSound("Audio/HumanPanting");
			this.m_pantingSound.IsLooped = true;
			foreach (KeyValuePair<string, object> item in valuesDictionary.GetValue<ValuesDictionary>("Satiation"))
			{
				this.m_satiation[int.Parse(item.Key, CultureInfo.InvariantCulture)] = (float)item.Value;
			}
			this.m_componentPlayer.ComponentHealth.Attacked += delegate(ComponentCreature <p0>)
			{
				this.m_lastAttackedTime = new double?(this.m_subsystemTime.GameTime);
			};
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x000D02DC File Offset: 0x000CE4DC
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			valuesDictionary.SetValue<float>("Food", this.Food);
			valuesDictionary.SetValue<float>("Stamina", this.Stamina);
			valuesDictionary.SetValue<float>("Sleep", this.Sleep);
			valuesDictionary.SetValue<float>("Temperature", this.Temperature);
			valuesDictionary.SetValue<float>("Wetness", this.Wetness);
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Satiation", valuesDictionary2);
			foreach (KeyValuePair<int, float> item in this.m_satiation)
			{
				if (item.Value > 0f)
				{
					valuesDictionary2.SetValue<float>(item.Key.ToString(CultureInfo.InvariantCulture), item.Value);
				}
			}
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x000D03C0 File Offset: 0x000CE5C0
		public override void OnEntityRemoved()
		{
			this.DisposeSound();
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x000D03C8 File Offset: 0x000CE5C8
		public override void Dispose()
		{
			base.Dispose();
			this.DisposeSound();
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x000D03D8 File Offset: 0x000CE5D8
		public void UpdateFood()
		{
			float gameTimeDelta = this.m_subsystemTime.GameTimeDelta;
			float num = (this.m_componentPlayer.ComponentLocomotion.LastWalkOrder != null) ? this.m_componentPlayer.ComponentLocomotion.LastWalkOrder.Value.Length() : 0f;
			float lastJumpOrder = this.m_componentPlayer.ComponentLocomotion.LastJumpOrder;
			float num2 = this.m_componentPlayer.ComponentCreatureModel.EyePosition.Y - this.m_componentPlayer.ComponentBody.Position.Y;
			bool flag = this.m_componentPlayer.ComponentBody.ImmersionDepth > num2;
			bool flag2 = this.m_componentPlayer.ComponentBody.ImmersionFactor > 0.33f && this.m_componentPlayer.ComponentBody.StandingOnValue == null;
			bool flag3 = this.m_subsystemTime.PeriodicGameTimeEvent(240.0, 13.0) && !this.m_componentPlayer.ComponentSickness.IsSick;
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				float hungerFactor = this.m_componentPlayer.ComponentLevel.HungerFactor;
				if (CommonLib.WorkType == WorkType.Server && this.m_componentPlayer.ComponentSleep.m_subsystemUpdate.UpdatesPerFrame == 1 && this.m_componentPlayer.ComponentSleep.IsSleeping)
				{
					hungerFactor *= this.m_subsystemGameInfo.WorldSettings.RecoverFator;
				}
				this.Food -= hungerFactor * gameTimeDelta / 2880f;
				if (flag2 || flag)
				{
					this.Food -= hungerFactor * gameTimeDelta * num / 1440f;
				}
				else
				{
					this.Food -= hungerFactor * gameTimeDelta * num / 2880f;
				}
				this.Food -= hungerFactor * lastJumpOrder / 1200f;
				if (this.m_componentPlayer.ComponentMiner.DigCellFace != null)
				{
					this.Food -= hungerFactor * gameTimeDelta / 2880f;
				}
				if (!this.m_componentPlayer.ComponentSleep.IsSleeping)
				{
					if (this.Food <= 0f)
					{
						if (this.m_subsystemTime.PeriodicGameTimeEvent(50.0, 0.0))
						{
							this.m_componentPlayer.ComponentHealth.Injure(0.05f, null, false, LanguageControl.Get(ComponentVitalStats.fName, 9));
							this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 10), Color.White, true, false);
							this.m_componentPlayer.ComponentGui.FoodBarWidget.Flash(10);
						}
					}
					else if (this.Food < 0.1f && (this.m_lastFood >= 0.1f || flag3))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 11), Color.White, true, true);
					}
					else if (this.Food < 0.25f && (this.m_lastFood >= 0.25f || flag3))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 12), Color.White, true, true);
					}
					else if (this.Food < 0.5f && (this.m_lastFood >= 0.5f || flag3))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 13), Color.White, true, false);
					}
				}
			}
			else
			{
				this.Food = 0.9f;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(1.0, -0.01))
			{
				this.m_satiationList.Clear();
				this.m_satiationList.AddRange(this.m_satiation);
				this.m_satiation.Clear();
				foreach (KeyValuePair<int, float> satiation in this.m_satiationList)
				{
					float num3 = MathUtils.Max(satiation.Value - 0.00041666668f, 0f);
					if (num3 > 0f)
					{
						this.m_satiation.Add(satiation.Key, num3);
					}
				}
			}
			this.m_lastFood = this.Food;
			this.m_componentPlayer.ComponentGui.FoodBarWidget.Value = this.Food;
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000D0888 File Offset: 0x000CEA88
		public void UpdateStamina()
		{
			float gameTimeDelta = this.m_subsystemTime.GameTimeDelta;
			float num = (this.m_componentPlayer.ComponentLocomotion.LastWalkOrder != null) ? this.m_componentPlayer.ComponentLocomotion.LastWalkOrder.Value.Length() : 0f;
			float lastJumpOrder = this.m_componentPlayer.ComponentLocomotion.LastJumpOrder;
			float num2 = this.m_componentPlayer.ComponentCreatureModel.EyePosition.Y - this.m_componentPlayer.ComponentBody.Position.Y;
			bool flag = this.m_componentPlayer.ComponentBody.ImmersionDepth > num2;
			bool flag2 = this.m_componentPlayer.ComponentBody.ImmersionFactor > 0.33f && this.m_componentPlayer.ComponentBody.StandingOnValue == null;
			bool isPuking = this.m_componentPlayer.ComponentSickness.IsPuking;
			if (this.m_subsystemGameInfo.WorldSettings.GameMode < GameMode.Survival || !this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				this.Stamina = 1f;
				this.ApplyDensityModifier(0f);
				this.DisposeSound();
				return;
			}
			float num3 = 1f / MathUtils.Max(this.m_componentPlayer.ComponentLevel.SpeedFactor, 0.75f);
			if (this.m_componentPlayer.ComponentSickness.IsSick || this.m_componentPlayer.ComponentFlu.HasFlu)
			{
				num3 *= 5f;
			}
			this.Stamina += gameTimeDelta * 0.07f;
			this.Stamina -= 0.025f * lastJumpOrder * num3;
			if (flag2 || flag)
			{
				this.Stamina -= gameTimeDelta * (0.07f + 0.006f * num3 + 0.008f * num);
			}
			else
			{
				this.Stamina -= gameTimeDelta * (0.07f + 0.006f * num3) * num;
			}
			if (!flag2 && !flag && this.Stamina < 0.33f && this.m_lastStamina >= 0.33f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 14), Color.White, true, false);
			}
			if ((flag2 || flag) && this.Stamina < 0.4f && this.m_lastStamina >= 0.4f)
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 15), Color.White, true, true);
			}
			if (this.Stamina < 0.1f)
			{
				if (flag2 || flag)
				{
					if (this.m_subsystemTime.PeriodicGameTimeEvent(5.0, 0.0))
					{
						this.m_componentPlayer.ComponentHealth.Injure(0.05f, null, false, LanguageControl.Get(ComponentVitalStats.fName, 16));
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 17), Color.White, true, false);
					}
					if (this.m_random.Float(0f, 1f) < 1f * gameTimeDelta)
					{
						this.m_componentPlayer.ComponentLocomotion.JumpOrder = 1f;
					}
				}
				else if (this.m_subsystemTime.PeriodicGameTimeEvent(5.0, 0.0))
				{
					this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 18), Color.White, true, true);
				}
			}
			this.m_lastStamina = this.Stamina;
			float num4 = MathUtils.Saturate(2f * (0.5f - this.Stamina));
			if (!flag && num4 > 0f)
			{
				if (this.m_pantingSound == null)
				{
					this.m_pantingSound = this.m_subsystemAudio.CreateSound("Audio/HumanPanting");
					this.m_pantingSound.IsLooped = true;
				}
				float num5 = (this.m_componentPlayer.PlayerData.PlayerClass == PlayerClass.Female) ? 0.2f : 0f;
				this.m_pantingSound.Volume = 1f * SettingsManager.SoundsVolume * MathUtils.Saturate(1f * num4) * MathUtils.Lerp(0.8f, 1f, SimplexNoise.Noise((float)MathUtils.Remainder(3.0 * Time.RealTime + 100.0, 1000.0)));
				this.m_pantingSound.Pitch = AudioManager.ToEnginePitch(num5 + MathUtils.Lerp(-0.15f, 0.05f, num4) * MathUtils.Lerp(0.8f, 1.2f, SimplexNoise.Noise((float)MathUtils.Remainder(3.0 * Time.RealTime + 200.0, 1000.0))));
				this.m_pantingSound.Play();
			}
			else
			{
				this.DisposeSound();
			}
			float num6 = MathUtils.Saturate(3f * (0.33f - this.Stamina));
			if (num6 > 0f && SimplexNoise.Noise((float)MathUtils.Remainder(Time.RealTime, 1000.0)) < num6)
			{
				this.ApplyDensityModifier(0.6f);
				return;
			}
			this.ApplyDensityModifier(0f);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000D0DC0 File Offset: 0x000CEFC0
		public void UpdateSleep()
		{
			float gameTimeDelta = this.m_subsystemTime.GameTimeDelta;
			bool flag = this.m_componentPlayer.ComponentBody.ImmersionFactor > 0.05f;
			bool flag2 = this.m_subsystemTime.PeriodicGameTimeEvent(240.0, 9.0);
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				if (this.m_componentPlayer.ComponentSleep.SleepFactor == 1f)
				{
					this.Sleep += 0.05f * gameTimeDelta;
				}
				else if (!flag)
				{
					if (this.m_lastAttackedTime != null)
					{
						double? num3 = this.m_subsystemTime.GameTime - this.m_lastAttackedTime;
						double num4 = 10.0;
						if (!(num3.GetValueOrDefault() > num4 & num3 != null))
						{
							goto IL_37D;
						}
					}
					float amount = gameTimeDelta / 1800f;
					this.Sleep -= amount;
					if (this.Sleep < 0.075f && (this.m_lastSleep >= 0.075f || flag2))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 19), Color.White, true, true);
						this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
					}
					else if (this.Sleep < 0.2f && (this.m_lastSleep >= 0.2f || flag2))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 20), Color.White, true, true);
						this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
					}
					else if (this.Sleep < 0.33f && (this.m_lastSleep >= 0.33f || flag2))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 21), Color.White, true, false);
					}
					else if (this.Sleep < 0.5f && (this.m_lastSleep >= 0.5f || flag2))
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 22), Color.White, true, false);
					}
					if (this.Sleep < 0.075f)
					{
						float num = MathUtils.Lerp(0.05f, 0.2f, (0.075f - this.Sleep) / 0.075f);
						float x = (this.Sleep < 0.0375f) ? this.m_random.Float(3f, 6f) : this.m_random.Float(2f, 4f);
						if (this.m_random.Float(0f, 1f) < num * gameTimeDelta)
						{
							this.m_sleepBlackoutDuration = MathUtils.Max(this.m_sleepBlackoutDuration, x);
							this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
						}
					}
					if (this.Sleep <= 0f && !this.m_componentPlayer.ComponentSleep.IsSleeping)
					{
						this.m_componentPlayer.ComponentSleep.Sleep(false);
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 23), Color.White, true, true);
						this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
					}
				}
			}
			else
			{
				this.Sleep = 0.9f;
			}
			IL_37D:
			this.m_lastSleep = this.Sleep;
			this.m_sleepBlackoutDuration -= gameTimeDelta;
			float num2 = MathUtils.Saturate(0.5f * this.m_sleepBlackoutDuration);
			this.m_sleepBlackoutFactor = MathUtils.Saturate(this.m_sleepBlackoutFactor + 2f * gameTimeDelta * (num2 - this.m_sleepBlackoutFactor));
			if (!this.m_componentPlayer.ComponentSleep.IsSleeping)
			{
				this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor = MathUtils.Max(this.m_sleepBlackoutFactor, this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor);
				if ((double)this.m_sleepBlackoutFactor > 0.01)
				{
					this.m_componentPlayer.ComponentScreenOverlays.FloatingMessage = LanguageControl.Get(ComponentVitalStats.fName, 24);
					this.m_componentPlayer.ComponentScreenOverlays.FloatingMessageFactor = MathUtils.Saturate(10f * (this.m_sleepBlackoutFactor - 0.9f));
				}
			}
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000D1230 File Offset: 0x000CF430
		public void UpdateTemperature()
		{
			float gameTimeDelta = this.m_subsystemTime.GameTimeDelta;
			bool flag = this.m_subsystemTime.PeriodicGameTimeEvent(300.0, 17.0);
			float num = this.m_componentPlayer.ComponentClothing.Insulation * MathUtils.Lerp(1f, 0.05f, MathUtils.Saturate(4f * this.Wetness));
			if (this.m_subsystemGameInfo.WorldSettings.GameMode <= GameMode.Survival)
			{
				num = num * 1.5f + 1f;
			}
			string arg;
			switch (this.m_componentPlayer.ComponentClothing.LeastInsulatedSlot)
			{
			case ClothingSlot.Head:
				arg = LanguageControl.Get(ComponentVitalStats.fName, 41);
				break;
			case ClothingSlot.Torso:
				arg = LanguageControl.Get(ComponentVitalStats.fName, 42);
				break;
			case ClothingSlot.Legs:
				arg = LanguageControl.Get(ComponentVitalStats.fName, 43);
				break;
			default:
				arg = LanguageControl.Get(ComponentVitalStats.fName, 44);
				break;
			}
			if (this.m_subsystemTime.PeriodicGameTimeEvent(2.0, 2.0 * (double)this.GetHashCode() % 1000.0 / 1000.0))
			{
				int x = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.X);
				int y = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.Y + 0.1f);
				int z = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.Z);
				this.m_subsystemMetersBlockBehavior.CalculateTemperature(x, y, z, 12f, num, out this.m_environmentTemperature, out this.m_environmentTemperatureFlux);
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled)
			{
				float num2 = this.m_environmentTemperature - this.Temperature;
				float num3 = 0.01f + 0.005f * this.m_environmentTemperatureFlux;
				this.Temperature += MathUtils.Saturate(num3 * gameTimeDelta) * num2;
			}
			else
			{
				this.Temperature = 12f;
			}
			if (this.Temperature <= 0f)
			{
				this.m_componentPlayer.ComponentHealth.Injure(1f, null, false, LanguageControl.Get(ComponentVitalStats.fName, 25));
			}
			else if (this.Temperature < 3f)
			{
				if (this.m_subsystemTime.PeriodicGameTimeEvent(10.0, 0.0))
				{
					this.m_componentPlayer.ComponentHealth.Injure(0.05f, null, false, LanguageControl.Get(ComponentVitalStats.fName, 26));
					string text = (this.Wetness > 0f) ? string.Format(LanguageControl.Get(ComponentVitalStats.fName, 27), arg) : ((num >= 1f) ? string.Format(LanguageControl.Get(ComponentVitalStats.fName, 28), arg) : string.Format(LanguageControl.Get(ComponentVitalStats.fName, 29), arg));
					this.m_componentPlayer.ComponentGui.DisplaySmallMessage(text, Color.White, true, false);
					this.m_componentPlayer.ComponentGui.TemperatureBarWidget.Flash(10);
				}
			}
			else if (this.Temperature < 6f && (this.m_lastTemperature >= 6f || flag))
			{
				string text2 = (this.Wetness > 0f) ? string.Format(LanguageControl.Get(ComponentVitalStats.fName, 30), arg) : ((num >= 1f) ? string.Format(LanguageControl.Get(ComponentVitalStats.fName, 31), arg) : string.Format(LanguageControl.Get(ComponentVitalStats.fName, 32), arg));
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(text2, Color.White, true, true);
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.Flash(10);
			}
			else if (this.Temperature < 8f && (this.m_lastTemperature >= 8f || flag))
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 33), Color.White, true, false);
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.Flash(10);
			}
			if (this.Temperature >= 24f)
			{
				if (this.m_subsystemTime.PeriodicGameTimeEvent(10.0, 0.0))
				{
					this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 34), Color.White, true, false);
					this.m_componentPlayer.ComponentHealth.Injure(0.05f, null, false, LanguageControl.Get(ComponentVitalStats.fName, 35));
					this.m_componentPlayer.ComponentGui.TemperatureBarWidget.Flash(10);
				}
				if (this.m_subsystemTime.PeriodicGameTimeEvent(8.0, 0.0))
				{
					this.m_temperatureBlackoutDuration = MathUtils.Max(this.m_temperatureBlackoutDuration, 6f);
					this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
				}
			}
			else if (this.Temperature > 20f && this.m_subsystemTime.PeriodicGameTimeEvent(10.0, 0.0))
			{
				this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 36), Color.White, true, false);
				this.m_temperatureBlackoutDuration = MathUtils.Max(this.m_temperatureBlackoutDuration, 3f);
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.Flash(10);
				this.m_componentPlayer.ComponentCreatureSounds.PlayMoanSound();
			}
			this.m_lastTemperature = this.Temperature;
			this.m_componentPlayer.ComponentScreenOverlays.IceFactor = MathUtils.Saturate(1f - this.Temperature / 6f);
			this.m_temperatureBlackoutDuration -= gameTimeDelta;
			float num4 = MathUtils.Saturate(0.5f * this.m_temperatureBlackoutDuration);
			this.m_temperatureBlackoutFactor = MathUtils.Saturate(this.m_temperatureBlackoutFactor + 2f * gameTimeDelta * (num4 - this.m_temperatureBlackoutFactor));
			this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor = MathUtils.Max(this.m_temperatureBlackoutFactor, this.m_componentPlayer.ComponentScreenOverlays.BlackoutFactor);
			if ((double)this.m_temperatureBlackoutFactor > 0.01)
			{
				this.m_componentPlayer.ComponentScreenOverlays.FloatingMessage = LanguageControl.Get(ComponentVitalStats.fName, 37);
				this.m_componentPlayer.ComponentScreenOverlays.FloatingMessageFactor = MathUtils.Saturate(10f * (this.m_temperatureBlackoutFactor - 0.9f));
			}
			if (this.m_environmentTemperature > 22f)
			{
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Temperature6", null);
				return;
			}
			if (this.m_environmentTemperature > 18f)
			{
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Temperature5", null);
				return;
			}
			if (this.m_environmentTemperature > 14f)
			{
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Temperature4", null);
				return;
			}
			if (this.m_environmentTemperature > 10f)
			{
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Temperature3", null);
				return;
			}
			if (this.m_environmentTemperature > 6f)
			{
				this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ContentManager.Get<Subtexture>("Textures/Atlas/Temperature2", null);
				return;
			}
			this.m_componentPlayer.ComponentGui.TemperatureBarWidget.BarSubtexture = ((this.m_environmentTemperature > 2f) ? ContentManager.Get<Subtexture>("Textures/Atlas/Temperature1", null) : ContentManager.Get<Subtexture>("Textures/Atlas/Temperature0", null));
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x000D19D4 File Offset: 0x000CFBD4
		public void UpdateWetness()
		{
			float gameTimeDelta = this.m_subsystemTime.GameTimeDelta;
			if (this.m_componentPlayer.ComponentBody.ImmersionFactor > 0.2f && this.m_componentPlayer.ComponentBody.ImmersionFluidBlock is WaterBlock)
			{
				float num = 2f * this.m_componentPlayer.ComponentBody.ImmersionFactor;
				this.Wetness += MathUtils.Saturate(3f * gameTimeDelta) * (num - this.Wetness);
			}
			int x = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.X);
			int num2 = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.Y + 0.1f);
			int z = Terrain.ToCell(this.m_componentPlayer.ComponentBody.Position.Z);
			PrecipitationShaftInfo precipitationShaftInfo = this.m_subsystemWeather.GetPrecipitationShaftInfo(x, z);
			if (num2 >= precipitationShaftInfo.YLimit && precipitationShaftInfo.Type == PrecipitationType.Rain)
			{
				this.Wetness += 0.05f * precipitationShaftInfo.Intensity * gameTimeDelta;
			}
			float num3 = 180f;
			if (this.m_environmentTemperature > 8f)
			{
				num3 = 120f;
			}
			if (this.m_environmentTemperature > 16f)
			{
				num3 = 60f;
			}
			if (this.m_environmentTemperature > 24f)
			{
				num3 = 30f;
			}
			this.Wetness -= gameTimeDelta / num3;
			if (this.Wetness > 0.8f && this.m_lastWetness <= 0.8f)
			{
				Time.QueueTimeDelayedExecution(Time.FrameStartTime + 2.0, delegate
				{
					if (this.Wetness > 0.8f)
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 38), Color.White, true, true);
					}
				});
			}
			else if (this.Wetness > 0.2f && this.m_lastWetness <= 0.2f)
			{
				Time.QueueTimeDelayedExecution(Time.FrameStartTime + 2.0, delegate
				{
					if (this.Wetness > 0.2f && this.Wetness <= 0.8f && this.Wetness > this.m_lastWetness)
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 39), Color.White, true, true);
					}
				});
			}
			else if (this.Wetness <= 0f && this.m_lastWetness > 0f)
			{
				Time.QueueTimeDelayedExecution(Time.FrameStartTime + 2.0, delegate
				{
					if (this.Wetness <= 0f)
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentVitalStats.fName, 40), Color.White, true, true);
					}
				});
			}
			this.m_lastWetness = this.Wetness;
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000D1C00 File Offset: 0x000CFE00
		public void ApplyDensityModifier(float modifier)
		{
			float num = modifier - this.m_densityModifierApplied;
			if (num != 0f)
			{
				this.m_densityModifierApplied = modifier;
				this.m_componentPlayer.ComponentBody.Density += num;
			}
		}

		// Token: 0x04000E76 RID: 3702
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000E77 RID: 3703
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000E78 RID: 3704
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000E79 RID: 3705
		public SubsystemMetersBlockBehavior m_subsystemMetersBlockBehavior;

		// Token: 0x04000E7A RID: 3706
		public SubsystemWeather m_subsystemWeather;

		// Token: 0x04000E7B RID: 3707
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000E7C RID: 3708
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000E7D RID: 3709
		public Sound m_pantingSound;

		// Token: 0x04000E7E RID: 3710
		private SafeFloat m_food = new SafeFloat();

		// Token: 0x04000E7F RID: 3711
		private SafeFloat m_stamina = new SafeFloat();

		// Token: 0x04000E80 RID: 3712
		private SafeFloat m_sleep = new SafeFloat();

		// Token: 0x04000E81 RID: 3713
		private SafeFloat m_temperature = new SafeFloat();

		// Token: 0x04000E82 RID: 3714
		private SafeFloat m_wetness = new SafeFloat();

		// Token: 0x04000E83 RID: 3715
		public float m_lastFood;

		// Token: 0x04000E84 RID: 3716
		public float m_lastStamina;

		// Token: 0x04000E85 RID: 3717
		public float m_lastSleep;

		// Token: 0x04000E86 RID: 3718
		public float m_lastTemperature;

		// Token: 0x04000E87 RID: 3719
		public float m_lastWetness;

		// Token: 0x04000E88 RID: 3720
		public Dictionary<int, float> m_satiation = new Dictionary<int, float>();

		// Token: 0x04000E89 RID: 3721
		public List<KeyValuePair<int, float>> m_satiationList = new List<KeyValuePair<int, float>>();

		// Token: 0x04000E8A RID: 3722
		public float m_densityModifierApplied;

		// Token: 0x04000E8B RID: 3723
		public double? m_lastAttackedTime;

		// Token: 0x04000E8C RID: 3724
		public float m_sleepBlackoutFactor;

		// Token: 0x04000E8D RID: 3725
		public float m_sleepBlackoutDuration;

		// Token: 0x04000E8E RID: 3726
		public float m_environmentTemperature;

		// Token: 0x04000E8F RID: 3727
		public float m_environmentTemperatureFlux;

		// Token: 0x04000E90 RID: 3728
		public float m_temperatureBlackoutFactor;

		// Token: 0x04000E91 RID: 3729
		public float m_temperatureBlackoutDuration;

		// Token: 0x04000E92 RID: 3730
		public static string fName = "ComponentVitalStats";
	}
}
