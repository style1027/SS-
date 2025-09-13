using System;
using System.Collections.Generic;
using Engine;

namespace Game.NetWork.Packages
{
	// Token: 0x02000484 RID: 1156
	public class SubsystemElectricityPackage : IPackage
	{
		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x0600285D RID: 10333 RVA: 0x0014DC0F File Offset: 0x0014BE0F
		public byte ID
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x0600285E RID: 10334 RVA: 0x0014DC13 File Offset: 0x0014BE13
		// (set) Token: 0x0600285F RID: 10335 RVA: 0x0014DC1B File Offset: 0x0014BE1B
		public Client To { get; set; }

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06002860 RID: 10336 RVA: 0x0014DC24 File Offset: 0x0014BE24
		// (set) Token: 0x06002861 RID: 10337 RVA: 0x0014DC2C File Offset: 0x0014BE2C
		public Client Except { get; set; }

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x0014DC35 File Offset: 0x0014BE35
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x0014DC3D File Offset: 0x0014BE3D
		public Client From { get; set; }

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x0014DC46 File Offset: 0x0014BE46
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x0014DC49 File Offset: 0x0014BE49
		public SubsystemElectricityPackage()
		{
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x0014DC5C File Offset: 0x0014BE5C
		public SubsystemElectricityPackage(List<SubsystemElectricity.NetSimulate> netSimulates)
		{
			this.NetSimulates.AddRange(netSimulates);
		}

		// Token: 0x06002867 RID: 10343 RVA: 0x0014DC7C File Offset: 0x0014BE7C
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write((byte)this.NetSimulates.Count);
			for (int p = 0; p < this.NetSimulates.Count; p++)
			{
				SubsystemElectricity.NetSimulate NetSimulate = this.NetSimulates[p];
				writer.Write(NetSimulate.StartStep);
				writer.Write((ushort)NetSimulate.SaveData.Count);
				foreach (KeyValuePair<Point3, float> item in NetSimulate.SaveData)
				{
					writer.WriteBlockPoint(item.Key);
					writer.Write(item.Value);
				}
			}
		}

		// Token: 0x06002868 RID: 10344 RVA: 0x0014DD38 File Offset: 0x0014BF38
		public void ReadData(PackageStreamReader reader)
		{
			byte count = reader.ReadByte();
			for (byte i = 0; i < count; i += 1)
			{
				SubsystemElectricity.NetSimulate netSimulate = new SubsystemElectricity.NetSimulate();
				netSimulate.StartStep = reader.ReadInt32();
				ushort m_electricsCount = reader.ReadUInt16();
				for (int p = 0; p < (int)m_electricsCount; p++)
				{
					netSimulate.SaveData.Add(reader.ReadBlockPoint(), reader.ReadSingle());
				}
				this.NetSimulates.Add(netSimulate);
			}
		}

		// Token: 0x06002869 RID: 10345 RVA: 0x0014DDA5 File Offset: 0x0014BFA5
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			this.m_subsystem = projectNet.FindSubsystem<SubsystemElectricity>();
			this.m_subsystem.list.AddRange(this.NetSimulates);
		}

		// Token: 0x04001AB5 RID: 6837
		public SubsystemElectricity m_subsystem;

		// Token: 0x04001AB6 RID: 6838
		public List<SubsystemElectricity.NetSimulate> NetSimulates = new List<SubsystemElectricity.NetSimulate>();
	}
}
