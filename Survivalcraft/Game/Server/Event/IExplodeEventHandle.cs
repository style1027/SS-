using System;

namespace Game.Server.Event
{
	// Token: 0x02000425 RID: 1061
	public interface IExplodeEventHandle
	{
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600249E RID: 9374
		byte FirstLevel { get; }

		// Token: 0x0600249F RID: 9375
		void Explode(int x, int y, int z, ref float pressure, bool isIncendiary, bool noExplosionSound, PlayerData miner);
	}
}
