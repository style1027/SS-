using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game.IContentReader;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000157 RID: 343
	public class ModEntity
	{
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0002A271 File Offset: 0x00028471
		public virtual bool IsSystemMod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0002A274 File Offset: 0x00028474
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0002A27C File Offset: 0x0002847C
		public ModLoader Loader
		{
			get
			{
				return this.ModLoader_;
			}
			set
			{
				this.ModLoader_ = value;
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0002A285 File Offset: 0x00028485
		public ModEntity()
		{
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0002A2B0 File Offset: 0x000284B0
		public ModEntity(ZipArchive zipArchive)
		{
			this.ModFilePath = ModsManager.ModsPath;
			this.ModArchive = zipArchive;
			this.InitResources();
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0002A2FC File Offset: 0x000284FC
		public ModEntity(string FileName, ZipArchive zipArchive)
		{
			this.ModFilePath = FileName;
			this.ModArchive = zipArchive;
			this.InitResources();
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0002A339 File Offset: 0x00028539
		public virtual void LoadIcon(Stream stream)
		{
			this.Icon = Texture2D.Load(stream, false, 1);
			stream.Close();
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0002A350 File Offset: 0x00028550
		public virtual void GetFiles(string extension, Action<string, Stream> action)
		{
			foreach (ZipArchiveEntry zipArchiveEntry in this.ModArchive.ReadCentralDir())
			{
				if (Storage.GetExtension(zipArchiveEntry.FilenameInZip) == extension)
				{
					MemoryStream stream = new MemoryStream();
					this.ModArchive.ExtractFile(zipArchiveEntry, stream);
					stream.Position = 0L;
					try
					{
						action(zipArchiveEntry.FilenameInZip, stream);
					}
					catch (Exception e)
					{
						Log.Error(string.Format("获取文件[{0}]失败：{1}", zipArchiveEntry.FilenameInZip, e.Message));
					}
					finally
					{
						stream.Dispose();
					}
				}
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0002A41C File Offset: 0x0002861C
		public virtual bool GetFile(string filename, Action<Stream> stream)
		{
			ZipArchiveEntry entry;
			if (this.ModFiles.TryGetValue(filename, out entry))
			{
				using (MemoryStream ms = new MemoryStream())
				{
					this.ModArchive.ExtractFile(entry, ms);
					ms.Position = 0L;
					try
					{
						if (stream != null)
						{
							stream(ms);
						}
					}
					catch (Exception e)
					{
						LoadingScreen.Error(string.Concat(new string[]
						{
							"[",
							this.modInfo.Name,
							"]获取文件[",
							filename,
							"]失败：",
							e.Message
						}));
					}
				}
			}
			return false;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0002A4D0 File Offset: 0x000286D0
		public virtual bool GetAssetsFile(string filename, Action<Stream> stream)
		{
			return this.GetFile("Assets/" + filename, stream);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0002A4E4 File Offset: 0x000286E4
		public virtual void LoadLauguage()
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载Lang语言目录");
			this.GetAssetsFile("Lang/" + ModsManager.Configs["Language"] + ".json", delegate(Stream stream)
			{
				LanguageControl.loadJson(stream, ModsManager.Configs["Language"]);
			});
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0002A554 File Offset: 0x00028754
		public virtual void ModInitialize()
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]初始化Mod方法");
			ModLoader modLoader_ = this.ModLoader_;
			if (modLoader_ == null)
			{
				return;
			}
			modLoader_.__ModInitialize();
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0002A588 File Offset: 0x00028788
		public virtual void InitResources()
		{
			this.ModFiles.Clear();
			if (this.ModArchive == null)
			{
				return;
			}
			List<ZipArchiveEntry> entries = this.ModArchive.ReadCentralDir();
			foreach (ZipArchiveEntry zipArchiveEntry in entries)
			{
				if (zipArchiveEntry.FileSize > 0U)
				{
					this.ModFiles.Add(zipArchiveEntry.FilenameInZip, zipArchiveEntry);
				}
			}
			this.GetFile("modinfo.json", delegate(Stream stream)
			{
				this.modInfo = ModsManager.DeserializeJson<ModInfo>(ModsManager.StreamToString(stream));
			});
			if (this.modInfo == null)
			{
				return;
			}
			this.GetFile("icon.png", delegate(Stream stream)
			{
				this.LoadIcon(stream);
			});
			foreach (KeyValuePair<string, ZipArchiveEntry> c in this.ModFiles)
			{
				ZipArchiveEntry zipArchiveEntry2 = c.Value;
				string filename = zipArchiveEntry2.FilenameInZip;
				if (!zipArchiveEntry2.IsFilenameUtf8)
				{
					Encoding gbk = Encoding.GetEncoding("GBK");
					Encoding utf = Encoding.UTF8;
					string p = utf.GetString(Encoding.Convert(gbk, utf, gbk.GetBytes(zipArchiveEntry2.FilenameInZip)));
					ModsManager.AddException(new Exception(string.Concat(new string[]
					{
						"[",
						this.modInfo.Name,
						"]文件名[",
						zipArchiveEntry2.FilenameInZip,
						"]编码不是UTF-8，请进行修正，GBK编码为[",
						p,
						"]"
					})), false);
				}
				if (filename.StartsWith("Assets/"))
				{
					MemoryStream memoryStream = new MemoryStream();
					ContentInfo contentInfo = new ContentInfo(filename.Substring(7));
					this.ModArchive.ExtractFile(zipArchiveEntry2, memoryStream);
					contentInfo.SetContentStream(memoryStream);
					ContentManager.Add(contentInfo);
				}
			}
			LoadingScreen.Info(string.Format("[{0}]加载资源文件数:{1}", this.modInfo.Name, this.ModFiles.Count));
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0002A7B0 File Offset: 0x000289B0
		public virtual void LoadBlocksData()
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载.csv方块数据文件");
			this.GetFiles(".csv", delegate(string filename, Stream stream)
			{
				BlocksManager.LoadBlocksData(ModsManager.StreamToString(stream));
			});
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002A808 File Offset: 0x00028A08
		public virtual void LoadXdb(ref XElement xElement)
		{
			XElement element = xElement;
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载.xdb数据库文件");
			this.GetFiles(".xdb", delegate(string filename, Stream stream)
			{
				ModsManager.CombineDataBase(element, stream);
			});
			ModLoader loader = this.Loader;
			if (loader == null)
			{
				return;
			}
			loader.OnXdbLoad(xElement);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0002A86C File Offset: 0x00028A6C
		public virtual void LoadClo(ClothingBlock block, ref XElement xElement)
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载.clo衣物数据文件");
			this.GetFiles(".clo", delegate(string filename, Stream stream)
			{
				ModsManager.CombineClo(xElement, stream);
			});
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0002A8C0 File Offset: 0x00028AC0
		public virtual void LoadCr(ref XElement xElement)
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载.cr合成谱文件");
			this.GetFiles(".cr", delegate(string filename, Stream stream)
			{
				ModsManager.CombineCr(xElement, stream);
			});
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0002A911 File Offset: 0x00028B11
		public virtual void LoadDll()
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]加载.dll程序集文件");
			this.GetFiles(".dll", delegate(string filename, Stream stream)
			{
				this.LoadDllLogic(stream);
			});
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0002A94C File Offset: 0x00028B4C
		public void LoadDllLogic(Stream stream)
		{
			Assembly assembly = Assembly.Load(ModsManager.StreamToBytes(stream));
			ModsManager.Dlls.Add(assembly.FullName, assembly);
			List<Type> BlockTypes = new List<Type>();
			Type[] types = assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				Type type = types[i];
				if (type.IsSubclassOf(typeof(ModLoader)) && !type.IsAbstract)
				{
					ModLoader modLoader = Activator.CreateInstance(types[i]) as ModLoader;
					modLoader.Entity = this;
					this.Loader = modLoader;
					modLoader.__ModInitialize();
					ModsManager.ModLoaders.Add(modLoader);
				}
				if (type.IsSubclassOf(typeof(IContentReader)) && !type.IsAbstract)
				{
					IContentReader reader = Activator.CreateInstance(type) as IContentReader;
					if (!ContentManager.ReaderList.ContainsKey(reader.Type))
					{
						ContentManager.ReaderList.Add(reader.Type, reader);
					}
				}
				if (type.IsSubclassOf(typeof(IPackage)) && !type.IsAbstract)
				{
					IPackage pack = Activator.CreateInstance(type) as IPackage;
					PackageManager.RegisterPackage(pack);
				}
				if (type.IsSubclassOf(typeof(Block)) && !type.IsAbstract)
				{
					BlockTypes.Add(type);
				}
			}
			for (int j = 0; j < BlockTypes.Count; j++)
			{
				Type type2 = BlockTypes[j];
				FieldInfo fieldInfo = type2.GetRuntimeFields().FirstOrDefault((FieldInfo p) => p.Name == "Index" && p.IsPublic && p.IsStatic);
				if (fieldInfo == null || fieldInfo.FieldType != typeof(int))
				{
					LoadingScreen.Warning("Block type \"" + type2.FullName + "\" does not have static field Index of type int.");
				}
				else
				{
					int staticIndex = (int)fieldInfo.GetValue(null);
					Block block = (Block)Activator.CreateInstance(type2.GetTypeInfo().AsType());
					block.BlockIndex = staticIndex;
					this.Blocks.Add(block);
				}
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0002AB60 File Offset: 0x00028D60
		public virtual void CheckDependencies(List<ModEntity> modEntities)
		{
			LoadingScreen.Info("[" + this.modInfo.Name + "]检查依赖项");
			for (int i = 0; i < this.modInfo.Dependencies.Count; i++)
			{
				int j = i;
				string name = this.modInfo.Dependencies[j];
				string dn = "";
				Version dnversion = new Version();
				if (name.Contains(":"))
				{
					string[] tmpa = name.Split(new char[]
					{
						':'
					});
					if (tmpa.Length == 2)
					{
						dn = tmpa[0];
						dnversion = new Version(tmpa[1]);
					}
				}
				else
				{
					dn = name;
				}
				ModEntity entity = ModsManager.ModListAll.Find((ModEntity px) => px.modInfo.PackageName == dn && new Version(px.modInfo.Version) == dnversion);
				if (entity == null)
				{
					ModsManager.AddException(new Exception("[" + this.modInfo.Name + "]缺少依赖项" + name), false);
					return;
				}
				if (!entity.IsDependencyChecked)
				{
					entity.CheckDependencies(modEntities);
				}
			}
			this.IsDependencyChecked = true;
			modEntities.Add(this);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0002AC8A File Offset: 0x00028E8A
		public virtual void SaveSettings(XElement xElement)
		{
			ModLoader loader = this.Loader;
			if (loader == null)
			{
				return;
			}
			loader.SaveSettings(xElement);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0002AC9D File Offset: 0x00028E9D
		public virtual void LoadSettings(XElement xElement)
		{
			ModLoader loader = this.Loader;
			if (loader == null)
			{
				return;
			}
			loader.LoadSettings(xElement);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0002ACB0 File Offset: 0x00028EB0
		public virtual void OnBlocksInitalized()
		{
			ModLoader loader = this.Loader;
			if (loader == null)
			{
				return;
			}
			loader.BlocksInitalized();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0002ACC4 File Offset: 0x00028EC4
		public virtual void Dispose()
		{
			try
			{
				ModLoader loader = this.Loader;
				if (loader != null)
				{
					loader.ModDispose();
				}
			}
			catch
			{
			}
			ZipArchive modArchive = this.ModArchive;
			if (modArchive == null)
			{
				return;
			}
			modArchive.ZipFileStream.Close();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0002AD0C File Offset: 0x00028F0C
		public override bool Equals(object obj)
		{
			ModEntity px = obj as ModEntity;
			return px != null && px.modInfo.PackageName == this.modInfo.PackageName && px.modInfo.Version == this.modInfo.Version;
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0002AD5F File Offset: 0x00028F5F
		public override int GetHashCode()
		{
			return this.modInfo.GetHashCode();
		}

		// Token: 0x04000347 RID: 839
		public ModInfo modInfo;

		// Token: 0x04000348 RID: 840
		public Texture2D Icon;

		// Token: 0x04000349 RID: 841
		public ZipArchive ModArchive;

		// Token: 0x0400034A RID: 842
		public Dictionary<string, ZipArchiveEntry> ModFiles = new Dictionary<string, ZipArchiveEntry>();

		// Token: 0x0400034B RID: 843
		public List<Block> Blocks = new List<Block>();

		// Token: 0x0400034C RID: 844
		public string ModFilePath;

		// Token: 0x0400034D RID: 845
		public bool IsDependencyChecked;

		// Token: 0x0400034E RID: 846
		public string ResourcesMd5 = string.Empty;

		// Token: 0x0400034F RID: 847
		private ModLoader ModLoader_;
	}
}
