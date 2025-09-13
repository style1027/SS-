using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Engine.Serialization;
using TemplatesDatabase;
using XmlUtilities;

namespace Game
{
	// Token: 0x020003B1 RID: 945
	public static class WorldsManager
	{
		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001F0C RID: 7948 RVA: 0x0011A812 File Offset: 0x00118A12
		public static ReadOnlyList<string> NewWorldNames
		{
			get
			{
				return WorldsManager.m_newWorldNames;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001F0D RID: 7949 RVA: 0x0011A819 File Offset: 0x00118A19
		public static ReadOnlyList<WorldInfo> WorldInfos
		{
			get
			{
				return new ReadOnlyList<WorldInfo>(WorldsManager.m_worldInfos);
			}
		}

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001F0E RID: 7950 RVA: 0x0011A828 File Offset: 0x00118A28
		// (remove) Token: 0x06001F0F RID: 7951 RVA: 0x0011A85C File Offset: 0x00118A5C
		public static event Action<string> WorldDeleted;

		// Token: 0x06001F10 RID: 7952 RVA: 0x0011A890 File Offset: 0x00118A90
		public static void Initialize()
		{
			if (WorldsManager.Loaded)
			{
				return;
			}
			Storage.CreateDirectory(WorldsManager.WorldsDirectoryName);
			string text = ContentManager.Get<string>("NewWorldNames", null);
			WorldsManager.m_newWorldNames = new ReadOnlyList<string>(text.Split(new char[]
			{
				'\n',
				'\r'
			}, StringSplitOptions.RemoveEmptyEntries));
			WorldsManager.Loaded = true;
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x0011A8E4 File Offset: 0x00118AE4
		public static string ImportWorld(Stream sourceStream)
		{
			string unusedWorldDirectoryName = WorldsManager.GetUnusedWorldDirectoryName();
			Storage.CreateDirectory(unusedWorldDirectoryName);
			WorldsManager.UnpackWorld(unusedWorldDirectoryName, sourceStream, true);
			return unusedWorldDirectoryName;
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0011A906 File Offset: 0x00118B06
		public static void ExportWorld(string directoryName, Stream targetStream)
		{
			WorldsManager.PackWorld(directoryName, targetStream, null, true);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x0011A911 File Offset: 0x00118B11
		public static void DeleteWorld(string directoryName)
		{
			if (Storage.DirectoryExists(directoryName))
			{
				WorldsManager.DeleteWorldContents(directoryName, null);
				Storage.DeleteDirectory(directoryName);
			}
			Action<string> worldDeleted = WorldsManager.WorldDeleted;
			if (worldDeleted == null)
			{
				return;
			}
			worldDeleted(directoryName);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0011A938 File Offset: 0x00118B38
		public static void RepairWorldIfNeeded(string directoryName)
		{
			try
			{
				string xmlFile = Storage.CombinePaths(new string[]
				{
					directoryName,
					"Project.xml"
				});
				if (Storage.FileExists(xmlFile) && !WorldsManager.TestXmlFile(xmlFile, "Project"))
				{
					Log.Warning("Project file at \"" + xmlFile + "\" is corrupt or nonexistent. Will try copying data from the backup file. If that fails, will try making a recovery project file.");
					string text2 = Storage.CombinePaths(new string[]
					{
						directoryName,
						"Project.bak"
					});
					if (WorldsManager.TestXmlFile(text2, "Project"))
					{
						Storage.CopyFile(text2, xmlFile);
					}
					else
					{
						string path = Storage.CombinePaths(new string[]
						{
							directoryName,
							"Chunks.dat"
						});
						if (!Storage.FileExists(path))
						{
							throw new InvalidOperationException("Recovery project file could not be generated because chunks file does not exist.");
						}
						XElement xElement = ContentManager.Get<XElement>("RecoveryProject", null);
						using (Stream stream = Storage.OpenFile(path, OpenFileMode.Read))
						{
							int cx;
							int cz;
							int num;
							TerrainSerializer14.ReadTOCEntry(stream, out cx, out cz, out num);
							Vector3 vector = new Vector3((float)(16 * cx), 255f, (float)(16 * cz));
							xElement.Element("Subsystems").Element("Values").Element("Value").Attribute("Value").SetValue(HumanReadableConverter.ConvertToString(vector));
						}
						using (Stream stream2 = Storage.OpenFile(xmlFile, OpenFileMode.Create))
						{
							XmlUtils.SaveXmlToStream(xElement, stream2, null, true);
						}
					}
				}
			}
			catch (Exception)
			{
				throw new InvalidOperationException("The world files are corrupt and could not be repaired.");
			}
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x0011AAFC File Offset: 0x00118CFC
		public static void MakeQuickWorldBackup(string directoryName)
		{
			string mpkFile = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.json"
			});
			string backUpDir = Storage.CombinePaths(new string[]
			{
				directoryName,
				"backup"
			});
			if (!Storage.DirectoryExists(backUpDir))
			{
				Storage.CreateDirectory(backUpDir);
			}
			if (Storage.FileExists(mpkFile))
			{
				string destinationPath = Storage.CombinePaths(new string[]
				{
					backUpDir,
					string.Format("[{0}]Project.json", DateTime.Now.ToString("yyyyMMdd HH:mm:ss").Replace(":", "-").Replace(" ", "-"))
				});
				Storage.CopyFile(mpkFile, destinationPath);
			}
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x0011ABA3 File Offset: 0x00118DA3
		public static void MakeQuickWorldBackup()
		{
			if (GameManager.Project == null)
			{
				return;
			}
			Task.Run(delegate()
			{
				SubsystemGameInfo subsystemGameInfo = GameManager.Project.FindSubsystem<SubsystemGameInfo>();
				string path = subsystemGameInfo.DirectoryName;
				string name = subsystemGameInfo.WorldSettings.Name;
				string backUpDir = Storage.CombinePaths(new string[]
				{
					"app:",
					"WorldsBackup",
					name
				});
				if (!Storage.DirectoryExists(backUpDir))
				{
					Storage.CreateDirectory(backUpDir);
				}
				string backupFile = Storage.CombinePaths(new string[]
				{
					backUpDir,
					DateTime.Now.ToString().Replace("/", "-").Replace(":", "-").Replace(" ", "-") + ".zip"
				});
				using (Stream targetStream = Storage.OpenFile(backupFile, OpenFileMode.Create))
				{
					WorldsManager.ExportWorld(path, targetStream);
				}
			});
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x0011ABD2 File Offset: 0x00118DD2
		public static bool SnapshotExists(string directoryName, string snapshotName)
		{
			return Storage.FileExists(WorldsManager.MakeSnapshotFilename(directoryName, snapshotName));
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x0011ABE0 File Offset: 0x00118DE0
		public static void TakeWorldSnapshot(string directoryName, string snapshotName)
		{
			using (Stream targetStream = Storage.OpenFile(WorldsManager.MakeSnapshotFilename(directoryName, snapshotName), OpenFileMode.Create))
			{
				WorldsManager.PackWorld(directoryName, targetStream, (string fn) => Path.GetExtension(fn).ToLower() != ".snapshot", false);
			}
		}

		// Token: 0x06001F19 RID: 7961 RVA: 0x0011AC40 File Offset: 0x00118E40
		public static void RestoreWorldFromSnapshot(string directoryName, string snapshotName)
		{
			if (WorldsManager.SnapshotExists(directoryName, snapshotName))
			{
				WorldsManager.DeleteWorldContents(directoryName, (string fn) => Storage.GetExtension(fn).ToLower() != ".snapshot");
				using (Stream sourceStream = Storage.OpenFile(WorldsManager.MakeSnapshotFilename(directoryName, snapshotName), OpenFileMode.Read))
				{
					WorldsManager.UnpackWorld(directoryName, sourceStream, false);
				}
			}
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x0011ACB0 File Offset: 0x00118EB0
		public static void DeleteWorldSnapshot(string directoryName, string snapshotName)
		{
			string path = WorldsManager.MakeSnapshotFilename(directoryName, snapshotName);
			if (Storage.FileExists(path))
			{
				Storage.DeleteFile(path);
			}
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x0011ACD4 File Offset: 0x00118ED4
		public static void UpdateWorldsList()
		{
			WorldsManager.m_worldInfos.Clear();
			foreach (string item in Storage.ListDirectoryNames(WorldsManager.WorldsDirectoryName))
			{
				WorldInfo worldInfo = WorldsManager.GetWorldInfo(Storage.CombinePaths(new string[]
				{
					WorldsManager.WorldsDirectoryName,
					item
				}));
				if (worldInfo != null)
				{
					WorldsManager.m_worldInfos.Add(worldInfo);
				}
			}
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0011AD54 File Offset: 0x00118F54
		public static bool ValidateWorldName(string name)
		{
			return !name.Contains("\\") && name.Length <= 128;
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x0011AD74 File Offset: 0x00118F74
		public static WorldInfo GetWorldInfo(string directoryName)
		{
			WorldInfo worldInfo = new WorldInfo();
			worldInfo.DirectoryName = directoryName;
			worldInfo.LastSaveTime = DateTime.MinValue;
			List<string> list = new List<string>();
			WorldsManager.RecursiveEnumerateDirectory(directoryName, list, null, null);
			if (list.Count > 0)
			{
				foreach (string item in list)
				{
					DateTime fileLastWriteTime = Storage.GetFileLastWriteTime(item);
					if (fileLastWriteTime > worldInfo.LastSaveTime)
					{
						worldInfo.LastSaveTime = fileLastWriteTime;
					}
					try
					{
						worldInfo.Size += Storage.GetFileSize(item);
					}
					catch (Exception e2)
					{
						Log.Error(ExceptionManager.MakeFullErrorMessage("Error getting size of file \"" + item + "\".", e2));
					}
				}
				string xmlFile = Storage.CombinePaths(new string[]
				{
					directoryName,
					"Project.xml"
				});
				string mpkFile = Storage.CombinePaths(new string[]
				{
					directoryName,
					"Project.mpk"
				});
				string jsonFile = Storage.CombinePaths(new string[]
				{
					directoryName,
					"Project.json"
				});
				try
				{
					if (Storage.FileExists(xmlFile))
					{
						using (Stream stream = Storage.OpenFile(xmlFile, OpenFileMode.Read))
						{
							XElement xElement = XmlUtils.LoadXmlFromStream(stream, null, true);
							worldInfo.SerializationVersion = XmlUtils.GetAttributeValue<string>(xElement, "Version", "1.0");
							VersionsManager.UpgradeProjectXml(xElement);
							XElement gameInfoNode = WorldsManager.GetGameInfoNode(xElement);
							ValuesDictionary valuesDictionary = new ValuesDictionary();
							valuesDictionary.ApplyOverrides(gameInfoNode);
							worldInfo.WorldSettings.Load(valuesDictionary);
							foreach (XElement item2 in (from e in WorldsManager.GetPlayersNode(xElement).Elements()
							where XmlUtils.GetAttributeValue<string>(e, "Name") == "Players"
							select e).First<XElement>().Elements())
							{
								PlayerInfo playerInfo = new PlayerInfo();
								worldInfo.PlayerInfos.Add(playerInfo);
								XElement xElement2 = (from e in item2.Elements()
								where XmlUtils.GetAttributeValue<string>(e, "Name", string.Empty) == "CharacterSkinName"
								select e).FirstOrDefault<XElement>();
								if (xElement2 != null)
								{
									playerInfo.CharacterSkinName = XmlUtils.GetAttributeValue<string>(xElement2, "Value", string.Empty);
								}
							}
							return worldInfo;
						}
					}
					if (Storage.FileExists(mpkFile))
					{
						using (Stream stream2 = Storage.OpenFile(mpkFile, OpenFileMode.Read))
						{
							byte[] data = new byte[stream2.Length];
							stream2.Read(data, 0, data.Length);
							ValuesDictionary rootNode = new ValuesDictionary();
							rootNode.ApplyOverridesUseMessagePack(data);
							worldInfo.SerializationVersion = rootNode.GetValue<string>("Version", "1.0");
							ValuesDictionary gameInfoNode2 = WorldsManager.GetGameInfoNode(rootNode);
							worldInfo.WorldSettings.Load(gameInfoNode2);
							return worldInfo;
						}
					}
					if (Storage.FileExists(jsonFile))
					{
						using (Stream stream3 = Storage.OpenFile(jsonFile, OpenFileMode.Read))
						{
							StreamReader reader = new StreamReader(stream3);
							string jsonText = reader.ReadToEnd();
							reader.Dispose();
							ValuesDictionary rootNode2 = new ValuesDictionary();
							byte[] data2;
							rootNode2.ApplyOverridesUseJson(jsonText, out data2);
							worldInfo.SerializationVersion = rootNode2.GetValue<string>("Version", "1.0");
							ValuesDictionary gameInfoNode3 = WorldsManager.GetGameInfoNode(rootNode2);
							worldInfo.WorldSettings.Load(gameInfoNode3);
							return worldInfo;
						}
					}
					return worldInfo;
				}
				catch (Exception e3)
				{
					Log.Error(ExceptionManager.MakeFullErrorMessage(string.Concat(new string[]
					{
						"Error getting data from project file \"",
						xmlFile,
						"\" or \"",
						jsonFile,
						"\"."
					}), e3));
					return worldInfo;
				}
			}
			return null;
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x0011B1B0 File Offset: 0x001193B0
		public static WorldInfo CreateWorld(WorldSettings worldSettings)
		{
			string unusedWorldDirectoryName = WorldsManager.GetUnusedWorldDirectoryName();
			Storage.CreateDirectory(unusedWorldDirectoryName);
			if (!WorldsManager.ValidateWorldName(worldSettings.Name))
			{
				throw new InvalidOperationException("World name \"" + worldSettings.Name + "\" is invalid.");
			}
			int num;
			if (string.IsNullOrEmpty(worldSettings.Seed))
			{
				num = (int)((long)(Time.RealTime * 1000.0));
			}
			else if (worldSettings.Seed == "0")
			{
				num = 0;
			}
			else if (!int.TryParse(worldSettings.Seed, out num))
			{
				num = 0;
				int num2 = 1;
				foreach (char c in worldSettings.Seed)
				{
					num += (int)c * num2;
					num2 += 29;
				}
			}
			ValuesDictionary valuesDictionary2 = new ValuesDictionary();
			valuesDictionary2.SetValue<ValuesDictionary>("Players", new ValuesDictionary());
			DatabaseObject databaseObject = DatabaseManager.GameDatabase.Database.FindDatabaseObject("GameProject", DatabaseManager.GameDatabase.ProjectTemplateType, true);
			ValuesDictionary rootNode = new ValuesDictionary();
			ValuesDictionary Subsystems = new ValuesDictionary();
			ValuesDictionary GameInfoValues = new ValuesDictionary();
			XElement xElement = new XElement("Project");
			rootNode.SetValue<Guid>("Guid", databaseObject.Guid);
			rootNode.SetValue<string>("Name", "GameProject");
			rootNode.SetValue<string>("Version", VersionsManager.SerializationVersion);
			rootNode.SetValue<ValuesDictionary>("Subsystems", Subsystems);
			Subsystems.SetValue<ValuesDictionary>("GameInfo", GameInfoValues);
			worldSettings.Save(GameInfoValues, false);
			GameInfoValues.SetValue<string>("WorldDirectoryName", unusedWorldDirectoryName);
			GameInfoValues.SetValue<int>("WorldSeed", num);
			using (Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
			{
				unusedWorldDirectoryName,
				"Project.json"
			}), OpenFileMode.Create))
			{
				StreamWriter streamWriter = new StreamWriter(stream);
				streamWriter.Write(rootNode.ToJsonText());
				streamWriter.Dispose();
			}
			return WorldsManager.GetWorldInfo(unusedWorldDirectoryName);
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x0011B3A4 File Offset: 0x001195A4
		public static void ChangeWorld(string directoryName, WorldSettings worldSettings)
		{
			string jsonFile = Storage.CombinePaths(new string[]
			{
				directoryName,
				"Project.json"
			});
			if (!Storage.FileExists(jsonFile))
			{
				return;
			}
			ValuesDictionary rootNode = new ValuesDictionary();
			GameMode value = GameMode.Creative;
			using (Stream stream = Storage.OpenFile(jsonFile, OpenFileMode.Read))
			{
				StreamReader reader = new StreamReader(stream);
				string jsonText = reader.ReadToEnd();
				reader.Dispose();
				byte[] data;
				rootNode.ApplyOverridesUseJson(jsonText, out data);
				ValuesDictionary gameInfoNode = WorldsManager.GetGameInfoNode(rootNode);
				value = gameInfoNode.GetValue<GameMode>("GameMode");
				worldSettings.Save(gameInfoNode, true);
			}
			using (Stream stream2 = Storage.OpenFile(jsonFile, OpenFileMode.Create))
			{
				StreamWriter streamWriter = new StreamWriter(stream2);
				streamWriter.Write(rootNode.ToJsonText());
				streamWriter.Dispose();
			}
			if (worldSettings.GameMode != value)
			{
				if (worldSettings.GameMode == GameMode.Adventure)
				{
					WorldsManager.TakeWorldSnapshot(directoryName, "AdventureRestart");
					return;
				}
				WorldsManager.DeleteWorldSnapshot(directoryName, "AdventureRestart");
			}
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0011B4A8 File Offset: 0x001196A8
		public static string GetUnusedWorldDirectoryName()
		{
			string text = Storage.CombinePaths(new string[]
			{
				WorldsManager.WorldsDirectoryName,
				"World"
			});
			for (int i = 0; i < 1000; i++)
			{
				string arg = Storage.CombinePaths(new string[]
				{
					Storage.GetDirectoryName(text),
					Storage.GetFileNameWithoutExtension(text)
				});
				string extension = Storage.GetExtension(text);
				string text2 = arg + ((i > 0) ? i.ToString() : string.Empty) + extension;
				if (!Storage.DirectoryExists(text2) && !Storage.FileExists(text2))
				{
					return text2;
				}
			}
			throw new InvalidOperationException("Out of filenames for root \"" + text + "\".");
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x0011B54C File Offset: 0x0011974C
		public static void RecursiveEnumerateDirectory(string directoryName, List<string> files, List<string> directories, Func<string, bool> filesFilter)
		{
			try
			{
				foreach (string item in Storage.ListDirectoryNames(directoryName))
				{
					string text = Storage.CombinePaths(new string[]
					{
						directoryName,
						item
					});
					WorldsManager.RecursiveEnumerateDirectory(text, files, directories, filesFilter);
					if (directories != null)
					{
						directories.Add(text);
					}
				}
				if (files != null)
				{
					foreach (string item2 in Storage.ListFileNames(directoryName))
					{
						string text2 = Storage.CombinePaths(new string[]
						{
							directoryName,
							item2
						});
						if (filesFilter == null || filesFilter(text2))
						{
							files.Add(text2);
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("Error enumerating files/directories. Reason: " + ex.Message);
			}
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x0011B648 File Offset: 0x00119848
		public static XElement GetGameInfoNode(XElement projectNode)
		{
			XElement xElement = (from n in projectNode.Element("Subsystems").Elements("Values")
			where XmlUtils.GetAttributeValue<string>(n, "Name", string.Empty) == "GameInfo"
			select n).FirstOrDefault<XElement>();
			if (xElement != null)
			{
				return xElement;
			}
			throw new InvalidOperationException("GameInfo node not found in project.");
		}

		// Token: 0x06001F23 RID: 7971 RVA: 0x0011B6B0 File Offset: 0x001198B0
		public static ValuesDictionary GetGameInfoNode(ValuesDictionary projectNode)
		{
			foreach (KeyValuePair<string, object> item in projectNode.GetValue<ValuesDictionary>("Subsystems"))
			{
				if (item.Key == "GameInfo")
				{
					return (ValuesDictionary)item.Value;
				}
			}
			throw new InvalidOperationException("GameInfo node not found in project.");
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x0011B72C File Offset: 0x0011992C
		public static XElement GetPlayersNode(XElement projectNode)
		{
			XElement xElement = (from n in projectNode.Element("Subsystems").Elements("Values")
			where XmlUtils.GetAttributeValue<string>(n, "Name", string.Empty) == "Players"
			select n).FirstOrDefault<XElement>();
			if (xElement != null)
			{
				return xElement;
			}
			throw new InvalidOperationException("Players node not found in project.");
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x0011B794 File Offset: 0x00119994
		public static void PackWorld(string directoryName, Stream targetStream, Func<string, bool> filter, bool embedExternalContent)
		{
			WorldInfo worldInfo = WorldsManager.GetWorldInfo(directoryName);
			if (worldInfo == null)
			{
				throw new InvalidOperationException("Directory does not contain a world.");
			}
			List<string> list = new List<string>();
			WorldsManager.RecursiveEnumerateDirectory(directoryName, list, null, filter);
			using (ZipArchive zipArchive = ZipArchive.Create(targetStream, false))
			{
				foreach (string item in list)
				{
					using (Stream source = Storage.OpenFile(item, OpenFileMode.ReadWrite))
					{
						string fileName = Storage.GetFileName(item);
						string fileDir = Storage.GetDirectoryName(item);
						if (!fileDir.EndsWith("backup"))
						{
							if (fileDir.EndsWith("Regions"))
							{
								fileName = Storage.CombinePaths(new string[]
								{
									"Regions",
									fileName
								});
							}
							else if (fileDir.EndsWith("PlayerEntities"))
							{
								fileName = Storage.CombinePaths(new string[]
								{
									"PlayerEntities",
									fileName
								});
							}
							zipArchive.AddStream(fileName, source);
						}
					}
				}
				if (embedExternalContent)
				{
					if (!BlocksTexturesManager.IsBuiltIn(worldInfo.WorldSettings.BlocksTextureName))
					{
						try
						{
							using (Stream source2 = Storage.OpenFile(BlocksTexturesManager.GetFileName(worldInfo.WorldSettings.BlocksTextureName), OpenFileMode.Read))
							{
								string filenameInZip = Storage.CombinePaths(new string[]
								{
									"EmbeddedContent",
									Storage.GetFileNameWithoutExtension(worldInfo.WorldSettings.BlocksTextureName) + ".scbtex"
								});
								zipArchive.AddStream(filenameInZip, source2);
							}
						}
						catch (Exception ex)
						{
							Log.Warning("Failed to embed blocks texture \"" + worldInfo.WorldSettings.BlocksTextureName + "\". Reason: " + ex.Message);
						}
					}
					foreach (PlayerInfo playerInfo in worldInfo.PlayerInfos)
					{
						if (!CharacterSkinsManager.IsBuiltIn(playerInfo.CharacterSkinName))
						{
							try
							{
								string i;
								CharacterSkinsManager.GetFileName(playerInfo.CharacterSkinName, out i);
								using (Stream source3 = Storage.OpenFile(i, OpenFileMode.Read))
								{
									string filenameInZip2 = Storage.CombinePaths(new string[]
									{
										"EmbeddedContent",
										Storage.GetFileNameWithoutExtension(playerInfo.CharacterSkinName) + ".scskin"
									});
									zipArchive.AddStream(filenameInZip2, source3);
								}
							}
							catch (Exception ex2)
							{
								Log.Warning("Failed to embed character skin \"" + playerInfo.CharacterSkinName + "\". Reason: " + ex2.Message);
							}
						}
					}
				}
			}
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x0011BADC File Offset: 0x00119CDC
		public static void UnpackWorld(string directoryName, Stream sourceStream, bool importEmbeddedExternalContent)
		{
			if (!Storage.DirectoryExists(directoryName))
			{
				throw new InvalidOperationException("Cannot import world into \"" + directoryName + "\" because this directory does not exist.");
			}
			using (ZipArchive zipArchive = ZipArchive.Open(sourceStream, true))
			{
				foreach (ZipArchiveEntry item in zipArchive.ReadCentralDir())
				{
					string text = item.FilenameInZip.Replace('\\', '/');
					string extension = Storage.GetExtension(text);
					if (text.StartsWith("EmbeddedContent"))
					{
						try
						{
							if (importEmbeddedExternalContent)
							{
								MemoryStream memoryStream = new MemoryStream();
								zipArchive.ExtractFile(item, memoryStream);
								memoryStream.Position = 0L;
								ExternalContentType type = ExternalContentManager.ExtensionToType(extension);
								ExternalContentManager.ImportExternalContentSync(memoryStream, type, Storage.GetFileNameWithoutExtension(text));
							}
							continue;
						}
						catch (Exception ex)
						{
							Log.Warning("Failed to import embedded content \"" + text + "\". Reason: " + ex.Message);
							continue;
						}
					}
					string fileName = Storage.GetFileName(text);
					string fileDir = Storage.GetDirectoryName(text);
					if (fileDir.EndsWith("Regions"))
					{
						if (!Storage.DirectoryExists(Storage.CombinePaths(new string[]
						{
							directoryName,
							"Regions"
						})))
						{
							Storage.CreateDirectory(Storage.CombinePaths(new string[]
							{
								directoryName,
								"Regions"
							}));
						}
						fileName = Storage.CombinePaths(new string[]
						{
							"Regions",
							fileName
						});
					}
					if (fileDir.EndsWith("PlayerEntities"))
					{
						if (!Storage.DirectoryExists(Storage.CombinePaths(new string[]
						{
							directoryName,
							"PlayerEntities"
						})))
						{
							Storage.CreateDirectory(Storage.CombinePaths(new string[]
							{
								directoryName,
								"PlayerEntities"
							}));
						}
						fileName = Storage.CombinePaths(new string[]
						{
							"PlayerEntities",
							fileName
						});
					}
					using (Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						directoryName,
						fileName
					}), OpenFileMode.Create))
					{
						zipArchive.ExtractFile(item, stream);
					}
				}
			}
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x0011BD3C File Offset: 0x00119F3C
		public static void DeleteWorldContents(string directoryName, Func<string, bool> filter)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			WorldsManager.RecursiveEnumerateDirectory(directoryName, list, list2, filter);
			foreach (string item in list)
			{
				Storage.DeleteFile(item);
			}
			foreach (string item2 in list2)
			{
				Storage.DeleteDirectory(item2);
			}
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x0011BDE0 File Offset: 0x00119FE0
		public static string MakeSnapshotFilename(string directoryName, string snapshotName)
		{
			return Storage.CombinePaths(new string[]
			{
				directoryName,
				snapshotName + ".snapshot"
			});
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x0011BE00 File Offset: 0x0011A000
		public static bool TestXmlFile(string fileName, string rootNodeName)
		{
			bool result;
			try
			{
				if (Storage.FileExists(fileName))
				{
					using (Stream stream = Storage.OpenFile(fileName, OpenFileMode.Read))
					{
						XElement xElement = XmlUtils.LoadXmlFromStream(stream, null, false);
						return xElement != null && xElement.Name == rootNodeName;
					}
				}
				result = false;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x040015C0 RID: 5568
		public static List<WorldInfo> m_worldInfos = new List<WorldInfo>();

		// Token: 0x040015C1 RID: 5569
		public static ReadOnlyList<string> m_newWorldNames;

		// Token: 0x040015C2 RID: 5570
		public static string WorldsDirectoryName = "app:/Worlds";

		// Token: 0x040015C3 RID: 5571
		public const int MaxAllowedWorlds = 30;

		// Token: 0x040015C5 RID: 5573
		public static bool Loaded = false;
	}
}
