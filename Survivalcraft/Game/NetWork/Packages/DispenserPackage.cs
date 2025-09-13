using System;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000470 RID: 1136
	public class DispenserPackage : IPackage
	{
		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x001491BC File Offset: 0x001473BC
		public byte ID
		{
			get
			{
				return 35;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600271E RID: 10014 RVA: 0x001491C0 File Offset: 0x001473C0
		// (set) Token: 0x0600271F RID: 10015 RVA: 0x001491C8 File Offset: 0x001473C8
		public Client To { get; set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06002720 RID: 10016 RVA: 0x001491D1 File Offset: 0x001473D1
		// (set) Token: 0x06002721 RID: 10017 RVA: 0x001491D9 File Offset: 0x001473D9
		public Client Except { get; set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002722 RID: 10018 RVA: 0x001491E2 File Offset: 0x001473E2
		// (set) Token: 0x06002723 RID: 10019 RVA: 0x001491EA File Offset: 0x001473EA
		public Client From { get; set; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002724 RID: 10020 RVA: 0x001491F3 File Offset: 0x001473F3
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x001491F6 File Offset: 0x001473F6
		public DispenserPackage()
		{
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x001491FE File Offset: 0x001473FE
		public DispenserPackage(Point3 point, byte flag)
		{
			this.m_point = point;
			this.m_flag = flag;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x00149214 File Offset: 0x00147414
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			SubsystemTerrain sut = projectNet.FindSubsystem<SubsystemTerrain>();
			int value = sut.Terrain.GetCellValue(this.m_point.X, this.m_point.Y, this.m_point.Z);
			if (Terrain.ExtractContents(value) == 216)
			{
				int data = Terrain.ExtractData(value);
				data = DispenserBlock.SetMode(data, ((this.m_flag & 1) != 0) ? DispenserBlock.Mode.Shoot : DispenserBlock.Mode.Dispense);
				data = DispenserBlock.SetAcceptsDrops(data, (this.m_flag & 2) > 0);
				sut.ChangeCell(this.m_point.X, this.m_point.Y, this.m_point.Z, Terrain.ReplaceData(value, data), true, null);
			}
			if (isServer)
			{
				netNode.QueuePackage(this);
			}
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x001492CA File Offset: 0x001474CA
		public void ReadData(PackageStreamReader reader)
		{
			this.m_point = reader.ReadPoint3();
			this.m_flag = reader.ReadByte();
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x001492E4 File Offset: 0x001474E4
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_point);
			writer.Write(this.m_flag);
		}

		// Token: 0x04001A0C RID: 6668
		private Point3 m_point;

		// Token: 0x04001A0D RID: 6669
		private byte m_flag;
	}
}
