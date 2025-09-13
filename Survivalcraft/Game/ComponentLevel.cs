using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000243 RID: 579
	public class ComponentLevel : Component, IUpdateable
	{
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060013C8 RID: 5064 RVA: 0x000C0403 File Offset: 0x000BE603
		// (set) Token: 0x060013C9 RID: 5065 RVA: 0x000C0410 File Offset: 0x000BE610
		public float StrengthFactor
		{
			get
			{
				return this.sx.Get();
			}
			set
			{
				this.sx.Set(value);
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060013CA RID: 5066 RVA: 0x000C041E File Offset: 0x000BE61E
		// (set) Token: 0x060013CB RID: 5067 RVA: 0x000C042B File Offset: 0x000BE62B
		public float ResilienceFactor
		{
			get
			{
				return this.sy.Get();
			}
			set
			{
				this.sy.Set(value);
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x000C0439 File Offset: 0x000BE639
		// (set) Token: 0x060013CD RID: 5069 RVA: 0x000C0446 File Offset: 0x000BE646
		public float SpeedFactor
		{
			get
			{
				return this.sz.Get();
			}
			set
			{
				this.sz.Set(value);
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x000C0454 File Offset: 0x000BE654
		// (set) Token: 0x060013CF RID: 5071 RVA: 0x000C0461 File Offset: 0x000BE661
		public float HungerFactor
		{
			get
			{
				return this.sw.Get();
			}
			set
			{
				this.sw.Set(value);
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x000C046F File Offset: 0x000BE66F
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x000C0472 File Offset: 0x000BE672
		public void AddExperience(int count, bool playSound)
		{
			if (CommonLib.WorkType != WorkType.Client)
			{
				this.NetAddExperience(count, playSound);
				CommonLib.Net.QueuePackage(new ComponentPlayerPackage(this.m_componentPlayer.PlayerData, count, playSound, this.m_componentPlayer.PlayerData.Level));
			}
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x000C04B0 File Offset: 0x000BE6B0
		public void NetAddExperience(int count, bool playSound)
		{
			if (playSound)
			{
				this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 0.2f, this.m_random.Float(-0.1f, 0.4f), this.m_componentPlayer.ComponentBody.Position, 2f, false);
			}
			for (int i = 0; i < count; i++)
			{
				float num = 0.012f / MathUtils.Pow(1.08f, MathUtils.Floor(this.m_componentPlayer.PlayerData.Level - 1f));
				if (MathUtils.Floor(this.m_componentPlayer.PlayerData.Level + num) > MathUtils.Floor(this.m_componentPlayer.PlayerData.Level))
				{
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.0, delegate
					{
						this.m_componentPlayer.ComponentGui.DisplaySmallMessage(LanguageControl.Get(ComponentLevel.fName, 1), Color.White, true, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.0, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, -0.2f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.15000000596046448, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, -0.03333333f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.30000001192092896, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, 0.13333334f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.45000001788139343, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, 0.38333333f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.75, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, -0.03333333f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + 0.5 + 0.9000000357627869, delegate
					{
						this.m_subsystemAudio.PlaySound("Audio/ExperienceCollected", 1f, 0.38333333f, this.m_componentPlayer.ComponentBody.Position, 2f, false);
					});
				}
				this.m_componentPlayer.PlayerData.Level += num;
			}
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x000C06B0 File Offset: 0x000BE8B0
		public float CalculateStrengthFactor(ICollection<ComponentLevel.Factor> factors)
		{
			float num = (this.m_componentPlayer.PlayerData.PlayerClass == PlayerClass.Female) ? 0.8f : 1f;
			float num2 = 1f * num;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num,
					Description = this.m_componentPlayer.PlayerData.PlayerClass.ToString()
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float level = this.m_componentPlayer.PlayerData.Level;
			float num3 = 1f + 0.05f * MathUtils.Floor(MathUtils.Clamp(level, 1f, 21f) - 1f);
			float num4 = num2 * num3;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num3,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 2), MathUtils.Floor(level).ToString())
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float stamina = this.m_componentPlayer.ComponentVitalStats.Stamina;
			float num5 = MathUtils.Lerp(0.5f, 1f, MathUtils.Saturate(4f * stamina)) * MathUtils.Lerp(0.9f, 1f, MathUtils.Saturate(stamina));
			float num6 = num4 * num5;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num5,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 3), string.Format("{0:0}", stamina * 100f))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num7 = this.m_componentPlayer.ComponentSickness.IsSick ? 0.75f : 1f;
			float num8 = num6 * num7;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num7,
					Description = (this.m_componentPlayer.ComponentSickness.IsSick ? LanguageControl.Get(ComponentLevel.fName, 4) : LanguageControl.Get(ComponentLevel.fName, 5))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num9 = !this.m_componentPlayer.ComponentSickness.IsPuking;
			float num10 = num8 * num9;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num9,
					Description = (this.m_componentPlayer.ComponentSickness.IsPuking ? LanguageControl.Get(ComponentLevel.fName, 6) : LanguageControl.Get(ComponentLevel.fName, 7))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num11 = this.m_componentPlayer.ComponentFlu.HasFlu ? 0.75f : 1f;
			float num12 = num10 * num11;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num11,
					Description = (this.m_componentPlayer.ComponentFlu.HasFlu ? LanguageControl.Get(ComponentLevel.fName, 8) : LanguageControl.Get(ComponentLevel.fName, 9))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num13 = !this.m_componentPlayer.ComponentFlu.IsCoughing;
			float num14 = num12 * num13;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num13,
					Description = (this.m_componentPlayer.ComponentFlu.IsCoughing ? LanguageControl.Get(ComponentLevel.fName, 10) : LanguageControl.Get(ComponentLevel.fName, 11))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num15 = (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless) ? 1.25f : 1f;
			float result = num14 * num15;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num15,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 12), this.m_subsystemGameInfo.WorldSettings.GameMode.ToString())
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			return result;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x000C0A88 File Offset: 0x000BEC88
		public float CalculateResilienceFactor(ICollection<ComponentLevel.Factor> factors)
		{
			float num = (this.m_componentPlayer.PlayerData.PlayerClass == PlayerClass.Female) ? 0.8f : 1f;
			float num2 = 1f * num;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num,
					Description = this.m_componentPlayer.PlayerData.PlayerClass.ToString()
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float level = this.m_componentPlayer.PlayerData.Level;
			float num3 = 1f + 0.05f * MathUtils.Floor(MathUtils.Clamp(level, 1f, 21f) - 1f);
			float num4 = num2 * num3;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num3,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 2), MathUtils.Floor(level).ToString())
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num5 = this.m_componentPlayer.ComponentSickness.IsSick ? 0.75f : 1f;
			float num6 = num4 * num5;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num5,
					Description = (this.m_componentPlayer.ComponentSickness.IsSick ? LanguageControl.Get(ComponentLevel.fName, 4) : LanguageControl.Get(ComponentLevel.fName, 5))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num7 = this.m_componentPlayer.ComponentFlu.HasFlu ? 0.75f : 1f;
			float num8 = num6 * num7;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num7,
					Description = (this.m_componentPlayer.ComponentFlu.HasFlu ? LanguageControl.Get(ComponentLevel.fName, 8) : LanguageControl.Get(ComponentLevel.fName, 9))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num9 = 1f;
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless)
			{
				num9 = 1.5f;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Survival)
			{
				num9 = 1.25f;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative)
			{
				num9 = float.PositiveInfinity;
			}
			float result = num8 * num9;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num9,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 12), this.m_subsystemGameInfo.WorldSettings.GameMode.ToString())
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			return result;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000C0D20 File Offset: 0x000BEF20
		public float CalculateSpeedFactor(ICollection<ComponentLevel.Factor> factors)
		{
			float num = 1f;
			float num2 = (this.m_componentPlayer.PlayerData.PlayerClass == PlayerClass.Female) ? 1.03f : 1f;
			num *= num2;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num2,
					Description = this.m_componentPlayer.PlayerData.PlayerClass.ToString()
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float level = this.m_componentPlayer.PlayerData.Level;
			float num3 = 1f + 0.02f * MathUtils.Floor(MathUtils.Clamp(level, 1f, 21f) - 1f);
			num *= num3;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num3,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 2), MathUtils.Floor(level).ToString())
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float clothingFactor = 1f;
			foreach (int clothe in this.m_componentPlayer.ComponentClothing.GetClothes(ClothingSlot.Head))
			{
				ComponentLevel.AddClothingFactor(clothe, ref clothingFactor, factors);
			}
			foreach (int clothe2 in this.m_componentPlayer.ComponentClothing.GetClothes(ClothingSlot.Torso))
			{
				ComponentLevel.AddClothingFactor(clothe2, ref clothingFactor, factors);
			}
			foreach (int clothe3 in this.m_componentPlayer.ComponentClothing.GetClothes(ClothingSlot.Legs))
			{
				ComponentLevel.AddClothingFactor(clothe3, ref clothingFactor, factors);
			}
			foreach (int clothe4 in this.m_componentPlayer.ComponentClothing.GetClothes(ClothingSlot.Feet))
			{
				ComponentLevel.AddClothingFactor(clothe4, ref clothingFactor, factors);
			}
			num *= clothingFactor;
			float stamina = this.m_componentPlayer.ComponentVitalStats.Stamina;
			float num4 = MathUtils.Lerp(0.5f, 1f, MathUtils.Saturate(4f * stamina)) * MathUtils.Lerp(0.9f, 1f, MathUtils.Saturate(stamina));
			num *= num4;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num4,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 3), string.Format("{0:0}", stamina * 100f))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num5 = this.m_componentPlayer.ComponentSickness.IsSick ? 0.75f : 1f;
			num *= num5;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num5,
					Description = (this.m_componentPlayer.ComponentSickness.IsSick ? LanguageControl.Get(ComponentLevel.fName, 4) : LanguageControl.Get(ComponentLevel.fName, 5))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num6 = !this.m_componentPlayer.ComponentSickness.IsPuking;
			num *= num6;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num6,
					Description = (this.m_componentPlayer.ComponentSickness.IsPuking ? LanguageControl.Get(ComponentLevel.fName, 6) : LanguageControl.Get(ComponentLevel.fName, 7))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num7 = this.m_componentPlayer.ComponentFlu.HasFlu ? 0.75f : 1f;
			num *= num7;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num7,
					Description = (this.m_componentPlayer.ComponentFlu.HasFlu ? LanguageControl.Get(ComponentLevel.fName, 8) : LanguageControl.Get(ComponentLevel.fName, 9))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			float num8 = !this.m_componentPlayer.ComponentFlu.IsCoughing;
			num *= num8;
			if (factors != null)
			{
				ComponentLevel.Factor factor = new ComponentLevel.Factor
				{
					Value = num8,
					Description = (this.m_componentPlayer.ComponentFlu.IsCoughing ? LanguageControl.Get(ComponentLevel.fName, 10) : LanguageControl.Get(ComponentLevel.fName, 11))
				};
				ComponentLevel.Factor item = factor;
				factors.Add(item);
			}
			return num;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000C11E0 File Offset: 0x000BF3E0
		public float CalculateHungerFactor(ICollection<ComponentLevel.Factor> factors)
		{
			float num = (this.m_componentPlayer.PlayerData.PlayerClass == PlayerClass.Female) ? 0.7f : 1f;
			float num2 = 1f * num;
			if (factors != null)
			{
				ComponentLevel.Factor item = new ComponentLevel.Factor
				{
					Value = num,
					Description = this.m_componentPlayer.PlayerData.PlayerClass.ToString()
				};
				factors.Add(item);
			}
			float level = this.m_componentPlayer.PlayerData.Level;
			float num3 = 1f - 0.01f * MathUtils.Floor(MathUtils.Clamp(level, 1f, 21f) - 1f);
			float num4 = num2 * num3;
			if (factors != null)
			{
				ComponentLevel.Factor item = new ComponentLevel.Factor
				{
					Value = num3,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 2), MathUtils.Floor(level).ToString())
				};
				factors.Add(item);
			}
			float num5 = 1f;
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Harmless)
			{
				num5 = 0.66f;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Survival)
			{
				num5 = 0.75f;
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode == GameMode.Creative)
			{
				num5 = 0f;
			}
			float result = num4 * num5;
			if (factors != null)
			{
				ComponentLevel.Factor item = new ComponentLevel.Factor
				{
					Value = num5,
					Description = string.Format(LanguageControl.Get(ComponentLevel.fName, 12), this.m_subsystemGameInfo.WorldSettings.GameMode.ToString())
				};
				factors.Add(item);
			}
			return result;
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000C138C File Offset: 0x000BF58C
		public void Update(float dt)
		{
			if (this.m_subsystemTime.PeriodicGameTimeEvent(180.0, 179.0))
			{
				this.AddExperience(1, false);
			}
			this.StrengthFactor = this.CalculateStrengthFactor(null);
			this.SpeedFactor = this.CalculateSpeedFactor(null);
			this.HungerFactor = this.CalculateHungerFactor(null);
			this.ResilienceFactor = this.CalculateResilienceFactor(null);
			if (this.m_lastLevelTextValue == null || this.m_lastLevelTextValue.Value != MathUtils.Floor(this.m_componentPlayer.PlayerData.Level))
			{
				this.m_componentPlayer.ComponentGui.LevelLabelWidget.Text = "等级 " + MathUtils.Floor(this.m_componentPlayer.PlayerData.Level).ToString();
				this.m_lastLevelTextValue = new float?(MathUtils.Floor(this.m_componentPlayer.PlayerData.Level));
			}
			this.m_componentPlayer.PlayerStats.HighestLevel = MathUtils.Max(this.m_componentPlayer.PlayerStats.HighestLevel, this.m_componentPlayer.PlayerData.Level);
			ModsManager.HookAction("OnLevelUpdate", delegate(ModLoader modLoader)
			{
				modLoader.OnLevelUpdate(this);
				return false;
			});
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x000C14CC File Offset: 0x000BF6CC
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.StrengthFactor = 1f;
			this.SpeedFactor = 1f;
			this.HungerFactor = 1f;
			this.ResilienceFactor = 1f;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x000C1550 File Offset: 0x000BF750
		public static void AddClothingFactor(int clothingValue, ref float clothingFactor, ICollection<ComponentLevel.Factor> factors)
		{
			ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(clothingValue)].GetClothingData(Terrain.ExtractData(clothingValue));
			if (clothingData.MovementSpeedFactor != 1f)
			{
				clothingFactor *= clothingData.MovementSpeedFactor;
				if (factors != null)
				{
					factors.Add(new ComponentLevel.Factor
					{
						Value = clothingData.MovementSpeedFactor,
						Description = clothingData.DisplayName
					});
				}
			}
		}

		// Token: 0x04000CC7 RID: 3271
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000CC8 RID: 3272
		public static string fName = "ComponentLevel";

		// Token: 0x04000CC9 RID: 3273
		public List<ComponentLevel.Factor> m_factors = new List<ComponentLevel.Factor>();

		// Token: 0x04000CCA RID: 3274
		public float? m_lastLevelTextValue;

		// Token: 0x04000CCB RID: 3275
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000CCC RID: 3276
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000CCD RID: 3277
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000CCE RID: 3278
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000CCF RID: 3279
		public const float FemaleStrengthFactor = 0.8f;

		// Token: 0x04000CD0 RID: 3280
		public const float FemaleResilienceFactor = 0.8f;

		// Token: 0x04000CD1 RID: 3281
		public const float FemaleSpeedFactor = 1.03f;

		// Token: 0x04000CD2 RID: 3282
		public const float FemaleHungerFactor = 0.7f;

		// Token: 0x04000CD3 RID: 3283
		private SafeFloat sx = new SafeFloat();

		// Token: 0x04000CD4 RID: 3284
		private SafeFloat sy = new SafeFloat();

		// Token: 0x04000CD5 RID: 3285
		private SafeFloat sz = new SafeFloat();

		// Token: 0x04000CD6 RID: 3286
		private SafeFloat sw = new SafeFloat();

		// Token: 0x02000624 RID: 1572
		public struct Factor
		{
			// Token: 0x040020AF RID: 8367
			public string Description;

			// Token: 0x040020B0 RID: 8368
			public float Value;
		}
	}
}
