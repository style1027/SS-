using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Engine;
using Game.Server.Plugins;

namespace Game.Server
{
	// Token: 0x0200040F RID: 1039
	public static class ServerManager
	{
		// Token: 0x06002416 RID: 9238 RVA: 0x0013D55C File Offset: 0x0013B75C
		public static void Initialize()
		{
			ServerManager.serverPluginList.Add(new ServerEssentialPlugin());
			ServerManager.serverPluginList.Add(new LimitPlugin());
			ServerManager.serverPluginList.Add(new BanUserPlugin());
			ServerManager.LoadPluginsDll();
			foreach (ServerPlugin plugin in ServerManager.serverPluginList)
			{
				ServerManager.InitializePlugin(plugin);
			}
		}

		// Token: 0x06002417 RID: 9239 RVA: 0x0013D5E0 File Offset: 0x0013B7E0
		public static void LoadPluginsDll()
		{
			ServerManager.Dlls.Clear();
			if (Storage.DirectoryExists("app:/Plugins"))
			{
				foreach (string item in Storage.ListFileNames("app:/Plugins"))
				{
					string ms = Storage.GetExtension(item);
					string ks = Storage.CombinePaths(new string[]
					{
						"app:/Plugins",
						item
					});
					using (Stream stream = Storage.OpenFile(ks, OpenFileMode.Read))
					{
						try
						{
							if (ms == ".dll")
							{
								MemoryStream keepOpenStream = new MemoryStream();
								byte[] buff = new byte[stream.Length];
								stream.Read(buff, 0, buff.Length);
								stream.Position = 0L;
								stream.CopyTo(keepOpenStream);
								Assembly assembly = Assembly.Load(ModsManager.StreamToBytes(keepOpenStream));
								ServerManager.Dlls.Add(assembly.FullName, assembly);
								Type[] types = assembly.GetTypes();
								for (int i = 0; i < types.Length; i++)
								{
									Type type = types[i];
									if (type.IsSubclassOf(typeof(ServerPlugin)) && !type.IsAbstract)
									{
										ServerPlugin plugin = Activator.CreateInstance(types[i]) as ServerPlugin;
										ServerManager.serverPluginList.Add(plugin);
									}
									if (type.IsSubclassOf(typeof(AbstractProcessCmd)) && !type.IsAbstract)
									{
										AbstractProcessCmd cmd = Activator.CreateInstance(types[i]) as AbstractProcessCmd;
										CmdManager.AddProcessCmdObject(cmd);
									}
								}
							}
						}
						catch (Exception e)
						{
							Log.Error(" LoadPluginsDll:" + e.Message);
						}
					}
				}
			}
			if (ServerManager.Dlls.Count > 0)
			{
				AppDomain.CurrentDomain.AssemblyResolve += ServerManager.CurrentDomain_AssemblyResolve;
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x0013D7F4 File Offset: 0x0013B9F4
		private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
		{
			Assembly result;
			try
			{
				Assembly dll;
				if (ServerManager.Dlls.TryGetValue(args.Name, out dll))
				{
					result = dll;
				}
				else
				{
					result = null;
				}
			}
			catch (Exception e)
			{
				Log.Information("加载插件程序集" + args.Name + "失败:" + e.Message);
				throw;
			}
			return result;
		}

		// Token: 0x06002419 RID: 9241 RVA: 0x0013D854 File Offset: 0x0013BA54
		private static void InitializePlugin(ServerPlugin plugin)
		{
			int mainVersion = plugin.Version / 10000;
			int subVersion = plugin.Version / 100 % 100;
			int minVersion = plugin.Version % 100;
			Log.Information(string.Format(" 开始加载插件 {0}({1}) 版本: {2}:{3}:{4}", new object[]
			{
				plugin.Name,
				plugin.GetType().Name,
				mainVersion,
				subVersion,
				minVersion
			}));
			plugin.Initialize();
			Log.Information(string.Concat(new string[]
			{
				" 插件 ",
				plugin.Name,
				"(",
				plugin.GetType().Name,
				")  加载完成"
			}));
		}

		// Token: 0x0600241A RID: 9242 RVA: 0x0013D911 File Offset: 0x0013BB11
		public static void AddPlusgin(ServerPlugin plugin)
		{
			if (!ServerManager.serverPluginList.Contains(plugin))
			{
				ServerManager.serverPluginList.Add(plugin);
				ServerManager.InitializePlugin(plugin);
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x0013D934 File Offset: 0x0013BB34
		public static T FindServerPlugin<T>() where T : class
		{
			foreach (ServerPlugin plugin in ServerManager.serverPluginList)
			{
				T t = plugin as T;
				if (t != null)
				{
					return t;
				}
			}
			return default(T);
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x0013D9A4 File Offset: 0x0013BBA4
		public static void Save()
		{
			foreach (ServerPlugin plugin in ServerManager.serverPluginList)
			{
				plugin.Save();
			}
		}

		// Token: 0x0600241D RID: 9245 RVA: 0x0013D9F8 File Offset: 0x0013BBF8
		public static void Load()
		{
			foreach (ServerPlugin plugin in ServerManager.serverPluginList)
			{
				plugin.Load();
			}
		}

		// Token: 0x040018C6 RID: 6342
		private static List<ServerPlugin> serverPluginList = new List<ServerPlugin>();

		// Token: 0x040018C7 RID: 6343
		public static Dictionary<string, Assembly> Dlls = new Dictionary<string, Assembly>();

		// Token: 0x040018C8 RID: 6344
		public const string PluginsPath = "app:/Plugins";
	}
}
