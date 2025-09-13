using System;
using System.Collections.Generic;
using System.Reflection;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server.EssentialCmd;

namespace Game.Server
{
	// Token: 0x0200040D RID: 1037
	public static class CmdManager
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x0013D30C File Offset: 0x0013B50C
		public static void Initialize()
		{
			CmdManager.ProcessCmdList.Add(new CmdHelp());
			CmdManager.ProcessCmdList.Add(new CmdAuth());
			CmdManager.ProcessCmdList.Add(new CmdClear());
			CmdManager.ProcessCmdList.Add(new CmdBan());
			CmdManager.ProcessCmdList.Add(new CmdKick());
			CmdManager.ProcessCmdList.Add(new CmdKill());
			CmdManager.ProcessCmdList.Add(new CmdPlayer());
			CmdManager.ProcessCmdList.Add(new CmdTp());
			CmdManager.ProcessCmdList.Add(new CmdTime());
			CmdManager.ProcessCmdList.Add(new CmdItem());
			CmdManager.ProcessCmdList.Add(new CmdTest());
		}

		// Token: 0x0600240A RID: 9226 RVA: 0x0013D3BE File Offset: 0x0013B5BE
		public static void AddProcessCmdObject(AbstractProcessCmd processCmdObj)
		{
			if (!CmdManager.ProcessCmdList.Contains(processCmdObj))
			{
				CmdManager.ProcessCmdList.Add(processCmdObj);
			}
		}

		// Token: 0x0600240B RID: 9227 RVA: 0x0013D3D8 File Offset: 0x0013B5D8
		public static bool ContainsProcessCmdObject(AbstractProcessCmd processCmdObj)
		{
			return CmdManager.ProcessCmdList.Contains(processCmdObj);
		}

		// Token: 0x0600240C RID: 9228 RVA: 0x0013D3E5 File Offset: 0x0013B5E5
		public static void RemoveProcessCmdObject(AbstractProcessCmd processCmdObj)
		{
			if (CmdManager.ProcessCmdList.Contains(processCmdObj))
			{
				CmdManager.ProcessCmdList.Remove(processCmdObj);
			}
		}

		// Token: 0x0600240D RID: 9229 RVA: 0x0013D400 File Offset: 0x0013B600
		public static ReadOnlyList<AbstractProcessCmd> GetProcessCmdList()
		{
			return new ReadOnlyList<AbstractProcessCmd>(CmdManager.ProcessCmdList);
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x0013D40C File Offset: 0x0013B60C
		public static bool HandleMessage(string username, NetNode netNode, Client client, string message, bool isTerminal = false)
		{
			if (GameManager.Project == null)
			{
				return false;
			}
			bool isNeedCommunityLogin = GameManager.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.IsNeedCommunityLogin;
			if (netNode == null)
			{
				netNode = CommonLib.Net;
			}
			if (message[0] == '/')
			{
				message = message.Substring(1);
				string[] messageDatas = message.Split(new char[]
				{
					' '
				});
				bool isProcess = false;
				if (messageDatas.Length != 0)
				{
					foreach (AbstractProcessCmd processCmdObj in CmdManager.ProcessCmdList)
					{
						if (processCmdObj.Cmd == messageDatas[0])
						{
							isProcess = true;
							if (isTerminal)
							{
								processCmdObj.Process(username, netNode, client, messageDatas, true);
							}
							else if (AuthLevelManager.GetUserLevel(client) >= processCmdObj.AuthLevel)
							{
								processCmdObj.Process(username, netNode, client, messageDatas, false);
							}
							else
							{
								netNode.QueuePackage(new MessagePackage(null, "你没有权限使用该命令", 0, null)
								{
									To = client
								});
							}
						}
					}
				}
				if (!isProcess && !isTerminal)
				{
					netNode.QueuePackage(new MessagePackage(null, "命令不存在", 0, null)
					{
						To = client
					});
				}
				return true;
			}
			return false;
		}

		// Token: 0x040018C4 RID: 6340
		private static List<AbstractProcessCmd> ProcessCmdList = new List<AbstractProcessCmd>();

		// Token: 0x040018C5 RID: 6341
		public static Dictionary<string, Assembly> Dlls = new Dictionary<string, Assembly>();
	}
}
