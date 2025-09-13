using System;
using Game.Server.Event;

namespace Game.Server.Plugins
{
	// Token: 0x02000412 RID: 1042
	public class LimitPlugin : ServerPlugin, IExplodeEventHandle
	{
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600242F RID: 9263 RVA: 0x0013DFFE File Offset: 0x0013C1FE
		public override int Version
		{
			get
			{
				return 10100;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x0013E005 File Offset: 0x0013C205
		public override string Name
		{
			get
			{
				return "限制插件";
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x0013E00C File Offset: 0x0013C20C
		public byte FirstLevel
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0013E00F File Offset: 0x0013C20F
		public void Explode(int x, int y, int z, ref float pressure, bool isIncendiary, bool noExplosionSound, PlayerData miner)
		{
			if (LimitCore.DataDictionary.LimitExplode)
			{
				pressure = 0f;
			}
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x0013E025 File Offset: 0x0013C225
		public override void Initialize()
		{
			LimitCore.Initialize();
			CmdManager.AddProcessCmdObject(new CmdLimit());
			ExplodeEventManager.AddObject(this);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x0013E03C File Offset: 0x0013C23C
		public override void Load()
		{
			LimitCore.Load();
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x0013E043 File Offset: 0x0013C243
		public override void Save()
		{
			LimitCore.SaveConfig();
		}
	}
}
