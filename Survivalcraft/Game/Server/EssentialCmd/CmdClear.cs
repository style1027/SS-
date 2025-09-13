using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.EssentialCmd
{
	// Token: 0x02000433 RID: 1075
	public class CmdClear : AbstractProcessCmd
	{
		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x0014015B File Offset: 0x0013E35B
		public override string Cmd
		{
			get
			{
				return "clear";
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x00140162 File Offset: 0x0013E362
		public override string Introduce
		{
			get
			{
				return "/clear    -查看清理相关的命令帮助";
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060024DC RID: 9436 RVA: 0x00140169 File Offset: 0x0013E369
		public override int AuthLevel
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x0014016D File Offset: 0x0013E36D
		public override DisplayType Display
		{
			get
			{
				return DisplayType.Authority;
			}
		}

		// Token: 0x060024DE RID: 9438 RVA: 0x00140170 File Offset: 0x0013E370
		private void SendHelpMessage()
		{
			string message = "\n/clear item    -清除所有掉落物\n/clear animal    -清除所有动物\n/clear blockentity    -清除所有方块实体，包括箱子，熔炉等\n/clear sign    -清理所有牌子的数据";
			base.SendMessage("clear", message);
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x00140190 File Offset: 0x0013E390
		public override void ProcessCmd()
		{
			if (this.m_messageDatas.Length <= 1)
			{
				this.SendHelpMessage();
				return;
			}
			if (this.m_messageDatas[1] == "item")
			{
				int num = 0;
				foreach (Pickable item in GameManager.Project.FindSubsystem<SubsystemPickables>(true).Pickables)
				{
					item.Count = 0;
					item.ToRemove = true;
					num++;
				}
				base.SendMessage("clear", string.Format("清理了{0}个掉落物品", num));
				return;
			}
			if (this.m_messageDatas[1] == "animal")
			{
				int num2 = 0;
				foreach (ComponentCreature current in GameManager.Project.FindSubsystem<SubsystemCreatureSpawn>(true).Creatures)
				{
					if (!(current is ComponentPlayer))
					{
						current.ComponentSpawn.Despawn();
						num2++;
					}
				}
				base.SendMessage("clear", string.Format("清理了{0}只动物", num2));
				return;
			}
			if (this.m_messageDatas[1] == "blockentity")
			{
				SubsystemBlockEntities subsystemBlockEntities = GameManager.Project.FindSubsystem<SubsystemBlockEntities>();
				int blockEntityCount = 0;
				foreach (KeyValuePair<Point3, ComponentBlockEntity> keyValue in subsystemBlockEntities.m_blockEntities)
				{
					subsystemBlockEntities.Project.RemoveEntity(keyValue.Value.Entity, true);
					blockEntityCount++;
				}
				base.SendMessage("test", string.Format("清理掉 {0} 个方块实体", blockEntityCount));
				return;
			}
			if (this.m_messageDatas[1] == "sign")
			{
				int signCount = 0;
				SubsystemSignBlockBehavior subsystemSignBlockBehavior = GameManager.Project.FindSubsystem<SubsystemSignBlockBehavior>();
				foreach (KeyValuePair<Point3, SubsystemSignBlockBehavior.TextData> keyValue2 in subsystemSignBlockBehavior.m_textsByPoint)
				{
					Point3 point = keyValue2.Key;
					subsystemSignBlockBehavior.OnBlockRemoved(0, 0, point.X, point.Y, point.Z);
					signCount++;
				}
				base.SendMessage("clear", string.Format("清理了{0}个牌子数据", signCount));
				return;
			}
			if (this.m_messageDatas[1] == "user")
			{
				base.SendMessage("clear'", "该功能还没完善");
				return;
			}
			if (this.m_messageDatas[1] == "allusers")
			{
				base.SendMessage("clear'", "该功能还没完善");
				return;
			}
			if (this.m_messageDatas[1] == "entity")
			{
				base.SendMessage("clear'", "该功能还没完善");
				return;
			}
			this.SendHelpMessage();
		}
	}
}
