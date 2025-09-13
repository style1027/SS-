using System;
using System.Collections.Generic;
using Engine;

namespace Game.Server.Event
{
	// Token: 0x0200042E RID: 1070
	public static class FireEventManager
	{
		// Token: 0x060024BF RID: 9407 RVA: 0x0013F574 File Offset: 0x0013D774
		public static void AddObject(IFireEventHandle handleObject)
		{
			if (!FireEventManager.HandleList.Contains(handleObject))
			{
				FireEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x060024C0 RID: 9408 RVA: 0x0013F58E File Offset: 0x0013D78E
		public static void RemoveObject(IFireEventHandle handleObject)
		{
			if (FireEventManager.HandleList.Contains(handleObject))
			{
				FireEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024C1 RID: 9409 RVA: 0x0013F5AC File Offset: 0x0013D7AC
		public static bool Fire(Ray3 ray, ComponentMiner componentMiner)
		{
			bool flag = true;
			foreach (IFireEventHandle handler in FireEventManager.HandleList)
			{
				bool getBool = handler.Fire(ray, componentMiner);
				if (flag)
				{
					flag = getBool;
				}
			}
			return flag;
		}

		// Token: 0x060024C2 RID: 9410 RVA: 0x0013F608 File Offset: 0x0013D808
		public static bool FireTerrain(CellFace cellFace, ComponentMiner componentMiner)
		{
			bool flag = true;
			foreach (IFireEventHandle handler in FireEventManager.HandleList)
			{
				bool getBool = handler.FireTerrain(cellFace, componentMiner);
				if (flag)
				{
					flag = getBool;
				}
			}
			return flag;
		}

		// Token: 0x040018DB RID: 6363
		private static List<IFireEventHandle> HandleList = new List<IFireEventHandle>();
	}
}
