using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.Server;
using GameEntitySystem;
using TemplatesDatabase;
using XmlUtilities;

namespace Game
{
	// Token: 0x020002D9 RID: 729
	public static class GameManager
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x000EC190 File Offset: 0x000EA390
		public static Project Project
		{
			get
			{
				return GameManager.m_project;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x000EC197 File Offset: 0x000EA397
		public static WorldInfo WorldInfo
		{
			get
			{
				return GameManager.m_worldInfo;
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600194D RID: 6477 RVA: 0x000EC1A0 File Offset: 0x000EA3A0
		// (remove) Token: 0x0600194E RID: 6478 RVA: 0x000EC1D4 File Offset: 0x000EA3D4
		public static event Action<Project> ProjectDisposed;

		// Token: 0x0600194F RID: 6479 RVA: 0x000EC208 File Offset: 0x000EA408
		public static void LoadProject(WorldInfo worldInfo, ContainerWidget gamesWidget, bool useNetProj = true)
		{
			GameManager.DisposeProject();
			WorldsManager.RepairWorldIfNeeded(worldInfo.DirectoryName);
			VersionsManager.UpgradeWorld(worldInfo.DirectoryName);
			string xmlFile = Storage.CombinePaths(new string[]
			{
				worldInfo.DirectoryName,
				"Project.xml"
			});
			string mpkFile = Storage.CombinePaths(new string[]
			{
				worldInfo.DirectoryName,
				"Project.mpk"
			});
			string jsonFile = Storage.CombinePaths(new string[]
			{
				worldInfo.DirectoryName,
				"Project.json"
			});
			if (Storage.FileExists(xmlFile))
			{
				using (Stream stream = Storage.OpenFile(xmlFile, OpenFileMode.Read))
				{
					ValuesDictionary valuesDictionary = new ValuesDictionary();
					ValuesDictionary valuesDictionary2 = new ValuesDictionary();
					valuesDictionary.SetValue<ValuesDictionary>("GameInfo", valuesDictionary2);
					valuesDictionary2.SetValue<string>("WorldDirectoryName", worldInfo.DirectoryName);
					ValuesDictionary valuesDictionary3 = new ValuesDictionary();
					valuesDictionary.SetValue<ValuesDictionary>("Views", valuesDictionary3);
					valuesDictionary3.SetValue<ContainerWidget>("GamesWidget", gamesWidget);
					XElement projectNode = XmlUtils.LoadXmlFromStream(stream, null, true);
					ProjectData projectData = new ProjectData(DatabaseManager.GameDatabase, projectNode, valuesDictionary, true);
					if (useNetProj)
					{
						GameManager.m_project = new ProjectNet(DatabaseManager.GameDatabase, projectData);
					}
					else
					{
						GameManager.m_project = new Project(DatabaseManager.GameDatabase, projectData);
					}
					GameManager.m_subsystemUpdate = GameManager.m_project.FindSubsystem<SubsystemUpdate>(true);
				}
				Storage.DeleteFile(xmlFile);
			}
			else if (Storage.FileExists(mpkFile))
			{
				using (Stream stream2 = Storage.OpenFile(mpkFile, OpenFileMode.Read))
				{
					byte[] data = new byte[stream2.Length];
					stream2.Read(data, 0, data.Length);
					ValuesDictionary rootNode = new ValuesDictionary();
					rootNode.ApplyOverridesUseMessagePack(data);
					ValuesDictionary valuesDictionary4 = new ValuesDictionary();
					ValuesDictionary valuesDictionary5 = new ValuesDictionary();
					valuesDictionary4.SetValue<ValuesDictionary>("GameInfo", valuesDictionary5);
					valuesDictionary5.SetValue<string>("WorldDirectoryName", worldInfo.DirectoryName);
					ValuesDictionary valuesDictionary6 = new ValuesDictionary();
					valuesDictionary4.SetValue<ValuesDictionary>("Views", valuesDictionary6);
					valuesDictionary6.SetValue<ContainerWidget>("GamesWidget", gamesWidget);
					ProjectData projectData2 = new ProjectData(DatabaseManager.GameDatabase, data, valuesDictionary4, true);
					if (useNetProj)
					{
						GameManager.m_project = new ProjectNet(DatabaseManager.GameDatabase, projectData2);
					}
					else
					{
						GameManager.m_project = new Project(DatabaseManager.GameDatabase, projectData2);
					}
					GameManager.m_subsystemUpdate = GameManager.m_project.FindSubsystem<SubsystemUpdate>(true);
				}
				Storage.DeleteFile(mpkFile);
			}
			else if (Storage.FileExists(jsonFile))
			{
				using (Stream stream3 = Storage.OpenFile(jsonFile, OpenFileMode.Read))
				{
					StreamReader reader = new StreamReader(stream3);
					string jsonText = reader.ReadToEnd();
					reader.Dispose();
					ValuesDictionary rootNode2 = new ValuesDictionary();
					byte[] data2;
					rootNode2.ApplyOverridesUseJson(jsonText, out data2);
					ValuesDictionary valuesDictionary7 = new ValuesDictionary();
					ValuesDictionary valuesDictionary8 = new ValuesDictionary();
					valuesDictionary7.SetValue<ValuesDictionary>("GameInfo", valuesDictionary8);
					valuesDictionary8.SetValue<string>("WorldDirectoryName", worldInfo.DirectoryName);
					ValuesDictionary valuesDictionary9 = new ValuesDictionary();
					valuesDictionary7.SetValue<ValuesDictionary>("Views", valuesDictionary9);
					valuesDictionary9.SetValue<ContainerWidget>("GamesWidget", gamesWidget);
					ProjectData projectData3 = new ProjectData(DatabaseManager.GameDatabase, data2, valuesDictionary7, true);
					if (useNetProj)
					{
						GameManager.m_project = new ProjectNet(DatabaseManager.GameDatabase, projectData3);
					}
					else
					{
						GameManager.m_project = new Project(DatabaseManager.GameDatabase, projectData3);
					}
					GameManager.m_subsystemUpdate = GameManager.m_project.FindSubsystem<SubsystemUpdate>(true);
				}
			}
			if (GameManager.m_project == null)
			{
				throw new Exception("未能加载Project");
			}
			GameManager.m_worldInfo = worldInfo;
			Log.Information("Loaded world, GameMode={0}, StartingPosition={1}, WorldName={2}, VisibilityRange={3}, Resolution={4}", new object[]
			{
				worldInfo.WorldSettings.GameMode,
				worldInfo.WorldSettings.StartingPositionMode,
				worldInfo.WorldSettings.Name,
				SettingsManager.VisibilityRange.ToString(),
				SettingsManager.ResolutionMode.ToString()
			});
			GC.Collect();
			ServerManager.Load();
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x000EC5E4 File Offset: 0x000EA7E4
		public static void LoadProject(byte[] messagePackData, ContainerWidget gamesWidget, bool useNetProj = true)
		{
			GameManager.DisposeProject();
			ValuesDictionary valuesDictionary = new ValuesDictionary();
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("GameInfo", valuesDictionary2);
			valuesDictionary2.SetValue<string>("WorldDirectoryName", "NetWorld");
			ValuesDictionary valuesDictionary3 = new ValuesDictionary();
			valuesDictionary.SetValue<ValuesDictionary>("Views", valuesDictionary3);
			valuesDictionary3.SetValue<ContainerWidget>("GamesWidget", gamesWidget);
			ProjectData projectData = new ProjectData(DatabaseManager.GameDatabase, messagePackData, valuesDictionary, true);
			if (useNetProj)
			{
				GameManager.m_project = new ProjectNet(DatabaseManager.GameDatabase, projectData);
			}
			else
			{
				GameManager.m_project = new Project(DatabaseManager.GameDatabase, projectData);
			}
			GameManager.m_subsystemUpdate = GameManager.m_project.FindSubsystem<SubsystemUpdate>(true);
			GameManager.m_worldInfo = new WorldInfo();
			Log.Information("加载NetProject");
			GC.Collect();
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x000EC698 File Offset: 0x000EA898
		public static void SaveProject(bool waitForCompletion, bool showErrorDialog)
		{
			if (GameManager.m_project != null && CommonLib.WorkType != WorkType.Client)
			{
				double realTime = Time.RealTime;
				ProjectData projectData = GameManager.m_project.Save();
				GameManager.m_saveCompleted.WaitOne();
				GameManager.m_saveCompleted.Reset();
				SubsystemGameInfo subsystemGameInfo = GameManager.m_project.FindSubsystem<SubsystemGameInfo>(true);
				Exception e = null;
				Task.Run(delegate()
				{
					try
					{
						if (subsystemGameInfo.DirectoryName == "NetWorld")
						{
							Log.Error("保存失败，存档路径有误，Path：" + subsystemGameInfo.DirectoryName);
						}
						else
						{
							if (!string.IsNullOrEmpty(subsystemGameInfo.DirectoryName))
							{
								ValuesDictionary rootNode = new ValuesDictionary();
								rootNode.SetValue<string>("Version", VersionsManager.SerializationVersion);
								projectData.Save(rootNode);
								Storage.CreateDirectory(subsystemGameInfo.DirectoryName);
								string path = Storage.CombinePaths(new string[]
								{
									subsystemGameInfo.DirectoryName,
									"Project.json"
								});
								string path2 = Storage.CombinePaths(new string[]
								{
									subsystemGameInfo.DirectoryName,
									"Project.temp"
								});
								string path3 = Storage.CombinePaths(new string[]
								{
									subsystemGameInfo.DirectoryName,
									"Project.bak"
								});
								if (Storage.FileExists(path))
								{
									Storage.CopyFile(path, path2);
								}
								using (Stream stream = Storage.OpenFile(path, OpenFileMode.Create))
								{
									StreamWriter streamWriter = new StreamWriter(stream);
									streamWriter.Write(rootNode.ToJsonText());
									streamWriter.Dispose();
								}
								if (Storage.FileExists(path))
								{
									Storage.CopyFile(path, path3);
								}
							}
							ServerManager.Save();
						}
					}
					catch (Exception ex)
					{
						e = ex;
						if (showErrorDialog)
						{
							Dispatcher.Dispatch(delegate
							{
								Log.Error(e);
								if (GameManager.m_project != null && CommonLib.WorkType != WorkType.Client)
								{
									DialogsManager.ShowDialog(null, new MessageDialog("保存存档失败", "请及时做存档还原操作，存档备份文件为\nProject.bak和Project.temp\n" + e.Message, "OK", null, null));
								}
							}, false);
						}
					}
					finally
					{
						GameManager.m_saveCompleted.Set();
					}
				});
				if (waitForCompletion)
				{
					GameManager.m_saveCompleted.WaitOne();
				}
				double realTime2 = Time.RealTime;
				Log.Verbose(string.Format("Saved project, {0}ms", MathUtils.Round((realTime2 - realTime) * 1000.0)));
			}
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x000EC757 File Offset: 0x000EA957
		public static void UpdateProject()
		{
			if (GameManager.m_project != null)
			{
				GameManager.m_subsystemUpdate.Update();
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000EC76C File Offset: 0x000EA96C
		public static void DisposeProject()
		{
			if (GameManager.m_project != null)
			{
				Action<Project> projectDisposed = GameManager.ProjectDisposed;
				if (projectDisposed != null)
				{
					projectDisposed(GameManager.m_project);
				}
				try
				{
					RoomManager.CleanupFrpManager();
				}
				catch (Exception ex)
				{
					Log.Warning("清理FRP管理器时出错: " + ex.Message);
				}
				GameManager.m_project.Dispose();
				GameManager.m_project = null;
				GameManager.m_subsystemUpdate = null;
				GameManager.m_worldInfo = null;
				GC.Collect();
			}
		}

		// Token: 0x0400111B RID: 4379
		public static WorldInfo m_worldInfo;

		// Token: 0x0400111C RID: 4380
		public static double m_lastAutoBackupTime;

		// Token: 0x0400111D RID: 4381
		public static Project m_project;

		// Token: 0x0400111E RID: 4382
		public static SubsystemUpdate m_subsystemUpdate;

		// Token: 0x0400111F RID: 4383
		public static ManualResetEvent m_saveCompleted = new ManualResetEvent(true);

		// Token: 0x04001121 RID: 4385
		public static string Code = string.Empty;
	}
}
