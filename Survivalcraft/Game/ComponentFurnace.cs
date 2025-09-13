using System;
using System.Globalization;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000235 RID: 565
	public class ComponentFurnace : ComponentInventoryBase, IUpdateable
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060012C6 RID: 4806 RVA: 0x000B7302 File Offset: 0x000B5502
		public int RemainsSlotIndex
		{
			get
			{
				return this.SlotsCount - 1;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060012C7 RID: 4807 RVA: 0x000B730C File Offset: 0x000B550C
		public int ResultSlotIndex
		{
			get
			{
				return this.SlotsCount - 2;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x000B7316 File Offset: 0x000B5516
		public int FuelSlotIndex
		{
			get
			{
				return this.SlotsCount - 3;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060012C9 RID: 4809 RVA: 0x000B7320 File Offset: 0x000B5520
		public float HeatLevel
		{
			get
			{
				return this.m_heatLevel;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x000B7328 File Offset: 0x000B5528
		public float SmeltingProgress
		{
			get
			{
				return this.m_smeltingProgress;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060012CB RID: 4811 RVA: 0x000B7330 File Offset: 0x000B5530
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000B7333 File Offset: 0x000B5533
		public override int GetSlotCapacity(int slotIndex, int value)
		{
			if (slotIndex != this.FuelSlotIndex)
			{
				return base.GetSlotCapacity(slotIndex, value);
			}
			if (BlocksManager.Blocks[Terrain.ExtractContents(value)].FuelHeatLevel > 0f)
			{
				return base.GetSlotCapacity(slotIndex, value);
			}
			return 0;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x000B7369 File Offset: 0x000B5569
		public override void AddSlotItems(int slotIndex, int value, int count)
		{
			this.m_updateSmeltingRecipe = true;
			base.AddSlotItems(slotIndex, value, count);
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x000B737B File Offset: 0x000B557B
		public override int RemoveSlotItems(int slotIndex, int count)
		{
			this.m_updateSmeltingRecipe = true;
			return base.RemoveSlotItems(slotIndex, count);
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x000B738C File Offset: 0x000B558C
		public override void SetSlotValue(int slotIndex, object obj)
		{
			this.m_updateSmeltingRecipe = true;
			base.SetSlotValue(slotIndex, obj);
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x000B73A0 File Offset: 0x000B55A0
		public void Update(float dt)
		{
			if (CommonLib.WorkType == WorkType.Client)
			{
				return;
			}
			Point3 coordinates = this.m_componentBlockEntity.Coordinates;
			if (this.m_heatLevel > 0f)
			{
				this.m_fireTimeRemaining = MathUtils.Max(0f, this.m_fireTimeRemaining - dt);
				if (this.m_fireTimeRemaining == 0f)
				{
					this.m_heatLevel = 0f;
				}
			}
			if (this.m_updateSmeltingRecipe)
			{
				this.m_updateSmeltingRecipe = false;
				float heatLevel = 0f;
				if (this.m_heatLevel > 0f)
				{
					heatLevel = this.m_heatLevel;
				}
				else
				{
					ComponentInventoryBase.Slot slot = this.m_slots[this.FuelSlotIndex];
					if (slot.Count > 0)
					{
						int num = Terrain.ExtractContents(slot.Value);
						heatLevel = BlocksManager.Blocks[num].FuelHeatLevel;
					}
				}
				CraftingRecipe craftingRecipe = this.FindSmeltingRecipe(heatLevel);
				if (craftingRecipe != this.m_smeltingRecipe)
				{
					this.m_smeltingRecipe = ((craftingRecipe != null && craftingRecipe.ResultValue != 0) ? craftingRecipe : null);
					this.m_smeltingProgress = 0f;
				}
			}
			if (this.m_smeltingRecipe == null)
			{
				this.m_heatLevel = 0f;
				this.m_fireTimeRemaining = 0f;
			}
			if (this.m_smeltingRecipe != null && this.m_fireTimeRemaining <= 0f)
			{
				ComponentInventoryBase.Slot slot2 = this.m_slots[this.FuelSlotIndex];
				if (slot2.Count > 0)
				{
					int num2 = Terrain.ExtractContents(slot2.Value);
					Block block = BlocksManager.Blocks[num2];
					if (block.GetExplosionPressure(slot2.Value) > 0f)
					{
						slot2.Count = 0;
						this.m_subsystemExplosions.TryExplodeBlock(coordinates.X, coordinates.Y, coordinates.Z, slot2.Value, this.m_componentBlockEntity.OwnPlayerData);
					}
					else if (block.FuelHeatLevel > 0f)
					{
						ComponentInventoryBase.Slot slot3 = slot2;
						int count = slot3.Count;
						slot3.Count = count - 1;
						this.m_fireTimeRemaining = block.FuelFireDuration;
						this.m_heatLevel = block.FuelHeatLevel;
					}
					this.OnSlotChange(this.FuelSlotIndex);
				}
			}
			if (this.m_fireTimeRemaining <= 0f)
			{
				this.m_smeltingRecipe = null;
				this.m_smeltingProgress = 0f;
			}
			if (this.m_smeltingRecipe != null)
			{
				this.m_smeltingProgress = MathUtils.Min(this.m_smeltingProgress + 0.15f * dt, 1f);
				this.isRun = true;
				if (this.m_smeltingProgress >= 1f)
				{
					for (int i = 0; i < this.m_furnaceSize; i++)
					{
						if (this.m_slots[i].Count > 0)
						{
							ComponentInventoryBase.Slot slot4 = this.m_slots[i];
							int count = slot4.Count;
							slot4.Count = count - 1;
							this.OnSlotChange(i);
						}
					}
					this.m_slots[this.ResultSlotIndex].Value = this.m_smeltingRecipe.ResultValue;
					this.m_slots[this.ResultSlotIndex].Count += this.m_smeltingRecipe.ResultCount;
					if (this.m_smeltingRecipe.RemainsValue != 0 && this.m_smeltingRecipe.RemainsCount > 0)
					{
						this.m_slots[this.RemainsSlotIndex].Value = this.m_smeltingRecipe.RemainsValue;
						this.m_slots[this.RemainsSlotIndex].Count += this.m_smeltingRecipe.RemainsCount;
						this.OnSlotChange(this.RemainsSlotIndex);
					}
					this.OnSlotChange(this.ResultSlotIndex);
					this.m_smeltingRecipe = null;
					this.m_smeltingProgress = 0f;
					this.m_updateSmeltingRecipe = true;
				}
			}
			TerrainChunk chunkAtCell = this.m_subsystemTerrain.Terrain.GetChunkAtCell(coordinates.X, coordinates.Z);
			if (chunkAtCell != null && chunkAtCell.State == TerrainChunkState.Valid)
			{
				int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(coordinates.X, coordinates.Y, coordinates.Z);
				int contents = Terrain.ExtractContents(cellValue);
				if (this.m_heatLevel > 0f)
				{
					if (contents != 65)
					{
						this.m_subsystemTerrain.ChangeCell(coordinates.X, coordinates.Y, coordinates.Z, Terrain.ReplaceContents(cellValue, 65), true, null);
					}
				}
				else if (contents != 64)
				{
					this.m_subsystemTerrain.ChangeCell(coordinates.X, coordinates.Y, coordinates.Z, Terrain.ReplaceContents(cellValue, 64), true, null);
				}
			}
			if (this.isRun && CommonLib.WorkType != WorkType.Client && this.m_smeltingRecipe == null && this.m_fireTimeRemaining == 0f)
			{
				this.isRun = false;
				CommonLib.Net.QueuePackage(new ComponentFurnacePackage(base.Entity.EntityId, this.m_fireTimeRemaining, this.m_smeltingProgress, this.m_heatLevel));
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x000B784C File Offset: 0x000B5A4C
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
			this.m_componentBlockEntity = base.Entity.FindComponent<ComponentBlockEntity>(true);
			this.m_furnaceSize = this.SlotsCount - 3;
			if (this.m_furnaceSize < 1 || this.m_furnaceSize > 3)
			{
				throw new InvalidOperationException("Invalid furnace size.");
			}
			this.m_fireTimeRemaining = valuesDictionary.GetValue<float>("FireTimeRemaining");
			this.m_heatLevel = valuesDictionary.GetValue<float>("HeatLevel");
			this.m_updateSmeltingRecipe = true;
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x000B78EB File Offset: 0x000B5AEB
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			base.Save(valuesDictionary, entityToIdMap);
			valuesDictionary.SetValue<float>("FireTimeRemaining", this.m_fireTimeRemaining);
			valuesDictionary.SetValue<float>("HeatLevel", this.m_heatLevel);
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x000B7918 File Offset: 0x000B5B18
		public CraftingRecipe FindSmeltingRecipe(float heatLevel)
		{
			if (heatLevel > 0f)
			{
				for (int i = 0; i < this.m_furnaceSize; i++)
				{
					int slotValue = this.GetSlotValue(i);
					int num = Terrain.ExtractContents(slotValue);
					int num2 = Terrain.ExtractData(slotValue);
					if (this.GetSlotCount(i) > 0)
					{
						Block block = BlocksManager.Blocks[num];
						this.m_matchedIngredients[i] = block.CraftingId + ":" + num2.ToString(CultureInfo.InvariantCulture);
					}
					else
					{
						this.m_matchedIngredients[i] = null;
					}
				}
				ComponentPlayer componentPlayer = base.FindInteractingPlayer();
				CraftingRecipe craftingRecipe = CraftingRecipesManager.FindMatchingRecipe(this.m_subsystemTerrain, this.m_matchedIngredients, heatLevel, componentPlayer);
				if (craftingRecipe != null && craftingRecipe.ResultValue != 0)
				{
					if (craftingRecipe.RequiredHeatLevel <= 0f)
					{
						craftingRecipe = null;
					}
					if (craftingRecipe != null)
					{
						ComponentInventoryBase.Slot slot = this.m_slots[this.ResultSlotIndex];
						int num3 = Terrain.ExtractContents(craftingRecipe.ResultValue);
						if (slot.Count != 0 && (craftingRecipe.ResultValue != slot.Value || craftingRecipe.ResultCount + slot.Count > BlocksManager.Blocks[num3].MaxStacking))
						{
							craftingRecipe = null;
						}
					}
					if (craftingRecipe != null && craftingRecipe.RemainsValue != 0 && craftingRecipe.RemainsCount > 0)
					{
						if (this.m_slots[this.RemainsSlotIndex].Count == 0 || this.m_slots[this.RemainsSlotIndex].Value == craftingRecipe.RemainsValue)
						{
							if (BlocksManager.Blocks[Terrain.ExtractContents(craftingRecipe.RemainsValue)].MaxStacking - this.m_slots[this.RemainsSlotIndex].Count < craftingRecipe.RemainsCount)
							{
								craftingRecipe = null;
							}
						}
						else
						{
							craftingRecipe = null;
						}
					}
				}
				if (craftingRecipe != null && !string.IsNullOrEmpty(craftingRecipe.Message) && componentPlayer != null)
				{
					componentPlayer.ComponentGui.DisplaySmallMessage(craftingRecipe.Message, Color.White, true, true);
				}
				return craftingRecipe;
			}
			return null;
		}

		// Token: 0x04000BEE RID: 3054
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000BEF RID: 3055
		public SubsystemExplosions m_subsystemExplosions;

		// Token: 0x04000BF0 RID: 3056
		public ComponentBlockEntity m_componentBlockEntity;

		// Token: 0x04000BF1 RID: 3057
		public int m_furnaceSize;

		// Token: 0x04000BF2 RID: 3058
		public string[] m_matchedIngredients = new string[9];

		// Token: 0x04000BF3 RID: 3059
		public float m_fireTimeRemaining;

		// Token: 0x04000BF4 RID: 3060
		public float m_heatLevel;

		// Token: 0x04000BF5 RID: 3061
		public bool m_updateSmeltingRecipe;

		// Token: 0x04000BF6 RID: 3062
		public CraftingRecipe m_smeltingRecipe;

		// Token: 0x04000BF7 RID: 3063
		public float m_smeltingProgress;

		// Token: 0x04000BF8 RID: 3064
		private bool isRun;
	}
}
