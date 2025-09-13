using System;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000435 RID: 1077
	public class CmdItem : AbstractProcessCmd
	{
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060024E7 RID: 9447 RVA: 0x001405AE File Offset: 0x0013E7AE
		public override string Cmd
		{
			get
			{
				return "item";
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x001405B5 File Offset: 0x0013E7B5
		public override string Introduce
		{
			get
			{
				return "/item (物品id) (数量)    -获取物品";
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060024E9 RID: 9449 RVA: 0x001405BC File Offset: 0x0013E7BC
		public override int AuthLevel
		{
			get
			{
				return 30;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x001405C0 File Offset: 0x0013E7C0
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x001405C4 File Offset: 0x0013E7C4
		public override void ProcessCmd()
		{
			if (this.m_isTerminal)
			{
				base.SendMessage("item", "控制台不能使用哦");
				return;
			}
			int valueID;
			int count;
			if (this.m_messageDatas.Length == 3 && int.TryParse(this.m_messageDatas[1], out valueID) && int.TryParse(this.m_messageDatas[2], out count))
			{
				ComponentInventory inventory = this.m_client.PlayerData.ComponentPlayer.Entity.FindComponent<ComponentInventory>();
				for (int index = 0; index < inventory.SlotsCount; index++)
				{
					int slotValue = inventory.GetSlotValue(index);
					int slotCount = inventory.GetSlotCount(index);
					int slotCapacity = inventory.GetSlotCapacity(index, valueID);
					if ((slotCount == 0 || slotValue == valueID) && slotCount + count <= slotCapacity)
					{
						inventory.AddSlotItems(index, valueID, count);
						base.SendMessage("item", "物品已经送达，请注意你的背包");
						return;
					}
				}
				base.SendMessage("item", "你的背包已经满了");
			}
		}
	}
}
