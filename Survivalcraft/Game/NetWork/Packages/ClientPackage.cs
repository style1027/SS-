using System;
using System.Collections.Generic;

namespace Game.NetWork.Packages
{
	// Token: 0x0200046D RID: 1133
	public class ClientPackage : IPackage
	{
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060026EE RID: 9966 RVA: 0x00147DAE File Offset: 0x00145FAE
		public byte ID
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x00147DB1 File Offset: 0x00145FB1
		// (set) Token: 0x060026F0 RID: 9968 RVA: 0x00147DB9 File Offset: 0x00145FB9
		public Client To { get; set; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060026F1 RID: 9969 RVA: 0x00147DC2 File Offset: 0x00145FC2
		// (set) Token: 0x060026F2 RID: 9970 RVA: 0x00147DCA File Offset: 0x00145FCA
		public Client Except { get; set; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x00147DD3 File Offset: 0x00145FD3
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x00147DDB File Offset: 0x00145FDB
		public Client From { get; set; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x00147DE4 File Offset: 0x00145FE4
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.NotConnected;
			}
		}

		// Token: 0x060026F6 RID: 9974 RVA: 0x00147DE7 File Offset: 0x00145FE7
		public ClientPackage()
		{
		}

		// Token: 0x060026F7 RID: 9975 RVA: 0x00147DEF File Offset: 0x00145FEF
		public ClientPackage(byte id, Guid tokenId, Guid guid, string communityId, string nickname)
		{
			this.eventType = ClientPackage.EventType.Add;
			this.m_client = new Client(null, id, tokenId, guid, null, communityId, nickname);
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x00147E12 File Offset: 0x00146012
		public ClientPackage(byte id)
		{
			this.eventType = ClientPackage.EventType.Remove;
			this.m_client = new Client(null, id, Guid.Empty, Guid.Empty, null, null, null);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x00147E3B File Offset: 0x0014603B
		public ClientPackage(byte id, ClientState clientState)
		{
			this.eventType = ClientPackage.EventType.StateChange;
			this.m_client = new Client(null, id, Guid.Empty, Guid.Empty, null, null, null);
			this.m_client.State = clientState;
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x00147E70 File Offset: 0x00146070
		public ClientPackage(IEnumerable<Client> clients)
		{
			this.m_list = new List<Client>();
			this.m_list.AddRange(clients);
			this.eventType = ClientPackage.EventType.SyncList;
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x00147E98 File Offset: 0x00146098
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			switch (this.eventType)
			{
			case ClientPackage.EventType.Add:
				netNode.AddClient(new Client(this.From.Peer, this.m_client.ID, this.m_client.TokenId, this.m_client.GUID, projectNet, this.m_client.CommunityAccountId, this.m_client.Nickname));
				return;
			case ClientPackage.EventType.Remove:
				if (netNode.Clients.ContainsKey((int)this.m_client.ID))
				{
					Client client = netNode.Clients[(int)this.m_client.ID];
					client.State = ClientState.NotConnected;
					netNode.OnClientStateChanged(client);
					netNode.Clients.Remove((int)this.m_client.ID);
					return;
				}
				break;
			case ClientPackage.EventType.SyncList:
				foreach (Client c in this.m_list)
				{
					if (c.ID == 0)
					{
						c.Peer = this.From.Peer;
						c.Peer.Tag = c;
						netNode.Server = this.From;
					}
					else if (c.TokenId == CommonLib.Net.TokenId)
					{
						netNode.Self = c;
					}
					netNode.AddClient(c);
				}
				if (netNode.Self == null)
				{
					throw new Exception("Cannot find Self In Client List");
				}
				netNode.CurrentStage = NetNode.Stage.Connected;
				return;
			case ClientPackage.EventType.StateChange:
				if (netNode.Clients.ContainsKey((int)this.m_client.ID))
				{
					this.From = netNode.Clients[(int)this.m_client.ID];
					if (this.From.State != this.m_client.State)
					{
						this.From.State = this.m_client.State;
						Action<Client> onClientStateChanged = netNode.OnClientStateChanged;
						if (onClientStateChanged == null)
						{
							return;
						}
						onClientStateChanged(this.From);
					}
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x001480A0 File Offset: 0x001462A0
		public void ReadData(PackageStreamReader reader)
		{
			this.eventType = reader.ReadEnum<ClientPackage.EventType>();
			switch (this.eventType)
			{
			case ClientPackage.EventType.Add:
				this.m_client = this.ReadItem(reader);
				return;
			case ClientPackage.EventType.Remove:
				this.m_client = new Client(null, reader.ReadByte(), Guid.Empty, Guid.Empty, null, null, null);
				return;
			case ClientPackage.EventType.SyncList:
			{
				this.m_list = new List<Client>();
				byte count = reader.ReadByte();
				for (int i = 0; i < (int)count; i++)
				{
					this.m_list.Add(this.ReadItem(reader));
				}
				return;
			}
			case ClientPackage.EventType.StateChange:
				this.m_client = new Client(null, reader.ReadByte(), Guid.Empty, Guid.Empty, null, null, null);
				this.m_client.State = reader.ReadEnum<ClientState>();
				return;
			default:
				return;
			}
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00148168 File Offset: 0x00146368
		public void WriteData(PackageStreamWriter writer)
		{
			writer.WriteEnum<ClientPackage.EventType>(this.eventType);
			switch (this.eventType)
			{
			case ClientPackage.EventType.Add:
				this.WriteItem(writer, this.m_client);
				return;
			case ClientPackage.EventType.Remove:
				writer.Write(this.m_client.ID);
				return;
			case ClientPackage.EventType.SyncList:
				writer.Write((byte)this.m_list.Count);
				using (List<Client>.Enumerator enumerator = this.m_list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Client c = enumerator.Current;
						this.WriteItem(writer, c);
					}
					return;
				}
				break;
			case ClientPackage.EventType.StateChange:
				break;
			default:
				return;
			}
			writer.Write(this.m_client.ID);
			writer.WriteEnum<ClientState>(this.m_client.State);
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0014823C File Offset: 0x0014643C
		private void WriteItem(PackageStreamWriter writer, Client client)
		{
			writer.Write(client.ID);
			writer.Write(client.TokenId);
			writer.Write(client.GUID);
			writer.Write(client.CommunityAccountId ?? string.Empty);
			writer.Write(client.Nickname ?? string.Empty);
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x00148297 File Offset: 0x00146497
		private Client ReadItem(PackageStreamReader reader)
		{
			return new Client(null, reader.ReadByte(), reader.ReadGuid(), reader.ReadGuid(), null, reader.ReadString(), reader.ReadString());
		}

		// Token: 0x040019F5 RID: 6645
		private ClientPackage.EventType eventType;

		// Token: 0x040019F6 RID: 6646
		private Client m_client;

		// Token: 0x040019F7 RID: 6647
		private List<Client> m_list;

		// Token: 0x0200075D RID: 1885
		private enum EventType
		{
			// Token: 0x04002492 RID: 9362
			Add,
			// Token: 0x04002493 RID: 9363
			Remove,
			// Token: 0x04002494 RID: 9364
			SyncList,
			// Token: 0x04002495 RID: 9365
			StateChange
		}
	}
}
