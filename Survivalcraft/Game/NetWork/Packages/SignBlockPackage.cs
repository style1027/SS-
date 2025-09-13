using System;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000483 RID: 1155
	public class SignBlockPackage : IPackage
	{
		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002850 RID: 10320 RVA: 0x0014D9E8 File Offset: 0x0014BBE8
		public byte ID
		{
			get
			{
				return 34;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x0014D9EC File Offset: 0x0014BBEC
		// (set) Token: 0x06002852 RID: 10322 RVA: 0x0014D9F4 File Offset: 0x0014BBF4
		public Client To { get; set; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06002853 RID: 10323 RVA: 0x0014D9FD File Offset: 0x0014BBFD
		// (set) Token: 0x06002854 RID: 10324 RVA: 0x0014DA05 File Offset: 0x0014BC05
		public Client Except { get; set; }

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06002855 RID: 10325 RVA: 0x0014DA0E File Offset: 0x0014BC0E
		// (set) Token: 0x06002856 RID: 10326 RVA: 0x0014DA16 File Offset: 0x0014BC16
		public Client From { get; set; }

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06002857 RID: 10327 RVA: 0x0014DA1F File Offset: 0x0014BC1F
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x0014DA22 File Offset: 0x0014BC22
		public SignBlockPackage()
		{
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x0014DA2A File Offset: 0x0014BC2A
		public SignBlockPackage(Point3 point, string[] lines, Color[] colors, string url)
		{
			this.m_point = point;
			this.m_signData = new SignData();
			this.m_signData.Lines = lines;
			this.m_signData.Colors = colors;
			this.m_signData.Url = url;
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x0014DA69 File Offset: 0x0014BC69
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			projectNet.FindSubsystem<SubsystemSignBlockBehavior>().SetSignData(this.m_point, this.m_signData.Lines, this.m_signData.Colors, this.m_signData.Url);
			if (isServer)
			{
				netNode.QueuePackage(this);
			}
		}

		// Token: 0x0600285B RID: 10331 RVA: 0x0014DAA8 File Offset: 0x0014BCA8
		public void ReadData(PackageStreamReader reader)
		{
			this.m_point = reader.ReadPoint3();
			this.m_signData = new SignData();
			this.m_signData.Url = reader.ReadString();
			this.m_signData.Colors = new Color[(int)reader.ReadByte()];
			byte i = 0;
			while ((int)i < this.m_signData.Colors.Length)
			{
				this.m_signData.Colors[(int)i] = reader.ReadColor();
				i += 1;
			}
			this.m_signData.Lines = new string[(int)reader.ReadByte()];
			byte j = 0;
			while ((int)j < this.m_signData.Colors.Length)
			{
				this.m_signData.Lines[(int)j] = reader.ReadString();
				j += 1;
			}
		}

		// Token: 0x0600285C RID: 10332 RVA: 0x0014DB68 File Offset: 0x0014BD68
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.m_point);
			writer.Write(this.m_signData.Url);
			writer.Write((byte)this.m_signData.Colors.Length);
			foreach (Color i in this.m_signData.Colors)
			{
				writer.Write(i);
			}
			writer.Write((byte)this.m_signData.Lines.Length);
			foreach (string j in this.m_signData.Lines)
			{
				writer.Write(j);
			}
		}

		// Token: 0x04001AB0 RID: 6832
		public Point3 m_point;

		// Token: 0x04001AB1 RID: 6833
		public SignData m_signData;
	}
}
