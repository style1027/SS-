using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Engine.Serialization;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200021F RID: 543
	public class ComponentClothing : Component, IUpdateable, IInventory
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x000ACD68 File Offset: 0x000AAF68
		// (set) Token: 0x06001173 RID: 4467 RVA: 0x000ACD70 File Offset: 0x000AAF70
		public int Id { get; private set; }

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06001174 RID: 4468 RVA: 0x000ACD79 File Offset: 0x000AAF79
		public Texture2D InnerClothedTexture
		{
			get
			{
				return this.m_innerClothedTexture;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x000ACD81 File Offset: 0x000AAF81
		public Texture2D OuterClothedTexture
		{
			get
			{
				return this.m_outerClothedTexture;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06001176 RID: 4470 RVA: 0x000ACD89 File Offset: 0x000AAF89
		// (set) Token: 0x06001177 RID: 4471 RVA: 0x000ACD91 File Offset: 0x000AAF91
		public float Insulation { get; set; }

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x000ACD9A File Offset: 0x000AAF9A
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x000ACDA2 File Offset: 0x000AAFA2
		public ClothingSlot LeastInsulatedSlot { get; set; }

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x000ACDAB File Offset: 0x000AAFAB
		// (set) Token: 0x0600117B RID: 4475 RVA: 0x000ACDB3 File Offset: 0x000AAFB3
		public float SteedMovementSpeedFactor { get; set; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x000ACDBC File Offset: 0x000AAFBC
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000ACDBF File Offset: 0x000AAFBF
		Project IInventory.Project
		{
			get
			{
				return base.Project;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x000ACDC7 File Offset: 0x000AAFC7
		public int SlotsCount
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x000ACDCA File Offset: 0x000AAFCA
		// (set) Token: 0x06001180 RID: 4480 RVA: 0x000ACDD2 File Offset: 0x000AAFD2
		public int VisibleSlotsCount
		{
			get
			{
				return this.SlotsCount;
			}
			set
			{
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x000ACDD4 File Offset: 0x000AAFD4
		// (set) Token: 0x06001182 RID: 4482 RVA: 0x000ACDD7 File Offset: 0x000AAFD7
		public int ActiveSlotIndex
		{
			get
			{
				return -1;
			}
			set
			{
			}
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x000ACDD9 File Offset: 0x000AAFD9
		public ReadOnlyList<int> GetClothes(ClothingSlot slot)
		{
			return new ReadOnlyList<int>(this.m_clothes[slot]);
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x000ACDEC File Offset: 0x000AAFEC
		public virtual void SetClothes(ClothingSlot slot, IEnumerable<int> clothes)
		{
			if (!this.m_clothes[slot].SequenceEqual(clothes))
			{
				this.m_clothes[slot].Clear();
				this.m_clothes[slot].AddRange(clothes);
				this.m_clothedTexturesValid = false;
				float num = 0f;
				foreach (KeyValuePair<ClothingSlot, List<int>> clothe in this.m_clothes)
				{
					foreach (int item in clothe.Value)
					{
						ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(item)].GetClothingData(Terrain.ExtractData(item));
						num += clothingData.DensityModifier;
					}
				}
				float num2 = num - this.m_densityModifierApplied;
				this.m_densityModifierApplied += num2;
				this.m_componentBody.Density += num2;
				this.SteedMovementSpeedFactor = 1f;
				float num3 = 2f;
				float num4 = 0.2f;
				float num5 = 0.4f;
				float num6 = 2f;
				foreach (int clothe2 in this.GetClothes(ClothingSlot.Head))
				{
					ClothingData clothingData2 = BlocksManager.Blocks[Terrain.ExtractContents(clothe2)].GetClothingData(Terrain.ExtractData(clothe2));
					num3 += clothingData2.Insulation;
					this.SteedMovementSpeedFactor *= clothingData2.SteedMovementSpeedFactor;
				}
				foreach (int clothe3 in this.GetClothes(ClothingSlot.Torso))
				{
					ClothingData clothingData3 = BlocksManager.Blocks[Terrain.ExtractContents(clothe3)].GetClothingData(Terrain.ExtractData(clothe3));
					num4 += clothingData3.Insulation;
					this.SteedMovementSpeedFactor *= clothingData3.SteedMovementSpeedFactor;
				}
				foreach (int clothe4 in this.GetClothes(ClothingSlot.Legs))
				{
					ClothingData clothingData4 = BlocksManager.Blocks[Terrain.ExtractContents(clothe4)].GetClothingData(Terrain.ExtractData(clothe4));
					num5 += clothingData4.Insulation;
					this.SteedMovementSpeedFactor *= clothingData4.SteedMovementSpeedFactor;
				}
				foreach (int clothe5 in this.GetClothes(ClothingSlot.Feet))
				{
					ClothingData clothingData5 = BlocksManager.Blocks[Terrain.ExtractContents(clothe5)].GetClothingData(Terrain.ExtractData(clothe5));
					num6 += clothingData5.Insulation;
					this.SteedMovementSpeedFactor *= clothingData5.SteedMovementSpeedFactor;
				}
				this.Insulation = 1f / (1f / num3 + 1f / num4 + 1f / num5 + 1f / num6);
				float num7 = MathUtils.Min(num3, num4, num5, num6);
				if (num3 == num7)
				{
					this.LeastInsulatedSlot = ClothingSlot.Head;
					return;
				}
				if (num4 == num7)
				{
					this.LeastInsulatedSlot = ClothingSlot.Torso;
					return;
				}
				if (num5 == num7)
				{
					this.LeastInsulatedSlot = ClothingSlot.Legs;
					return;
				}
				if (num6 == num7)
				{
					this.LeastInsulatedSlot = ClothingSlot.Feet;
				}
			}
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x000AD194 File Offset: 0x000AB394
		public virtual float ApplyArmorProtection(float attackPower)
		{
			bool Applied = false;
			ModsManager.HookAction("ApplyArmorProtection", delegate(ModLoader modLoader)
			{
				bool flag2;
				attackPower = modLoader.ApplyArmorProtection(this, attackPower, out flag2);
				Applied = (Applied || flag2);
				return false;
			});
			if (!Applied)
			{
				float num = this.m_random.Float(0f, 1f);
				ClothingSlot slot = (num < 0.1f) ? ClothingSlot.Feet : ((num < 0.3f) ? ClothingSlot.Legs : ((num < 0.9f) ? ClothingSlot.Torso : ClothingSlot.Head));
				float num2 = (float)(((ClothingBlock)BlocksManager.Blocks[203]).Durability + 1);
				List<int> list = new List<int>(this.GetClothes(slot));
				for (int i = 0; i < list.Count; i++)
				{
					int value = list[i];
					ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(value)].GetClothingData(Terrain.ExtractData(value));
					float x = (num2 - (float)BlocksManager.Blocks[203].GetDamage(value)) / num2 * clothingData.Sturdiness;
					float num3 = MathUtils.Min(attackPower * MathUtils.Saturate(clothingData.ArmorProtection), x);
					if (num3 > 0f)
					{
						attackPower -= num3;
						if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative)
						{
							float x2 = num3 / clothingData.Sturdiness * num2 + 0.001f;
							int damageCount = (int)(MathUtils.Floor(x2) + (this.m_random.Bool(MathUtils.Remainder(x2, 1f)) > false));
							list[i] = BlocksManager.DamageItem(value, damageCount);
						}
						if (!string.IsNullOrEmpty(clothingData.ImpactSoundsFolder))
						{
							this.m_subsystemAudio.PlayRandomSound(clothingData.ImpactSoundsFolder, 1f, this.m_random.Float(-0.3f, 0.3f), this.m_componentBody.Position, 4f, 0.15f);
						}
					}
				}
				int num4 = 0;
				while (num4 < list.Count)
				{
					if (Terrain.ExtractContents(list[num4]) != 203)
					{
						list.RemoveAt(num4);
						this.m_subsystemParticles.AddParticleSystem(new BlockDebrisParticleSystem(this.m_subsystemTerrain, this.m_componentBody.Position + this.m_componentBody.StanceBoxSize / 2f, 1f, 1f, Color.White, 0));
					}
					else
					{
						num4++;
					}
				}
				this.SetClothes(slot, list);
				this.OnSlotChange((int)slot);
			}
			return MathUtils.Max(attackPower, 0f);
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x000AD42C File Offset: 0x000AB62C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemGameInfo = base.Project.FindSubsystem<SubsystemGameInfo>(true);
			this.m_subsystemParticles = base.Project.FindSubsystem<SubsystemParticles>(true);
			this.m_subsystemAudio = base.Project.FindSubsystem<SubsystemAudio>(true);
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			this.m_componentGui = base.Entity.FindComponent<ComponentGui>(true);
			this.m_componentHumanModel = base.Entity.FindComponent<ComponentHumanModel>(true);
			this.m_componentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.m_componentOuterClothingModel = base.Entity.FindComponent<ComponentOuterClothingModel>(true);
			this.m_componentVitalStats = base.Entity.FindComponent<ComponentVitalStats>(true);
			this.m_componentLocomotion = base.Entity.FindComponent<ComponentLocomotion>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
			this.SteedMovementSpeedFactor = 1f;
			this.Insulation = 0f;
			this.LeastInsulatedSlot = ClothingSlot.Feet;
			this.m_clothes[ClothingSlot.Head] = new List<int>();
			this.m_clothes[ClothingSlot.Torso] = new List<int>();
			this.m_clothes[ClothingSlot.Legs] = new List<int>();
			this.m_clothes[ClothingSlot.Feet] = new List<int>();
			ValuesDictionary value = valuesDictionary.GetValue<ValuesDictionary>("Clothes");
			this.SetClothes(ClothingSlot.Head, HumanReadableConverter.ValuesListFromString<int>(';', value.GetValue<string>("Head")));
			this.SetClothes(ClothingSlot.Torso, HumanReadableConverter.ValuesListFromString<int>(';', value.GetValue<string>("Torso")));
			this.SetClothes(ClothingSlot.Legs, HumanReadableConverter.ValuesListFromString<int>(';', value.GetValue<string>("Legs")));
			this.SetClothes(ClothingSlot.Feet, HumanReadableConverter.ValuesListFromString<int>(';', value.GetValue<string>("Feet")));
			this.Id = valuesDictionary.GetValue<int>("Id", -1);
			SubsystemInventories subInventory = base.Project.FindSubsystem<SubsystemInventories>();
			if (this.Id == -1)
			{
				this.Id = subInventory.ProduceInventoryId(this);
			}
			else
			{
				this.Id = subInventory.RegisterInventory(this);
			}
			Display.DeviceReset += this.Display_DeviceReset;
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x000AD64C File Offset: 0x000AB84C
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Clothes", valuesDictionary2);
			valuesDictionary2.SetValue<string>("Head", HumanReadableConverter.ValuesListToString<int>(';', this.m_clothes[ClothingSlot.Head].ToArray()));
			valuesDictionary2.SetValue<string>("Torso", HumanReadableConverter.ValuesListToString<int>(';', this.m_clothes[ClothingSlot.Torso].ToArray()));
			valuesDictionary2.SetValue<string>("Legs", HumanReadableConverter.ValuesListToString<int>(';', this.m_clothes[ClothingSlot.Legs].ToArray()));
			valuesDictionary2.SetValue<string>("Feet", HumanReadableConverter.ValuesListToString<int>(';', this.m_clothes[ClothingSlot.Feet].ToArray()));
			valuesDictionary.SetValue<int>("Id", this.Id);
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x000AD708 File Offset: 0x000AB908
		public override void Dispose()
		{
			base.Dispose();
			if (this.m_skinTexture != null && !ContentManager.IsContent(this.m_skinTexture))
			{
				this.m_skinTexture.Dispose();
				this.m_skinTexture = null;
			}
			if (this.m_innerClothedTexture != null)
			{
				this.m_innerClothedTexture.Dispose();
				this.m_innerClothedTexture = null;
			}
			if (this.m_outerClothedTexture != null)
			{
				this.m_outerClothedTexture.Dispose();
				this.m_outerClothedTexture = null;
			}
			Display.DeviceReset -= this.Display_DeviceReset;
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x000AD788 File Offset: 0x000AB988
		public virtual void OnSlotChange(int slotIndex)
		{
			SubsystemInventories.pushSyncItem(this, slotIndex);
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x000AD794 File Offset: 0x000AB994
		public virtual void Update(float dt)
		{
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled && this.m_subsystemTime.PeriodicGameTimeEvent(0.5, 0.0))
			{
				foreach (int enumValue in EnumUtils.GetEnumValues(typeof(ClothingSlot)))
				{
					bool flag = false;
					this.m_clothesList.Clear();
					this.m_clothesList.AddRange(this.GetClothes((ClothingSlot)enumValue));
					int num = 0;
					while (num < this.m_clothesList.Count)
					{
						int value = this.m_clothesList[num];
						ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(value)].GetClothingData(Terrain.ExtractData(value));
						if ((float)clothingData.PlayerLevelRequired > this.m_componentPlayer.PlayerData.Level)
						{
							this.m_componentGui.DisplaySmallMessage(string.Format(LanguageControl.Get(ComponentClothing.fName, 1), clothingData.PlayerLevelRequired, clothingData.DisplayName), Color.White, true, true);
							this.m_subsystemPickables.AddPickable(value, 1, this.m_componentBody.Position, null, null);
							this.m_clothesList.RemoveAt(num);
							flag = true;
						}
						else
						{
							num++;
						}
					}
					if (flag && CommonLib.WorkType != WorkType.Client)
					{
						ClothingSlot slot = (ClothingSlot)enumValue;
						this.SetClothes(slot, this.m_clothesList);
						this.OnSlotChange((int)slot);
					}
				}
			}
			if (this.m_subsystemGameInfo.WorldSettings.GameMode != GameMode.Creative && this.m_subsystemGameInfo.WorldSettings.AreAdventureSurvivalMechanicsEnabled && this.m_subsystemTime.PeriodicGameTimeEvent(2.0, 0.0) && ((this.m_componentLocomotion.LastWalkOrder != null && this.m_componentLocomotion.LastWalkOrder.Value != Vector2.Zero) || (this.m_componentLocomotion.LastSwimOrder != null && this.m_componentLocomotion.LastSwimOrder.Value != Vector3.Zero) || this.m_componentLocomotion.LastJumpOrder != 0f))
			{
				if (this.m_lastTotalElapsedGameTime != null)
				{
					foreach (int enumValue2 in EnumUtils.GetEnumValues(typeof(ClothingSlot)))
					{
						bool flag2 = false;
						this.m_clothesList.Clear();
						this.m_clothesList.AddRange(this.GetClothes((ClothingSlot)enumValue2));
						for (int i = 0; i < this.m_clothesList.Count; i++)
						{
							int value2 = this.m_clothesList[i];
							ClothingData clothingData2 = BlocksManager.Blocks[Terrain.ExtractContents(value2)].GetClothingData(Terrain.ExtractData(value2));
							float num2 = (this.m_componentVitalStats.Wetness > 0f) ? (10f * clothingData2.Sturdiness) : (20f * clothingData2.Sturdiness);
							double num3 = MathUtils.Floor(this.m_lastTotalElapsedGameTime.Value / (double)num2);
							if (MathUtils.Floor(this.m_subsystemGameInfo.TotalElapsedGameTime / (double)num2) > num3 && this.m_random.Float(0f, 1f) < 0.75f)
							{
								this.m_clothesList[i] = BlocksManager.DamageItem(value2, 1);
								flag2 = true;
							}
						}
						int num4 = 0;
						while (num4 < this.m_clothesList.Count)
						{
							if (Terrain.ExtractContents(this.m_clothesList[num4]) != 203)
							{
								this.m_clothesList.RemoveAt(num4);
								this.m_subsystemParticles.AddParticleSystem(new BlockDebrisParticleSystem(this.m_subsystemTerrain, this.m_componentBody.Position + this.m_componentBody.StanceBoxSize / 2f, 1f, 1f, Color.White, 0));
								this.m_componentGui.DisplaySmallMessage(LanguageControl.Get(ComponentClothing.fName, 2), Color.White, true, true);
							}
							else
							{
								num4++;
							}
						}
						if (flag2 && CommonLib.WorkType != WorkType.Client)
						{
							ClothingSlot slot2 = (ClothingSlot)enumValue2;
							this.SetClothes(slot2, this.m_clothesList);
							this.OnSlotChange(enumValue2);
						}
					}
				}
				this.m_lastTotalElapsedGameTime = new double?(this.m_subsystemGameInfo.TotalElapsedGameTime);
			}
			this.UpdateRenderTargets();
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x000ADC84 File Offset: 0x000ABE84
		public virtual int GetSlotValue(int slotIndex)
		{
			return this.GetClothes((ClothingSlot)slotIndex).LastOrDefault<int>();
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x000ADC98 File Offset: 0x000ABE98
		public virtual int GetSlotCount(int slotIndex)
		{
			if (this.GetClothes((ClothingSlot)slotIndex).Count <= 0)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x000ADCBA File Offset: 0x000ABEBA
		public virtual int GetSlotCapacity(int slotIndex, int value)
		{
			return 0;
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x000ADCC0 File Offset: 0x000ABEC0
		public virtual int GetSlotProcessCapacity(int slotIndex, int value)
		{
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
			if (block.GetNutritionalValue(value) > 0f)
			{
				return 1;
			}
			if (block is ClothingBlock && this.CanWearClothing(value))
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x000ADCFE File Offset: 0x000ABEFE
		public virtual void AddSlotItems(int slotIndex, int value, int count)
		{
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x000ADD00 File Offset: 0x000ABF00
		public virtual void ProcessSlotItems(IInventory sourceInventory, int sourceSlotIndex, int slotIndex, int value, int count, int processCount, out int processedValue, out int processedCount)
		{
			processedCount = 0;
			processedValue = 0;
			if (processCount != 1)
			{
				return;
			}
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
			ModsManager.HookAction("ClothingProcessSlotItems", (ModLoader modLoader) => modLoader.ClothingProcessSlotItems(this.m_componentPlayer, block, slotIndex, value, count));
			if (block.GetNutritionalValue(value) > 0f)
			{
				if (block is BucketBlock)
				{
					processedValue = Terrain.MakeBlockValue(90, 0, Terrain.ExtractData(value));
					processedCount = 1;
				}
				if (count > 1 && processedCount > 0 && processedValue != value)
				{
					processedValue = value;
					processedCount = processCount;
				}
				else if (!this.m_componentVitalStats.Eat(sourceInventory, sourceSlotIndex, value))
				{
					processedValue = value;
					processedCount = processCount;
				}
			}
			if (block is ClothingBlock)
			{
				ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(value)].GetClothingData(Terrain.ExtractData(value));
				List<int> list = new List<int>(this.GetClothes(clothingData.Slot))
				{
					value
				};
				this.SetClothes(clothingData.Slot, list);
				this.OnSlotChange((int)clothingData.Slot);
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x000ADE64 File Offset: 0x000AC064
		public virtual void DropAllItems(Vector3 position)
		{
			Game.Random random = new Game.Random();
			SubsystemPickables subsystemPickables = base.Project.FindSubsystem<SubsystemPickables>(true);
			for (int i = 0; i < this.SlotsCount; i++)
			{
				int x = this.GetClothes((ClothingSlot)i).Count;
				for (int j = 0; j < x; j++)
				{
					int slotValue = this.GetSlotValue(i);
					int count = this.RemoveSlotItems(i, 1);
					Vector3 value = random.Float(5f, 10f) * Vector3.Normalize(new Vector3(random.Float(-1f, 1f), random.Float(1f, 2f), random.Float(-1f, 1f)));
					subsystemPickables.AddPickable(slotValue, count, position, new Vector3?(value), null);
				}
			}
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x000ADF43 File Offset: 0x000AC143
		public virtual void Display_DeviceReset()
		{
			this.m_clothedTexturesValid = false;
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x000ADF4C File Offset: 0x000AC14C
		public virtual bool CanWearClothing(int value)
		{
			ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(value)].GetClothingData(Terrain.ExtractData(value));
			IList<int> list = this.GetClothes(clothingData.Slot);
			if (list.Count == 0)
			{
				return true;
			}
			int v2 = list[list.Count - 1];
			ClothingData clothingData2 = BlocksManager.Blocks[Terrain.ExtractContents(v2)].GetClothingData(Terrain.ExtractData(v2));
			return clothingData.Layer > clothingData2.Layer;
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x000ADFC4 File Offset: 0x000AC1C4
		public virtual void UpdateRenderTargets()
		{
			if (this.m_skinTexture == null || this.m_componentPlayer.PlayerData.CharacterSkinName != this.m_skinTextureName)
			{
				if (CharacterSkinsManager.HasSkinRes(this.m_componentPlayer.PlayerData.CharacterSkinName))
				{
					this.m_skinTexture = CharacterSkinsManager.LoadTexture(this.m_componentPlayer.PlayerData.CharacterSkinName);
					this.m_skinTextureName = this.m_componentPlayer.PlayerData.CharacterSkinName;
					Utilities.Dispose<RenderTarget2D>(ref this.m_innerClothedTexture);
					Utilities.Dispose<RenderTarget2D>(ref this.m_outerClothedTexture);
				}
				else if (Time.PeriodicEvent(1.0, 0.0))
				{
					if (CommonLib.WorkType == WorkType.Client)
					{
						CommonLib.Net.QueuePackage(new ComponentClothingPackage(this.m_componentPlayer.PlayerData.CharacterSkinName, ComponentClothingPackage.DataType.RequestSkin));
					}
					else if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.QueuePackage(new ComponentClothingPackage(this.m_componentPlayer.PlayerData.CharacterSkinName, ComponentClothingPackage.DataType.WhoHas));
					}
				}
				if (this.m_skinTexture == null)
				{
					this.m_skinTexture = CharacterSkinsManager.LoadTexture("$Male1");
				}
			}
			if (this.m_innerClothedTexture == null || this.m_innerClothedTexture.Width != this.m_skinTexture.Width || this.m_innerClothedTexture.Height != this.m_skinTexture.Height)
			{
				this.m_innerClothedTexture = new RenderTarget2D(this.m_skinTexture.Width, this.m_skinTexture.Height, 1, ColorFormat.Rgba8888, DepthFormat.None);
				this.m_componentHumanModel.TextureOverride = this.m_innerClothedTexture;
				this.m_clothedTexturesValid = false;
			}
			if (this.m_outerClothedTexture == null || this.m_outerClothedTexture.Width != this.m_skinTexture.Width || this.m_outerClothedTexture.Height != this.m_skinTexture.Height)
			{
				this.m_outerClothedTexture = new RenderTarget2D(this.m_skinTexture.Width, this.m_skinTexture.Height, 1, ColorFormat.Rgba8888, DepthFormat.None);
				this.m_componentOuterClothingModel.TextureOverride = this.m_outerClothedTexture;
				this.m_clothedTexturesValid = false;
			}
			if (ComponentClothing.DrawClothedTexture && !this.m_clothedTexturesValid)
			{
				this.m_clothedTexturesValid = true;
				Rectangle scissorRectangle = Display.ScissorRectangle;
				RenderTarget2D renderTarget = Display.RenderTarget;
				try
				{
					Display.RenderTarget = this.m_innerClothedTexture;
					Display.Clear(new Vector4?(new Vector4(Color.Transparent)), null, null);
					int num = 0;
					TexturedBatch2D texturedBatch2D = this.m_primitivesRenderer.TexturedBatch(this.m_skinTexture, false, num++, DepthStencilState.None, null, BlendState.NonPremultiplied, SamplerState.PointClamp);
					texturedBatch2D.QueueQuad(Vector2.Zero, new Vector2((float)this.m_innerClothedTexture.Width, (float)this.m_innerClothedTexture.Height), 0f, Vector2.Zero, Vector2.One, Color.White);
					ClothingSlot[] innerSlotsOrder = ComponentClothing.m_innerSlotsOrder;
					foreach (ClothingSlot slot in innerSlotsOrder)
					{
						foreach (int clothe in this.GetClothes(slot))
						{
							int data = Terrain.ExtractData(clothe);
							ClothingData clothingData = BlocksManager.Blocks[Terrain.ExtractContents(clothe)].GetClothingData(data);
							Color fabricColor = SubsystemPalette.GetFabricColor(this.m_subsystemTerrain, new int?(ClothingBlock.GetClothingColor(data)));
							texturedBatch2D = this.m_primitivesRenderer.TexturedBatch(clothingData.Texture, false, num++, DepthStencilState.None, null, BlendState.NonPremultiplied, SamplerState.PointClamp);
							if (!clothingData.IsOuter)
							{
								texturedBatch2D.QueueQuad(new Vector2(0f, 0f), new Vector2((float)this.m_innerClothedTexture.Width, (float)this.m_innerClothedTexture.Height), 0f, Vector2.Zero, Vector2.One, fabricColor);
							}
						}
					}
					this.m_primitivesRenderer.Flush(true, int.MaxValue);
					Display.RenderTarget = this.m_outerClothedTexture;
					Display.Clear(new Vector4?(new Vector4(Color.Transparent)), null, null);
					num = 0;
					innerSlotsOrder = ComponentClothing.m_outerSlotsOrder;
					foreach (ClothingSlot slot2 in innerSlotsOrder)
					{
						foreach (int clothe2 in this.GetClothes(slot2))
						{
							int data2 = Terrain.ExtractData(clothe2);
							ClothingData clothingData2 = BlocksManager.Blocks[Terrain.ExtractContents(clothe2)].GetClothingData(data2);
							Color fabricColor2 = SubsystemPalette.GetFabricColor(this.m_subsystemTerrain, new int?(ClothingBlock.GetClothingColor(data2)));
							texturedBatch2D = this.m_primitivesRenderer.TexturedBatch(clothingData2.Texture, false, num++, DepthStencilState.None, null, BlendState.NonPremultiplied, SamplerState.PointClamp);
							if (clothingData2.IsOuter)
							{
								texturedBatch2D.QueueQuad(new Vector2(0f, 0f), new Vector2((float)this.m_outerClothedTexture.Width, (float)this.m_outerClothedTexture.Height), 0f, Vector2.Zero, Vector2.One, fabricColor2);
							}
						}
					}
					this.m_primitivesRenderer.Flush(true, int.MaxValue);
				}
				finally
				{
					Display.RenderTarget = renderTarget;
					Display.ScissorRectangle = scissorRectangle;
				}
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x000AE564 File Offset: 0x000AC764
		public virtual void SetSlotValue(int slotIndex, object obj)
		{
			List<int> list = (List<int>)obj;
			this.SetClothes((ClothingSlot)slotIndex, list);
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000AE582 File Offset: 0x000AC782
		public virtual bool AddNetSlotItems(int slotIndex, int value, int count)
		{
			return false;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x000AE585 File Offset: 0x000AC785
		public virtual int RemoveSlotItems(int slotIndex, int count)
		{
			count = this.RemoveNetSlotItems(slotIndex, count);
			this.OnSlotChange(slotIndex);
			return count;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x000AE59C File Offset: 0x000AC79C
		public virtual int RemoveNetSlotItems(int slotIndex, int count)
		{
			if (count == 1)
			{
				List<int> list = new List<int>(this.GetClothes((ClothingSlot)slotIndex));
				if (list.Count > 0)
				{
					list.RemoveAt(list.Count - 1);
					this.SetClothes((ClothingSlot)slotIndex, list);
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x000AE5E1 File Offset: 0x000AC7E1
		public virtual void DropSlotItems(int slotIndex, Vector3 position, Vector3 velocity)
		{
		}

		// Token: 0x04000AA5 RID: 2725
		public SubsystemGameInfo m_subsystemGameInfo;

		// Token: 0x04000AA6 RID: 2726
		public SubsystemParticles m_subsystemParticles;

		// Token: 0x04000AA7 RID: 2727
		public SubsystemAudio m_subsystemAudio;

		// Token: 0x04000AA8 RID: 2728
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000AA9 RID: 2729
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000AAA RID: 2730
		public SubsystemPickables m_subsystemPickables;

		// Token: 0x04000AAB RID: 2731
		public ComponentGui m_componentGui;

		// Token: 0x04000AAC RID: 2732
		public ComponentHumanModel m_componentHumanModel;

		// Token: 0x04000AAD RID: 2733
		public ComponentBody m_componentBody;

		// Token: 0x04000AAE RID: 2734
		public ComponentOuterClothingModel m_componentOuterClothingModel;

		// Token: 0x04000AAF RID: 2735
		public ComponentVitalStats m_componentVitalStats;

		// Token: 0x04000AB0 RID: 2736
		public ComponentLocomotion m_componentLocomotion;

		// Token: 0x04000AB1 RID: 2737
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000AB2 RID: 2738
		public Texture2D m_skinTexture;

		// Token: 0x04000AB3 RID: 2739
		public string m_skinTextureName;

		// Token: 0x04000AB4 RID: 2740
		public RenderTarget2D m_innerClothedTexture;

		// Token: 0x04000AB5 RID: 2741
		public RenderTarget2D m_outerClothedTexture;

		// Token: 0x04000AB6 RID: 2742
		public PrimitivesRenderer2D m_primitivesRenderer = new PrimitivesRenderer2D();

		// Token: 0x04000AB7 RID: 2743
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000AB8 RID: 2744
		public float m_densityModifierApplied;

		// Token: 0x04000AB9 RID: 2745
		public double? m_lastTotalElapsedGameTime;

		// Token: 0x04000ABA RID: 2746
		public bool m_clothedTexturesValid;

		// Token: 0x04000ABB RID: 2747
		public static string fName = "ComponentClothing";

		// Token: 0x04000ABD RID: 2749
		public List<int> m_clothesList = new List<int>();

		// Token: 0x04000ABE RID: 2750
		public Dictionary<ClothingSlot, List<int>> m_clothes = new Dictionary<ClothingSlot, List<int>>();

		// Token: 0x04000ABF RID: 2751
		public static ClothingSlot[] m_innerSlotsOrder = new ClothingSlot[]
		{
			ClothingSlot.Head,
			ClothingSlot.Torso,
			ClothingSlot.Feet,
			ClothingSlot.Legs
		};

		// Token: 0x04000AC0 RID: 2752
		public static ClothingSlot[] m_outerSlotsOrder = new ClothingSlot[]
		{
			ClothingSlot.Head,
			ClothingSlot.Torso,
			ClothingSlot.Legs,
			ClothingSlot.Feet
		};

		// Token: 0x04000AC1 RID: 2753
		public static bool ShowClothedTexture = false;

		// Token: 0x04000AC2 RID: 2754
		public static bool DrawClothedTexture = true;
	}
}
