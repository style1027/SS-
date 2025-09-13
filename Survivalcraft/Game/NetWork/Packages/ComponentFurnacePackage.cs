using System;
using System.Collections.Generic;
using GameEntitySystem;

namespace Game.NetWork.Packages
{
	// Token: 0x02000478 RID: 1144
	public class ComponentFurnacePackage : IPackage
	{
		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x0014BF61 File Offset: 0x0014A161
		public byte ID
		{
			get
			{
				return 24;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x0014BF65 File Offset: 0x0014A165
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x0014BF6D File Offset: 0x0014A16D
		public Client To { get; set; }

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x0014BF76 File Offset: 0x0014A176
		// (set) Token: 0x060027AE RID: 10158 RVA: 0x0014BF7E File Offset: 0x0014A17E
		public Client Except { get; set; }

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x0014BF87 File Offset: 0x0014A187
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x0014BF8F File Offset: 0x0014A18F
		public Client From { get; set; }

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060027B1 RID: 10161 RVA: 0x0014BF98 File Offset: 0x0014A198
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.ProjectLoaded;
			}
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x0014BF9B File Offset: 0x0014A19B
		public ComponentFurnacePackage()
		{
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x0014BFB0 File Offset: 0x0014A1B0
		public ComponentFurnacePackage(List<ComponentFurnace> componentFurnaces)
		{
			foreach (ComponentFurnace componentFurnace in componentFurnaces)
			{
				ComponentFurnacePackage.FurnacePackageData furnaceData = default(ComponentFurnacePackage.FurnacePackageData);
				furnaceData.entityID = componentFurnace.Entity.EntityId;
				furnaceData.fireTimeRemaining = componentFurnace.m_fireTimeRemaining;
				furnaceData.smeltingProgress = componentFurnace.m_smeltingProgress;
				furnaceData.heatLevel = componentFurnace.m_heatLevel;
				this.furnaceDataList.Add(furnaceData);
			}
		}

		// Token: 0x060027B4 RID: 10164 RVA: 0x0014C058 File Offset: 0x0014A258
		public ComponentFurnacePackage(ushort entityId, float fireTimeRemaining, float smeltingProgress, float heatLevel)
		{
			ComponentFurnacePackage.FurnacePackageData furnaceData = default(ComponentFurnacePackage.FurnacePackageData);
			furnaceData.entityID = entityId;
			furnaceData.fireTimeRemaining = fireTimeRemaining;
			furnaceData.smeltingProgress = smeltingProgress;
			furnaceData.heatLevel = heatLevel;
			this.furnaceDataList.Add(furnaceData);
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0014C0AC File Offset: 0x0014A2AC
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			using (List<ComponentFurnacePackage.FurnacePackageData>.Enumerator enumerator = this.furnaceDataList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ComponentFurnacePackage.FurnacePackageData furnaceData = enumerator.Current;
					projectNet.FindEntityById(furnaceData.entityID, delegate(Entity e)
					{
						ComponentFurnace furnace = e.FindComponent<ComponentFurnace>();
						furnace.m_smeltingProgress = furnaceData.smeltingProgress;
						furnace.m_fireTimeRemaining = furnaceData.fireTimeRemaining;
						furnace.m_heatLevel = furnaceData.heatLevel;
					});
				}
			}
		}

		// Token: 0x060027B6 RID: 10166 RVA: 0x0014C124 File Offset: 0x0014A324
		public void ReadData(PackageStreamReader reader)
		{
			int count = reader.ReadInt32();
			for (int i = 0; i < count; i++)
			{
				ComponentFurnacePackage.FurnacePackageData furnaceData = default(ComponentFurnacePackage.FurnacePackageData);
				furnaceData.entityID = reader.ReadUInt16();
				furnaceData.fireTimeRemaining = reader.ReadSingle();
				furnaceData.smeltingProgress = reader.ReadSingle();
				furnaceData.heatLevel = reader.ReadSingle();
				this.furnaceDataList.Add(furnaceData);
			}
		}

		// Token: 0x060027B7 RID: 10167 RVA: 0x0014C18C File Offset: 0x0014A38C
		public void WriteData(PackageStreamWriter writer)
		{
			writer.Write(this.furnaceDataList.Count);
			foreach (ComponentFurnacePackage.FurnacePackageData furnace in this.furnaceDataList)
			{
				writer.Write(furnace.entityID);
				writer.Write(furnace.fireTimeRemaining);
				writer.Write(furnace.smeltingProgress);
				writer.Write(furnace.heatLevel);
			}
		}

		// Token: 0x04001A51 RID: 6737
		private List<ComponentFurnacePackage.FurnacePackageData> furnaceDataList = new List<ComponentFurnacePackage.FurnacePackageData>();

		// Token: 0x02000773 RID: 1907
		private struct FurnacePackageData
		{
			// Token: 0x040024DC RID: 9436
			public float fireTimeRemaining;

			// Token: 0x040024DD RID: 9437
			public float smeltingProgress;

			// Token: 0x040024DE RID: 9438
			public float heatLevel;

			// Token: 0x040024DF RID: 9439
			public ushort entityID;
		}
	}
}
