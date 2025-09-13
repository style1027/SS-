using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;

namespace Game.Server.Event
{
	// Token: 0x0200042C RID: 1068
	public static class MessageEventManager
	{
		// Token: 0x060024B7 RID: 9399 RVA: 0x0013F424 File Offset: 0x0013D624
		public static void AddObject(IMessageEventHandle handleObject)
		{
			if (!MessageEventManager.HandleList.Contains(handleObject))
			{
				MessageEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x0013F43E File Offset: 0x0013D63E
		public static void RemoveObject(IMessageEventHandle handleObject)
		{
			if (MessageEventManager.HandleList.Contains(handleObject))
			{
				MessageEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x0013F45C File Offset: 0x0013D65C
		public static void ReceiveMessage(string playerName, NetNode netNode, Client From, string message, byte messageType, out bool External)
		{
			bool flag = false;
			foreach (IMessageEventHandle handler in MessageEventManager.HandleList)
			{
				try
				{
					bool External2;
					handler.ReceiveMessage(playerName, netNode, From, message, messageType, out External2);
					flag = (flag || External2);
				}
				catch (Exception e)
				{
					Log.Warning("MessageEventManager.ReceiveMessage:" + e.Message);
				}
			}
			External = flag;
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x0013F4E8 File Offset: 0x0013D6E8
		public static bool EditSignMessage(Point3 point, ComponentPlayer componentPlayer)
		{
			bool pass = true;
			foreach (IMessageEventHandle handler in MessageEventManager.HandleList)
			{
				try
				{
					pass &= handler.EditSignMessage(point, componentPlayer);
				}
				catch (Exception e)
				{
					Log.Warning("MessageEventManager.EditSignMessage:" + e.Message);
				}
			}
			return pass;
		}

		// Token: 0x040018DA RID: 6362
		private static List<IMessageEventHandle> HandleList = new List<IMessageEventHandle>();
	}
}
