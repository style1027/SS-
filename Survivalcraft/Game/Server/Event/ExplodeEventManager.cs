using System;
using System.Collections.Generic;

namespace Game.Server.Event
{
	// Token: 0x02000426 RID: 1062
	public static class ExplodeEventManager
	{
		// Token: 0x060024A0 RID: 9376 RVA: 0x0013F0F4 File Offset: 0x0013D2F4
		public static void AddObject(IExplodeEventHandle handleObject)
		{
			if (!ExplodeEventManager.HandleList.Contains(handleObject))
			{
				ExplodeEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0013F10E File Offset: 0x0013D30E
		public static void RemoveObject(IExplodeEventHandle handleObject)
		{
			if (ExplodeEventManager.HandleList.Contains(handleObject))
			{
				ExplodeEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x0013F12C File Offset: 0x0013D32C
		public static void Explode(int x, int y, int z, ref float pressure, bool isIncendiary, bool noExplosionSound, PlayerData miner)
		{
			foreach (IExplodeEventHandle handler in ExplodeEventManager.HandleList)
			{
				handler.Explode(x, y, z, ref pressure, isIncendiary, noExplosionSound, miner);
			}
		}

		// Token: 0x040018D7 RID: 6359
		private static List<IExplodeEventHandle> HandleList = new List<IExplodeEventHandle>();
	}
}
