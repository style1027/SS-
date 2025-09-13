using System;
using System.Globalization;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000220 RID: 544
	public class ComponentCraftingTable : ComponentInventoryBase
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x000AE667 File Offset: 0x000AC867
		public int RemainsSlotIndex
		{
			get
			{
				return this.SlotsCount - 1;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x000AE671 File Offset: 0x000AC871
		public int ResultSlotIndex
		{
			get
			{
				return this.SlotsCount - 2;
			}
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x000AE67B File Offset: 0x000AC87B
		public override int GetSlotCapacity(int slotIndex, int value)
		{
			if (slotIndex < this.SlotsCount - 2)
			{
				return base.GetSlotCapacity(slotIndex, value);
			}
			return 0;
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x000AE692 File Offset: 0x000AC892
		public override void AddSlotItems(int slotIndex, int value, int count)
		{
			base.AddSlotItems(slotIndex, value, count);
			this.UpdateCraftingResult();
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x000AE6A4 File Offset: 0x000AC8A4
		public override int RemoveSlotItems(int slotIndex, int count)
		{
			int num = 0;
			if (slotIndex == this.ResultSlotIndex)
			{
				if (this.m_matchedRecipe != null)
				{
					if (this.m_matchedRecipe.RemainsValue != 0 && this.m_matchedRecipe.RemainsCount > 0)
					{
						if (this.m_slots[this.RemainsSlotIndex].Count == 0 || this.m_slots[this.RemainsSlotIndex].Value == this.m_matchedRecipe.RemainsValue)
						{
							int num2 = BlocksManager.Blocks[Terrain.ExtractContents(this.m_matchedRecipe.RemainsValue)].GetMaxStacking(this.m_matchedRecipe.RemainsValue) - this.m_slots[this.RemainsSlotIndex].Count;
							count = MathUtils.Min(count, num2 / this.m_matchedRecipe.RemainsCount * this.m_matchedRecipe.ResultCount);
						}
						else
						{
							count = 0;
						}
					}
					count = count / this.m_matchedRecipe.ResultCount * this.m_matchedRecipe.ResultCount;
					num = base.RemoveSlotItems(slotIndex, count);
					if (num > 0)
					{
						for (int i = 0; i < 9; i++)
						{
							if (!string.IsNullOrEmpty(this.m_matchedIngredients[i]))
							{
								int index = i % 3 + this.m_craftingGridSize * (i / 3);
								this.m_slots[index].Count = MathUtils.Max(this.m_slots[index].Count - num / this.m_matchedRecipe.ResultCount, 0);
								this.OnSlotChange(index);
							}
						}
						if (this.m_matchedRecipe.RemainsValue != 0 && this.m_matchedRecipe.RemainsCount > 0)
						{
							this.m_slots[this.RemainsSlotIndex].Value = this.m_matchedRecipe.RemainsValue;
							this.m_slots[this.RemainsSlotIndex].Count += num / this.m_matchedRecipe.ResultCount * this.m_matchedRecipe.RemainsCount;
							this.OnSlotChange(this.RemainsSlotIndex);
						}
						ComponentPlayer componentPlayer = base.FindInteractingPlayer();
						if (componentPlayer != null && componentPlayer.PlayerStats != null)
						{
							componentPlayer.PlayerStats.ItemsCrafted += (long)num;
						}
					}
				}
			}
			else
			{
				num = base.RemoveSlotItems(slotIndex, count);
			}
			this.UpdateCraftingResult();
			return num;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x000AE8D7 File Offset: 0x000ACAD7
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_craftingGridSize = (int)MathUtils.Sqrt((float)(this.SlotsCount - 2));
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x000AE8F8 File Offset: 0x000ACAF8
		public void UpdateCraftingResult()
		{
			int num = int.MaxValue;
			for (int i = 0; i < this.m_craftingGridSize; i++)
			{
				for (int j = 0; j < this.m_craftingGridSize; j++)
				{
					int num2 = i + j * 3;
					int slotIndex = i + j * this.m_craftingGridSize;
					int slotValue = this.GetSlotValue(slotIndex);
					int num3 = Terrain.ExtractContents(slotValue);
					int num4 = Terrain.ExtractData(slotValue);
					int slotCount = this.GetSlotCount(slotIndex);
					if (slotCount > 0)
					{
						Block block = BlocksManager.Blocks[num3];
						this.m_matchedIngredients[num2] = block.CraftingId + ":" + num4.ToString(CultureInfo.InvariantCulture);
						num = MathUtils.Min(num, slotCount);
					}
					else
					{
						this.m_matchedIngredients[num2] = null;
					}
				}
			}
			ComponentPlayer componentPlayer = base.FindInteractingPlayer();
			CraftingRecipe craftingRecipe = CraftingRecipesManager.FindMatchingRecipe(base.Project.FindSubsystem<SubsystemTerrain>(true), this.m_matchedIngredients, 0f, componentPlayer);
			if (craftingRecipe != null && craftingRecipe.ResultValue != 0)
			{
				this.m_matchedRecipe = craftingRecipe;
				this.m_slots[this.ResultSlotIndex].Value = craftingRecipe.ResultValue;
				this.m_slots[this.ResultSlotIndex].Count = craftingRecipe.ResultCount * num;
			}
			else
			{
				this.m_matchedRecipe = null;
				this.m_slots[this.ResultSlotIndex].Value = 0;
				this.m_slots[this.ResultSlotIndex].Count = 0;
			}
			this.OnSlotChange(this.ResultSlotIndex);
			if (craftingRecipe != null && !string.IsNullOrEmpty(craftingRecipe.Message) && componentPlayer != null)
			{
				componentPlayer.ComponentGui.DisplaySmallMessage(craftingRecipe.Message, Color.White, true, true);
			}
		}

		// Token: 0x04000AC6 RID: 2758
		public int m_craftingGridSize;

		// Token: 0x04000AC7 RID: 2759
		public string[] m_matchedIngredients = new string[9];

		// Token: 0x04000AC8 RID: 2760
		public CraftingRecipe m_matchedRecipe;
	}
}
