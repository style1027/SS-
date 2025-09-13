using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000240 RID: 576
	public class ComponentInventory : ComponentInventoryBase, IInventory
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x000BF69A File Offset: 0x000BD89A
		// (set) Token: 0x0600139B RID: 5019 RVA: 0x000BF6A2 File Offset: 0x000BD8A2
		public override int ActiveSlotIndex
		{
			get
			{
				return this.m_activeSlotIndex;
			}
			set
			{
				this.m_activeSlotIndex = MathUtils.Clamp(value, 0, this.VisibleSlotsCount - 1);
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x000BF6B9 File Offset: 0x000BD8B9
		// (set) Token: 0x0600139D RID: 5021 RVA: 0x000BF6C4 File Offset: 0x000BD8C4
		public override int VisibleSlotsCount
		{
			get
			{
				return this.m_visibleSlotsCount;
			}
			set
			{
				value = MathUtils.Clamp(value, 0, 10);
				if (value == this.m_visibleSlotsCount)
				{
					return;
				}
				this.m_visibleSlotsCount = value;
				this.ActiveSlotIndex = this.ActiveSlotIndex;
				ComponentFrame componentFrame = base.Entity.FindComponent<ComponentFrame>();
				if (componentFrame != null)
				{
					Vector3 position = componentFrame.Position + new Vector3(0f, 0.5f, 0f);
					Vector3 velocity = 1f * componentFrame.Rotation.GetForwardVector();
					for (int i = this.m_visibleSlotsCount; i < 10; i++)
					{
						this.DropSlotItems(i, position, velocity);
					}
				}
			}
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x000BF761 File Offset: 0x000BD961
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.ActiveSlotIndex = valuesDictionary.GetValue<int>("ActiveSlotIndex");
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x000BF77C File Offset: 0x000BD97C
		public override void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
			base.Save(valuesDictionary, entityToIdMap);
			valuesDictionary.SetValue<int>("ActiveSlotIndex", this.ActiveSlotIndex);
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x000BF797 File Offset: 0x000BD997
		public override int GetSlotCapacity(int slotIndex, int value)
		{
			if (slotIndex >= this.VisibleSlotsCount && slotIndex < 10)
			{
				return 0;
			}
			return BlocksManager.Blocks[Terrain.ExtractContents(value)].GetMaxStacking(value);
		}

		// Token: 0x04000CB5 RID: 3253
		public int m_activeSlotIndex;

		// Token: 0x04000CB6 RID: 3254
		public int m_visibleSlotsCount = 10;

		// Token: 0x04000CB7 RID: 3255
		public const int ShortInventorySlotsCount = 10;
	}
}
