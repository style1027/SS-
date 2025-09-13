using System;

namespace Game.Server.Plugins
{
	// Token: 0x02000414 RID: 1044
	public class ServerEssentialPlugin : ServerPlugin
	{
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x0013E5DE File Offset: 0x0013C7DE
		public override int Version
		{
			get
			{
				return 10000;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x0013E5E5 File Offset: 0x0013C7E5
		public override string Name
		{
			get
			{
				return "服务器基础插件包";
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x0013E5EC File Offset: 0x0013C7EC
		public override void Initialize()
		{
			AuthLevelManager.Initialize();
			CmdManager.Initialize();
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x0013E5F8 File Offset: 0x0013C7F8
		public override void Save()
		{
			AuthLevelManager.SaveLevelConfig();
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x0013E5FF File Offset: 0x0013C7FF
		public override void Load()
		{
		}
	}
}
