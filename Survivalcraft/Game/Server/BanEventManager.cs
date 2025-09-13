using System;
using System.Collections.Generic;
using Engine;
using Game.NetWork;
using LiteNetLib;

namespace Game.Server
{
	// Token: 0x0200040C RID: 1036
	public static class BanEventManager
	{
		// Token: 0x06002404 RID: 9220 RVA: 0x0013D1B3 File Offset: 0x0013B3B3
		public static void AddObject(IBanEventHandle handleObject)
		{
			if (!BanEventManager.HandleList.Contains(handleObject))
			{
				BanEventManager.HandleList.Add(handleObject);
			}
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x0013D1CD File Offset: 0x0013B3CD
		public static void RemoveObject(IBanEventHandle handleObject)
		{
			if (BanEventManager.HandleList.Contains(handleObject))
			{
				BanEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x0013D1E8 File Offset: 0x0013B3E8
		public static bool IsBan(string nickname, string id, string password, string ip, NetNode netNode, Client client, out bool UseExternalPassword)
		{
			bool isBan = false;
			bool useExternalPassword = false;
			foreach (IBanEventHandle handler in BanEventManager.HandleList)
			{
				try
				{
					bool useExPaw;
					isBan |= handler.IsBan(nickname, id, password, ip, netNode, client, out useExPaw);
					if (useExPaw)
					{
						useExternalPassword = true;
					}
				}
				catch (Exception e)
				{
					Log.Warning("BanEventManager.IsBan:" + e.Message);
				}
			}
			UseExternalPassword = useExternalPassword;
			return isBan;
		}

		// Token: 0x06002407 RID: 9223 RVA: 0x0013D280 File Offset: 0x0013B480
		public static bool IsBanIp(string ip, NetNode netNode, ConnectionRequest request)
		{
			bool isBan = false;
			foreach (IBanEventHandle handler in BanEventManager.HandleList)
			{
				try
				{
					isBan |= handler.IsBanIp(ip, netNode, request);
				}
				catch (Exception e)
				{
					Log.Warning("BanEventManager.IsBanIp:" + e.Message);
				}
			}
			return isBan;
		}

		// Token: 0x040018C3 RID: 6339
		private static List<IBanEventHandle> HandleList = new List<IBanEventHandle>();
	}
}
