using System;
using System.Net;
using GameEntitySystem;
using LiteNetLib;

namespace Game.NetWork
{
	// Token: 0x02000464 RID: 1124
	public class Client
	{
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600265A RID: 9818 RVA: 0x00144C05 File Offset: 0x00142E05
		// (set) Token: 0x0600265B RID: 9819 RVA: 0x00144C0D File Offset: 0x00142E0D
		public bool IsLocalRemote { get; set; }

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600265C RID: 9820 RVA: 0x00144C16 File Offset: 0x00142E16
		// (set) Token: 0x0600265D RID: 9821 RVA: 0x00144C1E File Offset: 0x00142E1E
		public string Nickname { get; set; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x00144C27 File Offset: 0x00142E27
		// (set) Token: 0x0600265F RID: 9823 RVA: 0x00144C2F File Offset: 0x00142E2F
		public byte ID { get; internal set; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002660 RID: 9824 RVA: 0x00144C38 File Offset: 0x00142E38
		// (set) Token: 0x06002661 RID: 9825 RVA: 0x00144C40 File Offset: 0x00142E40
		public Guid GUID { get; internal set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002662 RID: 9826 RVA: 0x00144C49 File Offset: 0x00142E49
		// (set) Token: 0x06002663 RID: 9827 RVA: 0x00144C51 File Offset: 0x00142E51
		public Guid TokenId { get; internal set; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x00144C5A File Offset: 0x00142E5A
		// (set) Token: 0x06002665 RID: 9829 RVA: 0x00144C62 File Offset: 0x00142E62
		public bool Granted { get; internal set; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x00144C6B File Offset: 0x00142E6B
		// (set) Token: 0x06002667 RID: 9831 RVA: 0x00144C73 File Offset: 0x00142E73
		public NetPeer Peer { get; internal set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x00144C7C File Offset: 0x00142E7C
		// (set) Token: 0x06002669 RID: 9833 RVA: 0x00144C84 File Offset: 0x00142E84
		public ConnectionRequest Request { get; internal set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x0600266A RID: 9834 RVA: 0x00144C8D File Offset: 0x00142E8D
		// (set) Token: 0x0600266B RID: 9835 RVA: 0x00144C95 File Offset: 0x00142E95
		public IPEndPoint IPPoint { get; internal set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600266C RID: 9836 RVA: 0x00144C9E File Offset: 0x00142E9E
		// (set) Token: 0x0600266D RID: 9837 RVA: 0x00144CA6 File Offset: 0x00142EA6
		public ProjectNet ProjectNet { get; private set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x0600266E RID: 9838 RVA: 0x00144CAF File Offset: 0x00142EAF
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x00144CB7 File Offset: 0x00142EB7
		public SubsystemPlayers SubsystemPlayers { get; private set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002670 RID: 9840 RVA: 0x00144CC0 File Offset: 0x00142EC0
		public bool IsConnected
		{
			get
			{
				return this.Peer != null && this.Peer.ConnectionState != ConnectionState.Disconnected;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06002671 RID: 9841 RVA: 0x00144CDE File Offset: 0x00142EDE
		// (set) Token: 0x06002672 RID: 9842 RVA: 0x00144CE6 File Offset: 0x00142EE6
		public string CommunityAccountId { get; set; } = "-1";

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06002673 RID: 9843 RVA: 0x00144CEF File Offset: 0x00142EEF
		// (set) Token: 0x06002674 RID: 9844 RVA: 0x00144CF7 File Offset: 0x00142EF7
		public ClientState State { get; set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06002675 RID: 9845 RVA: 0x00144D00 File Offset: 0x00142F00
		public PlayerData PlayerData
		{
			get
			{
				return this.SubsystemPlayers.PlayersData.Find(delegate(PlayerData p)
				{
					byte? clientId = p.ClientId;
					int? num = (clientId != null) ? new int?((int)clientId.GetValueOrDefault()) : null;
					int id = (int)this.ID;
					return num.GetValueOrDefault() == id & num != null;
				});
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x00144D2C File Offset: 0x00142F2C
		// (set) Token: 0x06002677 RID: 9847 RVA: 0x00144D34 File Offset: 0x00142F34
		public Entity CachePlayerEntity { get; set; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x00144D3D File Offset: 0x00142F3D
		// (set) Token: 0x06002679 RID: 9849 RVA: 0x00144D45 File Offset: 0x00142F45
		public bool IsAddedToNetNode { get; private set; }

		// Token: 0x0600267A RID: 9850 RVA: 0x00144D4E File Offset: 0x00142F4E
		public Client(Guid guid, ProjectNet project)
		{
			this.GUID = guid;
			this.ProjectNet = project;
			this.State = ClientState.Connected;
			this.TokenId = Guid.NewGuid();
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x00144D84 File Offset: 0x00142F84
		public Client(NetPeer netPeer, byte id, Guid tokenId, Guid guid, ProjectNet projectNet, string dataId, string nickName)
		{
			this.ID = id;
			this.GUID = guid;
			this.TokenId = tokenId;
			this.ProjectNet = projectNet;
			this.Nickname = nickName;
			this.CommunityAccountId = dataId;
			this.Peer = netPeer;
			this.IsAddedToNetNode = true;
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x00144DDE File Offset: 0x00142FDE
		public Client(IPEndPoint iPEndPoint)
		{
			this.IPPoint = iPEndPoint;
			this.State = ClientState.NotConnected;
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x00144DFF File Offset: 0x00142FFF
		public Client(ConnectionRequest request)
		{
			this.Request = request;
			this.IPPoint = request.RemoteEndPoint;
			this.State = ClientState.NotConnected;
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x00144E2C File Offset: 0x0014302C
		public Client(NetPeer peer)
		{
			this.Peer = peer;
			this.State = ClientState.NotConnected;
			this.TokenId = Guid.NewGuid();
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x00144E58 File Offset: 0x00143058
		public void SetProjet(ProjectNet project)
		{
			this.ProjectNet = project;
			this.SubsystemPlayers = this.ProjectNet.FindSubsystem<SubsystemPlayers>();
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x00144E74 File Offset: 0x00143074
		public override bool Equals(object obj)
		{
			Client c = obj as Client;
			return c != null && c.ID == this.ID;
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x00144E9C File Offset: 0x0014309C
		public override int GetHashCode()
		{
			return this.GUID.GetHashCode();
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x00144EBD File Offset: 0x001430BD
		public static bool operator ==(Client a, Client b)
		{
			return a == b || (a != null && b != null && a.ID == b.ID);
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x00144EDB File Offset: 0x001430DB
		public static bool operator !=(Client a, Client b)
		{
			return !(a == b);
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00144EE7 File Offset: 0x001430E7
		public override string ToString()
		{
			return string.Format("Client : {{ID : {0}, GUID : {1}}}", this.ID, this.GUID);
		}
	}
}
