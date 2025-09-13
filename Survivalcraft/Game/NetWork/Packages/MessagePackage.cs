using System;
using System.Collections.Generic;
using Game.Server;
using Game.Server.Event;

namespace Game.NetWork.Packages
{
	// Token: 0x0200048D RID: 1165
	public class MessagePackage : IPackage
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060028D6 RID: 10454 RVA: 0x00150210 File Offset: 0x0014E410
		public byte ID
		{
			get
			{
				return 26;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x00150214 File Offset: 0x0014E414
		// (set) Token: 0x060028D8 RID: 10456 RVA: 0x0015021C File Offset: 0x0014E41C
		public Client To { get; set; }

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x00150225 File Offset: 0x0014E425
		// (set) Token: 0x060028DA RID: 10458 RVA: 0x0015022D File Offset: 0x0014E42D
		public Client Except { get; set; }

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x00150236 File Offset: 0x0014E436
		// (set) Token: 0x060028DC RID: 10460 RVA: 0x0015023E File Offset: 0x0014E43E
		public Client From { get; set; }

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x00150247 File Offset: 0x0014E447
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x0015024A File Offset: 0x0014E44A
		public MessagePackage()
		{
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x0015025D File Offset: 0x0014E45D
		public MessagePackage(string playerName, string Message, byte type, List<byte> toClients)
		{
			this.m_messageMode = MessagePackage.MessageMode.BaseMessage;
			this.m_message = Message;
			this.m_playerName = playerName;
			this.m_messageType = type;
			if (toClients != null)
			{
				this.m_toClients.AddRange(toClients);
			}
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x001502A0 File Offset: 0x0014E4A0
		public MessagePackage(string largeText, string smallText, float duration, float delay)
		{
			this.m_messageMode = MessagePackage.MessageMode.LargeMessage;
			this.m_largeText = ((largeText == null) ? "" : largeText);
			this.m_smallText = ((smallText == null) ? "" : smallText);
			this.m_duration = duration;
			this.m_delay = delay;
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x001502F8 File Offset: 0x0014E4F8
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<MessagePackage.MessageMode>(this.m_messageMode);
			MessagePackage.MessageMode messageMode = this.m_messageMode;
			if (messageMode != MessagePackage.MessageMode.BaseMessage)
			{
				if (messageMode != MessagePackage.MessageMode.LargeMessage)
				{
					return;
				}
				writer.Write(this.m_largeText);
				writer.Write(this.m_smallText);
				writer.Write(this.m_duration);
				writer.Write(this.m_delay);
				return;
			}
			else
			{
				writer.Write(this.m_messageType);
				writer.Write((byte)this.m_toClients.Count);
				byte i = 0;
				while ((int)i < this.m_toClients.Count)
				{
					writer.Write(this.m_toClients[(int)i]);
					i += 1;
				}
				writer.Write(this.m_message);
				if (this.m_playerName == null)
				{
					writer.Write(false);
					return;
				}
				writer.Write(true);
				writer.Write(this.m_playerName);
				return;
			}
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x001503C8 File Offset: 0x0014E5C8
		public void ReadData(PackageStreamReader reader)
		{
			this.m_messageMode = reader.ReadEnum<MessagePackage.MessageMode>();
			MessagePackage.MessageMode messageMode = this.m_messageMode;
			if (messageMode != MessagePackage.MessageMode.BaseMessage)
			{
				if (messageMode != MessagePackage.MessageMode.LargeMessage)
				{
					return;
				}
				this.m_largeText = reader.ReadString();
				this.m_smallText = reader.ReadString();
				this.m_duration = reader.ReadSingle();
				this.m_delay = reader.ReadSingle();
			}
			else
			{
				this.m_messageType = reader.ReadByte();
				byte count = reader.ReadByte();
				for (int i = 0; i < (int)count; i++)
				{
					this.m_toClients.Add(reader.ReadByte());
				}
				this.m_message = reader.ReadString();
				if (reader.ReadBoolean())
				{
					this.m_playerName = reader.ReadString();
					return;
				}
			}
		}

		// Token: 0x060028E3 RID: 10467 RVA: 0x00150474 File Offset: 0x0014E674
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			MessagePackage.MessageMode messageMode = this.m_messageMode;
			if (messageMode != MessagePackage.MessageMode.BaseMessage)
			{
				if (messageMode != MessagePackage.MessageMode.LargeMessage)
				{
					return;
				}
				if (!isServer)
				{
					foreach (PlayerData player in projectNet.FindSubsystem<SubsystemPlayers>().PlayersData)
					{
						ComponentPlayer componentPlayer = player.ComponentPlayer;
						if (componentPlayer != null)
						{
							ComponentGui componentGui = componentPlayer.ComponentGui;
							if (componentGui != null)
							{
								componentGui.DisplayLargeMessage(this.m_largeText, this.m_smallText, this.m_duration, this.m_delay);
							}
						}
					}
				}
			}
			else
			{
				SubsystemGameWidgets m_gameWidgets = projectNet.FindSubsystem<SubsystemGameWidgets>();
				bool External = false;
				MessageEventManager.ReceiveMessage(this.m_playerName, netNode, this.From, this.m_message, this.m_messageType, out External);
				m_gameWidgets.AddNetMessage(this.m_message, this.m_playerName, this.m_messageType, this.m_toClients, External);
				if (isServer)
				{
					this.m_playerName = this.From.PlayerData.Name;
					if (CmdManager.HandleMessage(this.m_playerName, netNode, this.From, this.m_message, false))
					{
						return;
					}
					if (!projectNet.FindSubsystem<SubsystemPlayers>().NoMsgPlayerGuidList.Contains(this.From.GUID.ToString()))
					{
						this.Except = this.From;
						netNode.QueuePackage(this);
						return;
					}
				}
			}
		}

		// Token: 0x04001B10 RID: 6928
		public string m_message;

		// Token: 0x04001B11 RID: 6929
		public string m_playerName;

		// Token: 0x04001B12 RID: 6930
		public byte m_messageType;

		// Token: 0x04001B13 RID: 6931
		public List<byte> m_toClients = new List<byte>();

		// Token: 0x04001B14 RID: 6932
		public string m_largeText;

		// Token: 0x04001B15 RID: 6933
		public string m_smallText;

		// Token: 0x04001B16 RID: 6934
		public float m_duration;

		// Token: 0x04001B17 RID: 6935
		public float m_delay;

		// Token: 0x04001B18 RID: 6936
		public MessagePackage.MessageMode m_messageMode;

		// Token: 0x0200079C RID: 1948
		public enum MessageMode : byte
		{
			// Token: 0x0400257A RID: 9594
			BaseMessage,
			// Token: 0x0400257B RID: 9595
			LargeMessage
		}
	}
}
