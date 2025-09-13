using System;

namespace Game.NetWork.Packages
{
	// Token: 0x02000496 RID: 1174
	public class TerritoriyPackage : IPackage
	{
		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06002957 RID: 10583 RVA: 0x00152C9C File Offset: 0x00150E9C
		public byte ID
		{
			get
			{
				return 29;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06002958 RID: 10584 RVA: 0x00152CA0 File Offset: 0x00150EA0
		// (set) Token: 0x06002959 RID: 10585 RVA: 0x00152CA8 File Offset: 0x00150EA8
		public Client To { get; set; }

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600295A RID: 10586 RVA: 0x00152CB1 File Offset: 0x00150EB1
		// (set) Token: 0x0600295B RID: 10587 RVA: 0x00152CB9 File Offset: 0x00150EB9
		public Client Except { get; set; }

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600295C RID: 10588 RVA: 0x00152CC2 File Offset: 0x00150EC2
		// (set) Token: 0x0600295D RID: 10589 RVA: 0x00152CCA File Offset: 0x00150ECA
		public Client From { get; set; }

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x0600295E RID: 10590 RVA: 0x00152CD3 File Offset: 0x00150ED3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x00152CD6 File Offset: 0x00150ED6
		public TerritoriyPackage()
		{
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x00152CE0 File Offset: 0x00150EE0
		public TerritoriyPackage(Territoriy territoriy)
		{
			this.m_guid = territoriy.OwnerGuid;
			this.m_allowBehavior = territoriy.AllowBlockBehavior;
			this.m_allowDig = territoriy.AllowDig;
			this.m_allowPlace = territoriy.AllowPlace;
			this.m_applyToFirend = territoriy.ApplyToFirend;
			this.m_isVisible = territoriy.IsVisible;
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x00152D3C File Offset: 0x00150F3C
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_guid);
			byte flag = 0;
			if (this.m_allowBehavior)
			{
				flag |= 1;
			}
			if (this.m_allowDig)
			{
				flag |= 2;
			}
			if (this.m_allowPlace)
			{
				flag |= 4;
			}
			if (this.m_applyToFirend)
			{
				flag |= 8;
			}
			if (this.m_isVisible)
			{
				flag |= 16;
			}
			writer.Write(flag);
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x00152DA0 File Offset: 0x00150FA0
		public void ReadData(PackageStreamReader reader)
		{
			this.m_guid = reader.ReadGuid();
			byte flag = reader.ReadByte();
			if ((flag & 1) == 1)
			{
				this.m_allowBehavior = true;
			}
			if ((flag >> 1 & 1) == 1)
			{
				this.m_allowDig = true;
			}
			if ((flag >> 2 & 1) == 1)
			{
				this.m_allowPlace = true;
			}
			if ((flag >> 3 & 1) == 1)
			{
				this.m_applyToFirend = true;
			}
			if ((flag >> 4 & 1) == 1)
			{
				this.m_isVisible = true;
			}
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x00152E0C File Offset: 0x0015100C
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.Territories.TryGetValue(this.m_guid, out territoriy))
			{
				territoriy.AllowDig = this.m_allowDig;
				territoriy.AllowPlace = this.m_allowPlace;
				territoriy.ApplyToFirend = this.m_applyToFirend;
				territoriy.IsVisible = this.m_isVisible;
				if (isServer)
				{
					this.Except = this.From;
					netNode.QueuePackage(this);
				}
			}
		}

		// Token: 0x04001B70 RID: 7024
		public Guid m_guid;

		// Token: 0x04001B71 RID: 7025
		public bool m_allowPlace;

		// Token: 0x04001B72 RID: 7026
		public bool m_allowDig;

		// Token: 0x04001B73 RID: 7027
		public bool m_applyToFirend;

		// Token: 0x04001B74 RID: 7028
		public bool m_allowBehavior;

		// Token: 0x04001B75 RID: 7029
		public bool m_isVisible;
	}
}
