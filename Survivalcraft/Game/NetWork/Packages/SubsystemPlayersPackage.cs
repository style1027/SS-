using System;
using System.Collections.Generic;

namespace Game.NetWork.Packages
{
	// Token: 0x02000485 RID: 1157
	public class SubsystemPlayersPackage : IPackage
	{
		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x0600286A RID: 10346 RVA: 0x0014DDC9 File Offset: 0x0014BFC9
		public byte ID
		{
			get
			{
				return 12;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600286B RID: 10347 RVA: 0x0014DDCD File Offset: 0x0014BFCD
		// (set) Token: 0x0600286C RID: 10348 RVA: 0x0014DDD5 File Offset: 0x0014BFD5
		public Client To { get; set; }

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600286D RID: 10349 RVA: 0x0014DDDE File Offset: 0x0014BFDE
		// (set) Token: 0x0600286E RID: 10350 RVA: 0x0014DDE6 File Offset: 0x0014BFE6
		public Client Except { get; set; }

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600286F RID: 10351 RVA: 0x0014DDEF File Offset: 0x0014BFEF
		// (set) Token: 0x06002870 RID: 10352 RVA: 0x0014DDF7 File Offset: 0x0014BFF7
		public Client From { get; set; }

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0014DE00 File Offset: 0x0014C000
		public ClientState MinNeedState
		{
			get
			{
				return ClientState.Playing;
			}
		}

		// Token: 0x06002872 RID: 10354 RVA: 0x0014DE04 File Offset: 0x0014C004
		public void AddPackage(ComponentPlayerPackage componentPlayerPackage)
		{
			List<ComponentPlayerPackage> obj = this.componentPlayerPackageList;
			lock (obj)
			{
				this.componentPlayerPackageList.Add(componentPlayerPackage);
			}
		}

		// Token: 0x06002873 RID: 10355 RVA: 0x0014DE4C File Offset: 0x0014C04C
		public void ReadData(PackageStreamReader reader)
		{
			this.componentPlayerPackageList.Clear();
			int count = reader.ReadInt32();
			for (int index = 0; index < count; index++)
			{
				ComponentPlayerPackage componentPlayerPackage = new ComponentPlayerPackage();
				componentPlayerPackage.ReadData(reader);
				componentPlayerPackage.NeedHandleMainPlayer = false;
				this.componentPlayerPackageList.Add(componentPlayerPackage);
			}
		}

		// Token: 0x06002874 RID: 10356 RVA: 0x0014DE98 File Offset: 0x0014C098
		public void WriteData(PackageStreamWriter writer)
		{
			List<ComponentPlayerPackage> obj = this.componentPlayerPackageList;
			lock (obj)
			{
				writer.Write(this.componentPlayerPackageList.Count);
				foreach (ComponentPlayerPackage package in this.componentPlayerPackageList)
				{
					package.WriteData(writer);
				}
			}
		}

		// Token: 0x06002875 RID: 10357 RVA: 0x0014DF24 File Offset: 0x0014C124
		public void Handle(ProjectNet projectNet, NetNode netNode, bool isServer)
		{
			foreach (ComponentPlayerPackage package in this.componentPlayerPackageList)
			{
				package.Handle(projectNet, netNode, isServer);
			}
		}

		// Token: 0x04001ABA RID: 6842
		public List<ComponentPlayerPackage> componentPlayerPackageList = new List<ComponentPlayerPackage>();
	}
}
