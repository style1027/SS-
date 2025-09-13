using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game.NetWork;

namespace Game.Server.Event
{
	// Token: 0x02000430 RID: 1072
	public static class PasswordValidationEventManager
	{
		// Token: 0x060024C6 RID: 9414 RVA: 0x0013F670 File Offset: 0x0013D870
		public static void AddObject(IPasswordValidationEventHandle handleObject)
		{
			if (!PasswordValidationEventManager.HandleList.Contains(handleObject))
			{
				PasswordValidationEventManager.HandleList.Add(handleObject);
				PasswordValidationEventManager.HandleList = (from h in PasswordValidationEventManager.HandleList
				orderby h.FirstLevel
				select h).ToList<IPasswordValidationEventHandle>();
			}
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x0013F6C8 File Offset: 0x0013D8C8
		public static void RemoveObject(IPasswordValidationEventHandle handleObject)
		{
			if (PasswordValidationEventManager.HandleList.Contains(handleObject))
			{
				PasswordValidationEventManager.HandleList.Remove(handleObject);
			}
		}

		// Token: 0x060024C8 RID: 9416 RVA: 0x0013F6E4 File Offset: 0x0013D8E4
		public static bool ValidatePassword(string inputPassword, string serverPassword, bool useExternalPassword, string nickname, string communityAccountId, string ipAddress, NetNode netNode, Client client, out string errorMessage)
		{
			errorMessage = string.Empty;
			bool hasCustomValidation = false;
			foreach (IPasswordValidationEventHandle handler in PasswordValidationEventManager.HandleList)
			{
				try
				{
					string customError;
					bool validationResult = handler.ValidatePassword(inputPassword, serverPassword, useExternalPassword, nickname, communityAccountId, ipAddress, netNode, client, out customError);
					hasCustomValidation = true;
					if (!validationResult)
					{
						if (!string.IsNullOrEmpty(customError))
						{
							if (!string.IsNullOrEmpty(errorMessage))
							{
								errorMessage += Environment.NewLine;
							}
							errorMessage += customError;
						}
						return true;
					}
				}
				catch (Exception e)
				{
					Log.Warning("PasswordValidationEventManager.ValidatePassword: " + e.Message);
				}
			}
			return hasCustomValidation;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0013F7B4 File Offset: 0x0013D9B4
		public static int GetHandlerCount()
		{
			return PasswordValidationEventManager.HandleList.Count;
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0013F7C0 File Offset: 0x0013D9C0
		public static void ClearAllHandlers()
		{
			PasswordValidationEventManager.HandleList.Clear();
		}

		// Token: 0x040018DC RID: 6364
		private static List<IPasswordValidationEventHandle> HandleList = new List<IPasswordValidationEventHandle>();
	}
}
