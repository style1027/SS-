using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x02000153 RID: 339
	public class FastDebugModEntity : ModEntity
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00027A90 File Offset: 0x00025C90
		public override bool IsSystemMod
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00027A93 File Offset: 0x00025C93
		public FastDebugModEntity()
		{
			this.modInfo = new ModInfo
			{
				Name = "[Debug]",
				PackageName = "debug"
			};
			this.InitResources();
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x00027AD0 File Offset: 0x00025CD0
		public override void InitResources()
		{
			this.ReadDirResouces(ModsManager.ModsPath, "");
			if (!this.GetFile("modinfo.json", delegate(Stream stream)
			{
				this.modInfo = ModsManager.DeserializeJson<ModInfo>(ModsManager.StreamToString(stream));
				this.modInfo.Name = "[Debug]" + this.modInfo.Name;
			}))
			{
				this.modInfo = new ModInfo
				{
					Name = "FastDebug",
					Version = "1.0.0",
					ApiVersion = "1.42",
					Author = "Mod",
					Description = "调试Mod插件",
					ScVersion = "2.4.40.6",
					PackageName = "com.fastdebug"
				};
			}
			this.GetFile("icon.png", delegate(Stream stream)
			{
				this.LoadIcon(stream);
			});
			foreach (KeyValuePair<string, FileInfo> c in this.FModFiles)
			{
				this.GetFile(c.Key, delegate(Stream stream)
				{
					byte[] data = new byte[stream.Length];
					stream.Read(data, 0, data.Length);
					this.ResourcesMd5 += ModsManager.GetMd5(data);
				});
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00027BD0 File Offset: 0x00025DD0
		public void ReadDirResouces(string basepath, string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				path = basepath;
			}
			foreach (string d in Storage.ListDirectoryNames(path))
			{
				this.ReadDirResouces(basepath, path + "/" + d);
			}
			foreach (string f in Storage.ListFileNames(path))
			{
				string abpath = path + "/" + f;
				string FilenameInZip = abpath.Substring(basepath.Length + 1);
				if (FilenameInZip.StartsWith("Assets/"))
				{
					string name = FilenameInZip.Substring(7);
					ContentInfo contentInfo = new ContentInfo(name);
					MemoryStream memoryStream = new MemoryStream();
					using (Stream stream = Storage.OpenFile(abpath, OpenFileMode.Read))
					{
						stream.CopyTo(memoryStream);
						contentInfo.SetContentStream(memoryStream);
						ContentManager.Add(contentInfo);
					}
				}
				this.FModFiles.Add(FilenameInZip, new FileInfo(Storage.GetSystemPath(abpath)));
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00027D0C File Offset: 0x00025F0C
		public override void LoadDll()
		{
			foreach (string c in Storage.ListFileNames(ModsManager.ModsPath))
			{
				if (c.EndsWith(".dll") && !c.StartsWith("EntitySystem") && !c.StartsWith("Engine") && !c.StartsWith("Survivalcraft") && !c.StartsWith("OpenTK"))
				{
					base.LoadDllLogic(Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						ModsManager.ModsPath,
						c
					}), OpenFileMode.Read));
					break;
				}
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00027DBC File Offset: 0x00025FBC
		public override void LoadClo(ClothingBlock block, ref XElement xElement)
		{
			foreach (string c in Storage.ListFileNames(ModsManager.ModsPath))
			{
				if (c.EndsWith(".clo"))
				{
					ModsManager.CombineClo(xElement, Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						ModsManager.ModsPath,
						c
					}), OpenFileMode.Read));
				}
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x00027E38 File Offset: 0x00026038
		public override void LoadCr(ref XElement xElement)
		{
			foreach (string c in Storage.ListFileNames(ModsManager.ModsPath))
			{
				if (c.EndsWith(".cr"))
				{
					ModsManager.CombineCr(xElement, Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						ModsManager.ModsPath,
						c
					}), OpenFileMode.Read));
				}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00027EB4 File Offset: 0x000260B4
		public override void LoadLauguage()
		{
			string path = Storage.CombinePaths(new string[]
			{
				ModsManager.ModsPath,
				"Assets/Lang"
			});
			if (Storage.DirectoryExists(path))
			{
				foreach (string c in Storage.ListFileNames(path))
				{
					string fn = ModsManager.Configs["Language"] + ".json";
					if (c == fn)
					{
						string fpn = Storage.CombinePaths(new string[]
						{
							path,
							c
						});
						if (Storage.FileExists(fpn))
						{
							LanguageControl.loadJson(Storage.OpenFile(fpn, OpenFileMode.Read), ModsManager.Configs["Language"]);
						}
					}
				}
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00027F80 File Offset: 0x00026180
		public override void LoadBlocksData()
		{
			foreach (string c in Storage.ListFileNames(ModsManager.ModsPath))
			{
				if (c.EndsWith(".csv"))
				{
					BlocksManager.LoadBlocksData(ModsManager.StreamToString(Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						ModsManager.ModsPath,
						c
					}), OpenFileMode.Read)));
				}
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00028000 File Offset: 0x00026200
		public override void LoadXdb(ref XElement xElement)
		{
			foreach (string c in Storage.ListFileNames(ModsManager.ModsPath))
			{
				if (c.EndsWith(".xdb"))
				{
					ModsManager.CombineDataBase(xElement, Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						ModsManager.ModsPath,
						c
					}), OpenFileMode.Read));
				}
			}
			ModLoader loader = base.Loader;
			if (loader == null)
			{
				return;
			}
			loader.OnXdbLoad(xElement);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00028090 File Offset: 0x00026290
		public override void GetFiles(string extension, Action<string, Stream> action)
		{
			foreach (KeyValuePair<string, FileInfo> item in this.FModFiles)
			{
				if (item.Key.EndsWith(extension))
				{
					using (Stream fs = item.Value.OpenRead())
					{
						try
						{
							if (action != null)
							{
								action(item.Key, fs);
							}
						}
						catch (Exception e)
						{
							Log.Error(string.Format("GetFile {0} Error:{1}", item.Key, e.Message));
						}
					}
				}
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0002814C File Offset: 0x0002634C
		public override bool GetFile(string filename, Action<Stream> stream)
		{
			FileInfo fileInfo;
			if (this.FModFiles.TryGetValue(filename, out fileInfo))
			{
				using (Stream fs = fileInfo.OpenRead())
				{
					try
					{
						if (stream != null)
						{
							stream(fs);
						}
					}
					catch (Exception e)
					{
						Log.Error(string.Format("GetFile {0} Error:{1}", filename, e.Message));
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000281C0 File Offset: 0x000263C0
		public override bool GetAssetsFile(string filename, Action<Stream> stream)
		{
			return this.GetFile("Assets/" + filename, stream);
		}

		// Token: 0x04000324 RID: 804
		public Dictionary<string, FileInfo> FModFiles = new Dictionary<string, FileInfo>();
	}
}
