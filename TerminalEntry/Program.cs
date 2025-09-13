using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Engine;
using Game;
using Game.NetWork;
using Game.NetWork.Packages;
using Game.Server;
using LiteNetLib;
using SimpleJson;

namespace TerminalEntry
{
	// Token: 0x02000003 RID: 3
	internal class Program
	{
		// Token: 0x06000006 RID: 6
		[DllImport("kernel32.dll")]
		private static extern bool SetConsoleCtrlHandler(Program.ControlCtrlDelegate HandlerRoutine, bool Add);

		// Token: 0x06000007 RID: 7 RVA: 0x00002630 File Offset: 0x00000830
		public static bool IsWindows()
		{
			string os = Environment.OSVersion.Platform.ToString();
			return os.ToLower().Contains("win");
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002096 File Offset: 0x00000296
		public static bool HandlerRoutine(int CtrlType)
		{
			Program.ProcessExit();
			return false;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000266C File Offset: 0x0000086C
		private static void Main(string[] args)
		{
			ScriptGenerator.GenerateScripts();
			if (Program.IsWindows())
			{
				Program.SetConsoleCtrlHandler(Program.cancelHandler, true);
			}
			else
			{
				Console.CancelKeyPress += delegate(object a, ConsoleCancelEventArgs b)
				{
					Program.ProcessExit();
				};
			}
			Program.CheckLogin();
			int port = Program.ReadConfigPort("config.xml");
			Program.StartCommandListener(port);
			Console.WriteLine(string.Format("终端输入已开始。在端口 {0} 上监听远程命令。", port));
			ScreensManager.OnEnterScreen += Program.OnEnterScreen;
			Window.Frame += Program.Initialize;
			foreach (string c in args)
			{
				Program.param.Add(c);
			}
			Program.Main(null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000209E File Offset: 0x0000029E
		private static bool ValidatePassword(string clientPassword)
		{
			return clientPassword == Program.configPassword;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000272C File Offset: 0x0000092C
		private static int ReadConfigPort(string configFilePath)
		{
			if (!File.Exists(configFilePath))
			{
				Program.CreateDefaultConfigFile(configFilePath);
			}
			int result;
			try
			{
				XmlDocument xmlDoc = new XmlDocument();
				xmlDoc.Load(configFilePath);
				XmlNode commandPortNode = xmlDoc.SelectSingleNode("/Config/CommandPort");
				XmlNode passwordNode = xmlDoc.SelectSingleNode("/Config/Password");
				if (commandPortNode != null)
				{
					int port = int.Parse(commandPortNode.InnerText);
					if (port < 1 || port > 65535)
					{
						Console.WriteLine("配置文件中的端口号无效，使用默认端口 5612。");
						port = 5612;
					}
					if (passwordNode != null)
					{
						Program.configPassword = passwordNode.InnerText;
					}
					else
					{
						Console.WriteLine("配置文件中未找到 Password 节点，使用默认密码 1314。");
					}
					result = port;
				}
				else
				{
					Console.WriteLine("配置文件中未找到 CommandPort 节点，使用默认端口 5612。");
					result = 5612;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("解析配置文件时出错：" + ex.Message + "，使用默认端口 5612 和默认密码 1314。");
				result = 5612;
			}
			return result;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002804 File Offset: 0x00000A04
		private static void CreateDefaultConfigFile(string configFilePath)
		{
			Console.WriteLine("配置文件 " + configFilePath + " 未找到，正在创建默认配置文件...");
			XmlDocument xmlDoc = new XmlDocument();
			XmlDeclaration declaration = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
			xmlDoc.AppendChild(declaration);
			XmlElement configElement = xmlDoc.CreateElement("Config");
			xmlDoc.AppendChild(configElement);
			XmlElement commandPortElement = xmlDoc.CreateElement("CommandPort");
			commandPortElement.InnerText = "5612";
			configElement.AppendChild(commandPortElement);
			XmlElement passwordElement = xmlDoc.CreateElement("Password");
			passwordElement.InnerText = "1314";
			configElement.AppendChild(passwordElement);
			xmlDoc.Save(configFilePath);
			Console.WriteLine("默认配置文件已创建，端口号设置为 5612，密码设置为 1314。");
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000028AC File Offset: 0x00000AAC
		private static void StartCommandListener(int port)
		{
			Program.commandListener = new TcpListener(IPAddress.Any, port);
			Program.commandListener.Start();
			string localIP = Program.GetLocalIPAddress();
			Console.WriteLine(string.Format("命令监听服务已启动，IP: {0}, 端口：{1}", localIP, port));
			Task.Run(delegate()
			{
				Program.<>c.<<StartCommandListener>b__16_0>d <<StartCommandListener>b__16_0>d;
				<<StartCommandListener>b__16_0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<StartCommandListener>b__16_0>d.<>1__state = -1;
				<<StartCommandListener>b__16_0>d.<>t__builder.Start<Program.<>c.<<StartCommandListener>b__16_0>d>(ref <<StartCommandListener>b__16_0>d);
				return <<StartCommandListener>b__16_0>d.<>t__builder.Task;
			});
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002914 File Offset: 0x00000B14
		private static string GetLocalIPAddress()
		{
			string result;
			try
			{
				IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
				foreach (IPAddress ip in host.AddressList)
				{
					if (ip.AddressFamily == AddressFamily.InterNetwork)
					{
						return ip.ToString();
					}
				}
				throw new Exception("没有找到有效的 IPv4 地址");
			}
			catch (Exception ex)
			{
				Console.WriteLine("获取本地 IP 地址时出错：" + ex.Message);
				result = "127.0.0.1";
			}
			return result;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002998 File Offset: 0x00000B98
		private static void HandleClient(TcpClient client)
		{
			try
			{
				using (NetworkStream stream = client.GetStream())
				{
					using (StreamReader reader = new StreamReader(stream))
					{
						using (StreamWriter writer = new StreamWriter(stream))
						{
							writer.AutoFlush = true;
							string message = reader.ReadLine();
							if (message != null)
							{
								string password = null;
								string command = null;
								int passwordIndex = message.IndexOf("password ");
								if (passwordIndex >= 0)
								{
									int passwordStart = passwordIndex + 9;
									int commandIndex = message.IndexOf(" command ", passwordStart);
									if (commandIndex > passwordStart)
									{
										password = message.Substring(passwordStart, commandIndex - passwordStart);
										command = message.Substring(commandIndex + 9);
									}
									else
									{
										password = message.Substring(passwordStart);
									}
								}
								else
								{
									int commandIndex2 = message.IndexOf("command ");
									if (commandIndex2 >= 0)
									{
										command = message.Substring(commandIndex2 + 8);
									}
									else
									{
										command = message;
									}
								}
								if (!string.IsNullOrEmpty(password))
								{
									if (Program.ValidatePassword(password))
									{
										Console.WriteLine("密码验证通过，处理命令...");
										if (!string.IsNullOrEmpty(command))
										{
											Program.ProcessLine(command);
											writer.WriteLine("密码正确。命令已执行。");
										}
										else
										{
											writer.WriteLine("密码正确，但未提供命令。");
										}
									}
									else
									{
										Console.WriteLine("密码验证失败，拒绝命令！");
										writer.WriteLine("密码错误，请重新输入。");
									}
								}
								else if (string.IsNullOrEmpty(Program.configPassword))
								{
									Console.WriteLine("未设置密码，允许执行命令...");
									if (!string.IsNullOrEmpty(command))
									{
										Program.ProcessLine(command);
										writer.WriteLine("命令已执行（未设置密码）。");
									}
									else
									{
										writer.WriteLine("未提供命令。");
									}
								}
								else
								{
									Console.WriteLine("已设置密码，拒绝无密码命令！");
									writer.WriteLine("服务器已设置密码，拒绝无密码命令。");
								}
							}
						}
					}
				}
			}
			finally
			{
				if (client != null)
				{
					((IDisposable)client).Dispose();
				}
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000020AB File Offset: 0x000002AB
		private static void ProcessExit()
		{
			Console.WriteLine("stopping server...");
			if (ScreensManager.CurrentScreen != null)
			{
				ScreensManager.CurrentScreen.Leave();
			}
			Window.Close();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002BA4 File Offset: 0x00000DA4
		private static void Initialize()
		{
			if (Time.FrameIndex == 0)
			{
				Program.term = new TerminalLogSink(new Action<string>(Program.ProcessLine), new Action(Program.ProcessExit));
				Log.AddLogSink(Program.term);
				Window.Frame -= Program.Initialize;
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002BF8 File Offset: 0x00000DF8
		private static void OnEnterScreen()
		{
			Console.Clear();
			Program.term.DropTask(Program.last_ls);
			if (ScreensManager.CurrentScreen is NetPlayScreen)
			{
				Console.WriteLine("无法连接到服务器。");
				Window.Close();
				return;
			}
			Program.last_ls = Program.term.TriggerCmd("ls", 20);
			PlayScreen playScreen = ScreensManager.CurrentScreen as PlayScreen;
			if (playScreen != null)
			{
				string autorunFilePath = "AutorunWorldDirectory.txt";
				if (!File.Exists(autorunFilePath))
				{
					File.Create(autorunFilePath).Dispose();
				}
				string worldPath = File.ReadAllText(autorunFilePath).Trim();
				if (!string.IsNullOrWhiteSpace(worldPath))
				{
					if (worldPath.StartsWith("app:/"))
					{
						WorldInfo worldInfo = WorldsManager.GetWorldInfo(worldPath);
						if (worldInfo != null)
						{
							playScreen.Play(worldInfo);
						}
						else
						{
							Log.Information("无效的存档路径: " + worldPath);
						}
					}
					else
					{
						Log.Information("无效的存档路径: " + worldPath);
					}
				}
				if ((string.IsNullOrWhiteSpace(worldPath) || !worldPath.StartsWith("app:/") || WorldsManager.GetWorldInfo(worldPath) == null) && Program.param.Count > 0)
				{
					foreach (string item in Program.param)
					{
						string[] arr = item.Split(new char[]
						{
							'='
						});
						int position;
						if (arr.Length == 2 && arr[0] == "world" && int.TryParse(arr[1], out position) && position > 0)
						{
							position--;
							WorldsManager.UpdateWorldsList();
							if (position < WorldsManager.WorldInfos.Count)
							{
								playScreen.Play(WorldsManager.WorldInfos[position]);
							}
							else
							{
								Log.Information("不存在的存档坐标: " + position.ToString());
							}
						}
					}
					Program.param.Clear();
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public static void ProcessHelp()
		{
			Console.WriteLine("=========================================================");
			Console.WriteLine("=====================SC服务器指令列表====================");
			Console.WriteLine("=========================================================");
			Console.WriteLine("[help]                                           查看帮助");
			Console.WriteLine("[ls]                                     显示当前界面选项");
			Console.WriteLine("[click 0]                             点击界面序号0的选项");
			Console.WriteLine("[text 0 1234]                   输入1234到界面序号0的选项");
			Console.WriteLine("[back]                                       执行界面返回");
			Console.WriteLine("[pws]                                    查看当前屏幕名称");
			Console.WriteLine("[stop]                                   关闭服务器并退出");
			Console.WriteLine("[say 1234]                             发送1234到全服消息");
			Console.WriteLine("[pl]                                     显示在线玩家列表");
			Console.WriteLine("[cl]                                   显示在线客户端列表");
			Console.WriteLine("[rpl 0]                                   踢出序号0的玩家");
			Console.WriteLine("[cpl]                                      清空服务器玩家");
			Console.WriteLine("[bpl]                                  显示黑名单玩家列表");
			Console.WriteLine("[abp 0]                           将序号0的玩家移至黑名单");
			Console.WriteLine("[cbp 0]                           将序号0的玩家移出黑名单");
			Console.WriteLine("[anmp 0]                                将序号0的玩家禁言");
			Console.WriteLine("[rnmp 0]                            将序号0的玩家解除禁言");
			Console.WriteLine("[amg 0]                           将序号0的玩家设为管理员");
			Console.WriteLine("[rmg 0]                           将序号0的玩家取消管理员");
			Console.WriteLine("[paw 1234]                                   设置进服密码");
			Console.WriteLine("[backup]                                         备份存档");
			Console.WriteLine("[save]                                           保存存档");
			Console.WriteLine("[exit]                                           退出存档");
			Console.WriteLine("[logout]                                         登出账号");
			Console.WriteLine("[clr]                                  释放服务器无用内存");
			Console.WriteLine("[clr_login]                        清除本地化账号登录缓存");
			Console.WriteLine("[close 9 例行维护]   9s后关闭服务器并全服弹窗通知例行维护");
			Console.WriteLine("=========================================================");
			Console.WriteLine("=====================启动参数============================");
			Console.WriteLine("=========================================================");
			Console.WriteLine("[world=1]                   快速启动存档列表中第1个的存档");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002F38 File Offset: 0x00001138
		private static void ProcessClick(Program.Command cmd)
		{
			for (int i = 0; i < Program.interactives.Count; i++)
			{
				Console.WriteLine(string.Format("[{0}] {1}", i, Program.FindAllText(Program.interactives[i])));
			}
			int first;
			if (cmd.ReadArg(out first))
			{
				if (first < 0 || first >= Program.interactives.Count)
				{
					Console.WriteLine("cannot find widget with index: " + first.ToString());
					return;
				}
				Widget widget = Program.interactives[first];
				ListPanelWidget listPanel = widget.ParentWidget as ListPanelWidget;
				if (listPanel != null)
				{
					int targetIndex = listPanel.m_widgetsByIndex.FirstOrDefault((KeyValuePair<int, Widget> kvp) => kvp.Value == widget).Key;
					if (targetIndex >= 0)
					{
						listPanel.ScrollPosition = (float)targetIndex * listPanel.ItemSize;
						listPanel.CreateListWidgets(listPanel.ActualSize.Y);
					}
				}
				if (widget.IsVisible)
				{
					Program.term.QueueEvent(() => Program.Click(widget));
					Console.WriteLine("success");
					Program.last_ls = Program.term.TriggerCmd("ls", 6);
					return;
				}
				Console.WriteLine("Widget is not visible and cannot be clicked.");
				Console.WriteLine("fail");
				Program.last_ls = Program.term.TriggerCmd("ls", 6);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003094 File Offset: 0x00001294
		private static void ProcessTouch(Program.Command cmd)
		{
			int first;
			if (cmd.ReadArg(out first))
			{
				if (first < 0 || first >= Program.interactives.Count)
				{
					Console.WriteLine("cannot find widget with index: " + first.ToString());
					return;
				}
				Widget widget = Program.interactives[first];
				Console.WriteLine(widget.ActualSize);
				Console.WriteLine(widget.GlobalTransform.Translation);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003108 File Offset: 0x00001308
		private static void ProcessText(Program.Command cmd)
		{
			string[] args = new string[2];
			if (cmd.ReadArgs(args, true))
			{
				int i;
				Widget widget;
				if (int.TryParse(args[0], out i))
				{
					if (i < 0 || i >= Program.interactives.Count)
					{
						Console.WriteLine("cannot find widget with index: " + i.ToString());
						return;
					}
					widget = Program.interactives[i];
				}
				else
				{
					widget = Program.FindContainerInFocus().Children.Find<Widget>(args[0], false);
					if (widget == null)
					{
						Console.WriteLine("cannot find text box with name: " + args[0]);
						return;
					}
				}
				if (widget is TextBoxWidget)
				{
					(widget as TextBoxWidget).Text = args[1];
					return;
				}
				Console.WriteLine("failed");
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000031B8 File Offset: 0x000013B8
		private static void ProcessClose(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				string[] args = new string[2];
				if (cmd.ReadArgs(args, true))
				{
					int time;
					int.TryParse(args[0], out time);
					if (time <= 0)
					{
						time = 15;
					}
					CommonLib.Net.QueuePackage(new PlayerDataPackage(time, args[1]));
					Console.WriteLine("服务器将于" + time.ToString() + "秒后关闭");
					Time.QueueTimeDelayedExecution(Time.FrameStartTime + (double)time, delegate
					{
						Program.ProcessExit();
					});
					return;
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003254 File Offset: 0x00001454
		private static void ProcessBugle(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				string[] args = new string[3];
				if (cmd.ReadArgs(args, true))
				{
					PlayerDataPackage playerDataPackage = new PlayerDataPackage();
					playerDataPackage.m_type = PlayerDataPackage.DataType.Bugle;
					playerDataPackage.m_bugleTitle = args[0];
					playerDataPackage.m_bugleContent = args[1];
					playerDataPackage.m_playerGuid = Guid.Empty;
					Guid value;
					if (Guid.TryParse(args[2], out value))
					{
						playerDataPackage.m_playerGuid = value;
					}
					CommonLib.Net.QueuePackage(playerDataPackage);
					string msg = (playerDataPackage.m_playerGuid == Guid.Empty) ? "全体" : playerDataPackage.m_playerGuid.ToString();
					Console.WriteLine("公告【" + args[0] + "】已发送，发送对象：" + msg);
					return;
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000020CD File Offset: 0x000002CD
		private static void ProcessBack()
		{
			Program.FindContainerInFocus().Input.Back = true;
			Program.FindContainerInFocus().Update();
			Console.WriteLine("success");
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000020F3 File Offset: 0x000002F3
		private static void ProcessPws()
		{
			Console.WriteLine(ScreensManager.GetScreenName(ScreensManager.CurrentScreen));
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003318 File Offset: 0x00001518
		private static void ProcessLs()
		{
			Dialog d;
			if (Program.FindDialog(out d))
			{
				Console.WriteLine(Program.FindAllText(d));
				Program.ListInteractive(d.Children);
				return;
			}
			Program.ListInteractive(Program.FindContainerInFocus().Children);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003354 File Offset: 0x00001554
		private static void ProcessSay(Program.Command cmd)
		{
			string msg = cmd.GetRest();
			if (!string.IsNullOrEmpty(msg))
			{
				if (GameManager.Project != null)
				{
					GameManager.Project.FindSubsystem<SubsystemGameWidgets>().AddMessage(msg, null, 0, null);
					return;
				}
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00003398 File Offset: 0x00001598
		private static void ProcessPl()
		{
			if (GameManager.Project != null)
			{
				int i = 0;
				foreach (PlayerData pd in GameManager.Project.FindSubsystem<SubsystemPlayers>().PlayersData)
				{
					string gl = pd.ServerManager ? "|管理员" : string.Empty;
					Client client = pd.Client;
					string dataId = ((client != null) ? client.CommunityAccountId : null) ?? "获取失败";
					Console.WriteLine(string.Format("[{0}]{1}|{2}|社区ID[{3}]{4}", new object[]
					{
						i++,
						pd.Name,
						pd.PlayerGUID,
						dataId,
						gl
					}));
				}
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00003478 File Offset: 0x00001678
		private static void ProcessCl()
		{
			if (GameManager.Project != null)
			{
				int i = 1;
				foreach (Client c in CommonLib.Net.Peers)
				{
					NetPeer peer2 = c.Peer;
					string peer = ((peer2 != null) ? peer2.EndPoint.ToString() : null) ?? "peer:null";
					PlayerData playerData = c.PlayerData;
					string player = ((playerData != null) ? playerData.Name : null) ?? "playerData:null";
					Log.Information(string.Format("{0}.{1}|{2}", i++, peer, player));
				}
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00003528 File Offset: 0x00001728
		private static void ProcessAbp(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers pl = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < pl.PlayersData.Count)
					{
						pl.AddBlackList(pl.PlayersData[p]);
						Console.WriteLine("已成功将" + pl.PlayersData[p].Name + "移至黑名单");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000035B4 File Offset: 0x000017B4
		private static void ProcessAmg(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers pl = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < pl.PlayersData.Count)
					{
						pl.PlayersData[p].ServerManager = true;
						Console.WriteLine("已成功将" + pl.PlayersData[p].Name + "设为管理员");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00003640 File Offset: 0x00001840
		private static void ProcessRmg(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers pl = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < pl.PlayersData.Count)
					{
						pl.PlayersData[p].ServerManager = false;
						Console.WriteLine("已成功取消" + pl.PlayersData[p].Name + "管理员");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000036CC File Offset: 0x000018CC
		private static void ProcessAnmp(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers pl = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < pl.PlayersData.Count)
					{
						pl.AddNoMsgList(pl.PlayersData[p]);
						Console.WriteLine("已成功将" + pl.PlayersData[p].Name + "禁言");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003758 File Offset: 0x00001958
		private static void ProcessBpl()
		{
			if (GameManager.Project != null)
			{
				int i = 0;
				using (Dictionary<string, string>.Enumerator enumerator = GameManager.Project.FindSubsystem<SubsystemPlayers>().BlackPlayerGuidList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, string> pd = enumerator.Current;
						Console.WriteLine(string.Format("[{0}]{1} {2}", i++, pd.Key, pd.Value));
					}
					return;
				}
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000037E8 File Offset: 0x000019E8
		private static void ProcessCbp(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers players = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < players.BlackPlayerGuidList.Count)
					{
						string key = players.BlackPlayerGuidList.ElementAt(p).Key;
						players.BlackPlayerGuidList.Remove(key);
						Console.WriteLine("已成功将" + key + "移出黑名单");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x0000386C File Offset: 0x00001A6C
		private static void ProcessRnmp(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int p;
				if (int.TryParse(cmd.GetRest(), out p))
				{
					SubsystemPlayers players = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (p >= 0 && p < players.NoMsgPlayerGuidList.Count)
					{
						string guid = players.NoMsgPlayerGuidList[p];
						players.NoMsgPlayerGuidList.RemoveAt(p);
						Console.WriteLine("已成功将" + guid + "解除禁言");
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000038E8 File Offset: 0x00001AE8
		private static void ProcessCpl()
		{
			if (GameManager.Project != null)
			{
				SubsystemPlayers players = GameManager.Project.FindSubsystem<SubsystemPlayers>();
				List<PlayerData> playerDatas = new List<PlayerData>(players.PlayersData);
				foreach (PlayerData player in playerDatas)
				{
					players.RemovePlayerData(player, true);
				}
				Console.WriteLine("已成功清空玩家");
				return;
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003970 File Offset: 0x00001B70
		private static void ProcessRpl(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				int i;
				if (int.TryParse(cmd.GetRest(), out i))
				{
					SubsystemPlayers players = GameManager.Project.FindSubsystem<SubsystemPlayers>();
					if (i >= 0 && i < players.PlayersData.Count)
					{
						CommonLib.Net.RemoveClient(players.PlayersData[i].Client, "你已被踢出服务器");
						Console.WriteLine("已成功踢出玩家" + players.PlayersData[i].Name);
						return;
					}
				}
			}
			else
			{
				Console.WriteLine("操作失败，Project未加载");
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00003A04 File Offset: 0x00001C04
		private static void ProcessPaw(Program.Command cmd)
		{
			if (GameManager.Project != null)
			{
				string password = cmd.GetRest().Trim();
				GameManager.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.Password = password;
				Console.WriteLine("进服密码设置成功:'" + password + "'");
				return;
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003A5C File Offset: 0x00001C5C
		private static void ProcessBackup()
		{
			if (GameManager.Project != null)
			{
				try
				{
					WorldsManager.MakeQuickWorldBackup();
					Console.WriteLine("存档备份成功");
					return;
				}
				catch (Exception ex)
				{
					Console.WriteLine("存档备份失败: " + ex.Message);
					return;
				}
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002104 File Offset: 0x00000304
		private static void ProcessSave()
		{
			if (GameManager.Project != null)
			{
				GameManager.SaveProject(true, false);
				Console.WriteLine("存档保存成功");
				return;
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00003AB4 File Offset: 0x00001CB4
		private static void ProcessExit1()
		{
			if (GameManager.Project != null)
			{
				GameManager.SaveProject(true, false);
				GameManager.DisposeProject();
				CommonLib.Net.Stop(null);
				ScreensManager.SwitchScreen("Play", Array.Empty<object>());
				Console.WriteLine("存档退出成功");
				return;
			}
			Console.WriteLine("操作失败，Project未加载");
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00003B04 File Offset: 0x00001D04
		private static void ProcessClrLogin()
		{
			List<string> toRemove = (from c in ModsManager.Configs
			where c.Key.StartsWith("loginCache")
			select c.Key).ToList<string>();
			foreach (string key in toRemove)
			{
				ModsManager.Configs.Remove(key);
			}
			Console.WriteLine("已清除本地化账号登录缓存");
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003BB4 File Offset: 0x00001DB4
		private static void ProcessLine(string line)
		{
			int res;
			if (int.TryParse(line, out res))
			{
				line = "click " + line;
			}
			Program.Command cmd = new Program.Command(line);
			if (cmd.Name == null)
			{
				return;
			}
			string name = cmd.Name;
			if (name != null)
			{
				switch (name.Length)
				{
				case 2:
				{
					char c = name[0];
					if (c != 'c')
					{
						if (c != 'l')
						{
							if (c == 'p')
							{
								if (name == "pl")
								{
									Program.ProcessPl();
									return;
								}
							}
						}
						else if (name == "ls")
						{
							Program.ProcessLs();
							return;
						}
					}
					else if (name == "cl")
					{
						Program.ProcessCl();
						return;
					}
					break;
				}
				case 3:
				{
					char c = name[2];
					if (c <= 'l')
					{
						if (c != 'g')
						{
							if (c == 'l')
							{
								if (name == "bpl")
								{
									Program.ProcessBpl();
									return;
								}
								if (name == "cpl")
								{
									Program.ProcessCpl();
									return;
								}
								if (name == "rpl")
								{
									Program.ProcessRpl(cmd);
									return;
								}
							}
						}
						else
						{
							if (name == "amg")
							{
								Program.ProcessAmg(cmd);
								return;
							}
							if (name == "rmg")
							{
								Program.ProcessRmg(cmd);
								return;
							}
						}
					}
					else
					{
						switch (c)
						{
						case 'p':
							if (name == "abp")
							{
								Program.ProcessAbp(cmd);
								return;
							}
							if (name == "cbp")
							{
								Program.ProcessCbp(cmd);
								return;
							}
							break;
						case 'q':
							break;
						case 'r':
							if (name == "clr")
							{
								GC.Collect();
								Console.WriteLine("清理成功");
								return;
							}
							break;
						case 's':
							if (name == "pws")
							{
								Program.ProcessPws();
								return;
							}
							break;
						default:
							if (c != 'w')
							{
								if (c == 'y')
								{
									if (name == "say")
									{
										Program.ProcessSay(cmd);
										return;
									}
								}
							}
							else if (name == "paw")
							{
								Program.ProcessPaw(cmd);
								return;
							}
							break;
						}
					}
					break;
				}
				case 4:
				{
					char c = name[0];
					switch (c)
					{
					case 'a':
						if (name == "anmp")
						{
							Program.ProcessAnmp(cmd);
							return;
						}
						break;
					case 'b':
						if (name == "back")
						{
							Program.ProcessBack();
							return;
						}
						break;
					case 'c':
					case 'd':
						break;
					case 'e':
						if (name == "exit")
						{
							Program.ProcessExit1();
							return;
						}
						break;
					default:
						if (c != 'h')
						{
							switch (c)
							{
							case 'r':
								if (name == "rnmp")
								{
									Program.ProcessRnmp(cmd);
									return;
								}
								break;
							case 's':
								if (name == "stop")
								{
									Program.ProcessExit();
									return;
								}
								if (name == "save")
								{
									Program.ProcessSave();
									return;
								}
								break;
							case 't':
								if (name == "text")
								{
									Program.ProcessText(cmd);
									return;
								}
								break;
							}
						}
						else if (name == "help")
						{
							Program.ProcessHelp();
							return;
						}
						break;
					}
					break;
				}
				case 5:
				{
					char c = name[2];
					if (c <= 'i')
					{
						if (c != 'g')
						{
							if (c == 'i')
							{
								if (name == "click")
								{
									Program.ProcessClick(cmd);
									return;
								}
							}
						}
						else if (name == "bugle")
						{
							Program.ProcessBugle(cmd);
							return;
						}
					}
					else if (c != 'o')
					{
						if (c == 'u')
						{
							if (name == "touch")
							{
								Program.ProcessTouch(cmd);
								return;
							}
						}
					}
					else if (name == "close")
					{
						Program.ProcessClose(cmd);
						return;
					}
					break;
				}
				case 6:
					if (name == "backup")
					{
						Program.ProcessBackup();
						return;
					}
					break;
				case 9:
					if (name == "clr_login")
					{
						Program.ProcessClrLogin();
						return;
					}
					break;
				}
			}
			if (CmdManager.HandleMessage("系统", CommonLib.Net, null, line, true))
			{
				return;
			}
			Console.WriteLine("unknown command: " + cmd.Name);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002129 File Offset: 0x00000329
		private static IEnumerator<TerminalLogSink.Task> Click(Widget widget)
		{
			Program.<Click>d__49 <Click>d__ = new Program.<Click>d__49(0);
			<Click>d__.widget = widget;
			return <Click>d__;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00004070 File Offset: 0x00002270
		private static ContainerWidget FindContainerInFocus()
		{
			Dialog d;
			if (Program.FindDialog(out d))
			{
				return d;
			}
			if (ScreensManager.CurrentScreen != null)
			{
				return ScreensManager.CurrentScreen;
			}
			return ScreensManager.RootWidget;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000409C File Offset: 0x0000229C
		private static void ListInteractive(WidgetsList children)
		{
			Program.interactives.Clear();
			foreach (Widget b in Program.AllChildern(children))
			{
				if (b.IsEnabled && b.IsVisible)
				{
					if (b is ButtonWidget)
					{
						Console.WriteLine(string.Format("[{0}] {1} : Button", Program.interactives.Count, Program.FindAllText(b)));
						Program.interactives.Add(b);
					}
					else if (b is CheckboxWidget)
					{
						Console.Write(string.Format("[{0}] {1} : Checkbox", Program.interactives.Count, Program.FindAllText(b)));
						if ((b as CheckboxWidget).IsChecked)
						{
							Console.WriteLine("  [√]");
						}
						else
						{
							Console.WriteLine("  [ ]");
						}
						Program.interactives.Add((b as CheckboxWidget).m_clickableWidget);
					}
					else if (b is ListPanelWidget)
					{
						Console.WriteLine(b.Name + " : ListPanel");
						Console.WriteLine(string.Format("ListPanelWidget: {0}, Children Count: {1}", b.Name, ((ListPanelWidget)b).m_widgetsByIndex.Count));
						ListPanelWidget list = b as ListPanelWidget;
						int indexOffset = Program.interactives.Count;
						for (int i = 0; i < list.m_items.Count; i++)
						{
							object item = list.m_items[i];
							Widget widget = list.ItemWidgetFactory(item);
							Widget existingWidget;
							if (list.m_widgetsByIndex.TryGetValue(i, out existingWidget))
							{
								widget = existingWidget;
							}
							Console.WriteLine(string.Format("[{0}]:\n{1}", i + indexOffset, Program.FindAllText(widget)));
							int? selectedIndex = list.SelectedIndex;
							int num = i;
							if (selectedIndex.GetValueOrDefault() == num & selectedIndex != null)
							{
								Console.WriteLine("  [√]");
							}
							else
							{
								Console.WriteLine("  [ ]");
							}
							if (!Program.interactives.Contains(widget))
							{
								Program.interactives.Add(widget);
							}
						}
					}
					else if (b is TextBoxWidget)
					{
						Console.WriteLine(string.Format("[{0}] {1} ({2}) : TextBox", Program.interactives.Count, Program.FindAllText(b), (b as TextBoxWidget).Text));
						Program.interactives.Add(b);
					}
				}
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002138 File Offset: 0x00000338
		private static bool FindDialog(out Dialog dialog)
		{
			dialog = DialogsManager.Dialogs.LastOrDefault<Dialog>();
			return dialog != null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002150 File Offset: 0x00000350
		private static IEnumerable<Widget> AllChildern(WidgetsList widgets)
		{
			Program.<AllChildern>d__53 <AllChildern>d__ = new Program.<AllChildern>d__53(-2);
			<AllChildern>d__.<>3__widgets = widgets;
			return <AllChildern>d__;
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00004320 File Offset: 0x00002520
		private static string FindAllText(Widget w)
		{
			if (w is LabelWidget)
			{
				return (w as LabelWidget).Text;
			}
			bool flag = false;
			string res = "";
			if (w is ContainerWidget)
			{
				foreach (Widget w2 in (w as ContainerWidget).AllChildren)
				{
					if (w2 is LabelWidget)
					{
						if (flag)
						{
							res += "\n";
						}
						res += (w2 as LabelWidget).Text;
						flag = true;
					}
				}
			}
			if (string.IsNullOrEmpty(res) || res == "...")
			{
				return w.Name;
			}
			return res;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000043D8 File Offset: 0x000025D8
		public static void FireEvent(object obj, string eventName, params object[] eventParams)
		{
			MulticastDelegate eventDelagate = (MulticastDelegate)obj.GetType().GetField(eventName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(obj);
			Delegate[] delegates = eventDelagate.GetInvocationList();
			foreach (Delegate dlg in delegates)
			{
				dlg.Method.Invoke(dlg.Target, eventParams);
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00004430 File Offset: 0x00002630
		private static void CheckLogin()
		{
			if (!Program.IsCheckLogin)
			{
				return;
			}
			if (Program.GetSettingValue() == ModsManager.GetMd5(GetMachineID.GetMachineGuid() + "yan"))
			{
				return;
			}
			string loginFilePath = "login_info.txt";
			if (!File.Exists(loginFilePath))
			{
				string defaultUser = "default_username";
				string defaultPass = "default_password";
				string defaultCode = "";
				string content = string.Concat(new string[]
				{
					"user=",
					defaultUser,
					"\npass=",
					defaultPass,
					"\ncode=",
					defaultCode
				});
				try
				{
					File.WriteAllText(loginFilePath, content);
					Console.WriteLine("已创建登录信息模板文件：" + loginFilePath);
					Console.WriteLine("请输入一次用户名、密码（验证码可空）以进行登录（成功后将自动保存）。");
					Program.TryLoginFromFileOrPrompt(loginFilePath, true);
					return;
				}
				catch (Exception e)
				{
					Console.WriteLine("创建文件出错：" + e.Message);
					Console.ReadKey();
					Environment.Exit(0);
				}
			}
			Program.TryLoginFromFileOrPrompt(loginFilePath, false);
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00004524 File Offset: 0x00002724
		private static void TryLoginFromFileOrPrompt(string loginFilePath, bool isRetry)
		{
			Program.<>c__DisplayClass57_0 CS$<>8__locals1 = new Program.<>c__DisplayClass57_0();
			CS$<>8__locals1.isRetry = isRetry;
			CS$<>8__locals1.loginFilePath = loginFilePath;
			try
			{
				Program.<>c__DisplayClass57_1 CS$<>8__locals2 = new Program.<>c__DisplayClass57_1();
				CS$<>8__locals2.CS$<>8__locals1 = CS$<>8__locals1;
				CS$<>8__locals2.userno = "";
				CS$<>8__locals2.password = "";
				CS$<>8__locals2.code = "";
				if (!CS$<>8__locals2.CS$<>8__locals1.isRetry)
				{
					string[] lines = File.ReadAllLines(CS$<>8__locals2.CS$<>8__locals1.loginFilePath);
					foreach (string line in lines)
					{
						string[] parts = line.Split(new char[]
						{
							'='
						});
						if (parts.Length == 2)
						{
							string a = parts[0].Trim().ToLower();
							if (!(a == "user"))
							{
								if (!(a == "pass"))
								{
									if (a == "code")
									{
										CS$<>8__locals2.code = parts[1].Trim();
									}
								}
								else
								{
									CS$<>8__locals2.password = parts[1].Trim();
								}
							}
							else
							{
								CS$<>8__locals2.userno = parts[1].Trim();
							}
						}
					}
				}
				else
				{
					Console.WriteLine("请输入用户名:");
					Program.<>c__DisplayClass57_1 CS$<>8__locals3 = CS$<>8__locals2;
					string text = Console.ReadLine();
					CS$<>8__locals3.userno = (((text != null) ? text.Trim() : null) ?? "");
					Console.WriteLine("请输入密码:");
					Program.<>c__DisplayClass57_1 CS$<>8__locals4 = CS$<>8__locals2;
					string text2 = Console.ReadLine();
					CS$<>8__locals4.password = (((text2 != null) ? text2.Trim() : null) ?? "");
					Console.WriteLine("请输入验证码（如无则直接回车）:");
					Program.<>c__DisplayClass57_1 CS$<>8__locals5 = CS$<>8__locals2;
					string text3 = Console.ReadLine();
					CS$<>8__locals5.code = (((text3 != null) ? text3.Trim() : null) ?? "");
				}
				if (!string.IsNullOrEmpty(CS$<>8__locals2.userno) && !string.IsNullOrEmpty(CS$<>8__locals2.password))
				{
					Dictionary<string, string> para = new Dictionary<string, string>
					{
						{
							"user",
							CS$<>8__locals2.userno
						},
						{
							"pass",
							CS$<>8__locals2.password
						}
					};
					if (!string.IsNullOrEmpty(CS$<>8__locals2.code))
					{
						para.Add("code", CS$<>8__locals2.code);
					}
					WebManager.Post("https://m.schub.top/com/api/login", para, null, new MemoryStream(), new CancellableProgress(), delegate(byte[] result)
					{
						try
						{
							StreamReader streamReader = new StreamReader(new MemoryStream(result));
							JsonObject json = (JsonObject)SimpleJson.DeserializeObject(streamReader.ReadToEnd());
							if (json["code"].ToString() == "200")
							{
								JsonObject data = (JsonObject)json["data"];
								string[] roleSet = data["role"].ToString().Split(new char[]
								{
									','
								});
								if (roleSet.Contains("1") || roleSet.Contains("12"))
								{
									Console.WriteLine("身份验证通过");
									ScreensManager.OnEnterScreen += Program.WriteOnlineAccessToken;
									if (!CS$<>8__locals2.CS$<>8__locals1.isRetry)
									{
										goto IL_247;
									}
									try
									{
										string saveContent = string.Concat(new string[]
										{
											"user=",
											CS$<>8__locals2.userno,
											"\npass=",
											CS$<>8__locals2.password,
											"\ncode=",
											CS$<>8__locals2.code
										});
										File.WriteAllText(CS$<>8__locals2.CS$<>8__locals1.loginFilePath, saveContent);
										Console.WriteLine("已将登录信息保存到 login_info.txt");
										goto IL_247;
									}
									catch (Exception ex)
									{
										Console.WriteLine("保存登录信息失败：" + ex.Message);
										goto IL_247;
									}
								}
								Console.WriteLine("身份验证失败，已终止程序");
								Console.ReadKey();
								Environment.Exit(0);
							}
							else
							{
								object obj = json["code"];
								string errorCode = (obj != null) ? obj.ToString() : null;
								object obj2 = json["msg"];
								string errorMsg = ((obj2 != null) ? obj2.ToString() : null) ?? "未知错误";
								if (!(errorCode == "300"))
								{
									if (!(errorCode == "301"))
									{
										Console.WriteLine(string.Concat(new string[]
										{
											"登录失败：",
											errorMsg,
											"（错误码：",
											errorCode,
											"）"
										}));
									}
									else
									{
										Console.WriteLine("登录失败：密码错误");
									}
								}
								else
								{
									Console.WriteLine("登录失败：不存在的用户");
								}
								if (!CS$<>8__locals2.CS$<>8__locals1.isRetry)
								{
									Console.WriteLine("自动登录失败，您可以手动输入登录信息。");
									Program.TryLoginFromFileOrPrompt(CS$<>8__locals2.CS$<>8__locals1.loginFilePath, true);
								}
								else
								{
									Console.WriteLine(json["msg"].ToString() + "，已终止程序");
									Console.ReadKey();
									Environment.Exit(0);
								}
							}
							IL_247:;
						}
						catch (Exception e2)
						{
							Console.WriteLine("接口处理异常：" + e2.Message);
							Console.ReadKey();
							Environment.Exit(0);
						}
					}, delegate(Exception e)
					{
						if (!CS$<>8__locals2.CS$<>8__locals1.isRetry)
						{
							Console.WriteLine("自动登录失败，您可以手动输入登录信息。");
							Program.TryLoginFromFileOrPrompt(CS$<>8__locals2.CS$<>8__locals1.loginFilePath, true);
							return;
						}
						Console.WriteLine("登录验证异常：" + e.Message);
						if (e.Message.Contains("NameResolutionFailure") || e.Message.Contains("No such host"))
						{
							Console.WriteLine("提示：无法连接服务器，请检查网络或服务地址是否正确。");
						}
						else if (e.Message.Contains("Timeout"))
						{
							Console.WriteLine("提示：连接超时，服务器可能繁忙或您的网络不稳定。");
						}
						Console.ReadKey();
						Environment.Exit(0);
					});
				}
				else
				{
					Console.WriteLine("用户名或密码为空");
					Console.ReadKey();
					Environment.Exit(0);
				}
			}
			catch (Exception e)
			{
				Exception e2;
				Console.WriteLine("读取登录信息失败：" + e2.Message);
				Console.ReadKey();
				Environment.Exit(0);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002160 File Offset: 0x00000360
		public static void WriteOnlineAccessToken()
		{
			if (ScreensManager.CurrentScreen is PlayScreen)
			{
				SettingsManager.OnlineAccessToken = ModsManager.GetMd5(GetMachineID.GetMachineGuid() + "yan");
				SettingsManager.SaveSettings();
				ScreensManager.OnEnterScreen -= Program.WriteOnlineAccessToken;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000047B4 File Offset: 0x000029B4
		public static string GetSettingValue()
		{
			string filePath = "settings.xml";
			if (!File.Exists(filePath))
			{
				return string.Empty;
			}
			XmlDocument xmlDoc = new XmlDocument();
			string settingName = "OnlineAccessToken";
			string result;
			try
			{
				xmlDoc.Load(filePath);
				XmlNode settingsNode = xmlDoc.SelectSingleNode("/Settings");
				XmlNode settingNode = settingsNode.SelectSingleNode("Setting[@Name='" + settingName + "']");
				result = settingNode.Attributes["Value"].InnerText;
			}
			catch (Exception e)
			{
				string str = "读取配置文件失败:";
				Exception ex = e;
				Log.Error(str + ((ex != null) ? ex.ToString() : null));
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x04000006 RID: 6
		private static TerminalLogSink term;

		// Token: 0x04000007 RID: 7
		private static List<Widget> interactives = new List<Widget>();

		// Token: 0x04000008 RID: 8
		private static int last_ls = -1;

		// Token: 0x04000009 RID: 9
		private static Program.ControlCtrlDelegate cancelHandler = new Program.ControlCtrlDelegate(Program.HandlerRoutine);

		// Token: 0x0400000A RID: 10
		private static List<string> param = new List<string>();

		// Token: 0x0400000B RID: 11
		private static bool IsCheckLogin = false;

		// Token: 0x0400000C RID: 12
		private static TcpListener commandListener;

		// Token: 0x0400000D RID: 13
		private static string configPassword = "1314";

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600003C RID: 60
		public delegate bool ControlCtrlDelegate(int CtrlType);

		// Token: 0x02000005 RID: 5
		private class Command
		{
			// Token: 0x0600003F RID: 63 RVA: 0x000021E2 File Offset: 0x000003E2
			public Command(string str)
			{
				this.args = str.Split(new char[]
				{
					' ',
					'\t',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				this.ReadArg(out this.Name);
			}

			// Token: 0x06000040 RID: 64 RVA: 0x00004860 File Offset: 0x00002A60
			public bool ReadArg(out int res)
			{
				string str;
				if (this.ReadArg(out str))
				{
					try
					{
						res = int.Parse(str);
						return true;
					}
					catch
					{
					}
				}
				res = 0;
				return false;
			}

			// Token: 0x06000041 RID: 65 RVA: 0x00002215 File Offset: 0x00000415
			public bool ReadArg(out string res)
			{
				if (this.currentIndex < this.args.Length)
				{
					res = this.args[this.currentIndex].Trim();
					this.currentIndex++;
					return true;
				}
				res = null;
				return false;
			}

			// Token: 0x06000042 RID: 66 RVA: 0x0000489C File Offset: 0x00002A9C
			public bool ReadArgs(string[] ress, bool printError = true)
			{
				for (int i = 0; i < ress.Length; i++)
				{
					if (!this.ReadArg(out ress[i]))
					{
						if (printError)
						{
							Console.WriteLine("{0} expected {1} arguments", this.Name, ress.Length);
						}
						return false;
					}
				}
				return true;
			}

			// Token: 0x06000043 RID: 67 RVA: 0x000048E4 File Offset: 0x00002AE4
			public string GetRest()
			{
				StringBuilder res = new StringBuilder();
				while (this.currentIndex < this.args.Length)
				{
					res.Append(this.args[this.currentIndex].Trim());
					res.Append(' ');
					this.currentIndex++;
				}
				return res.ToString();
			}

			// Token: 0x0400000E RID: 14
			private int currentIndex;

			// Token: 0x0400000F RID: 15
			private string[] args;

			// Token: 0x04000010 RID: 16
			public readonly string Name;
		}
	}
}
