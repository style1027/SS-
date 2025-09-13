using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using Engine;
using Engine.Media;
using Game.IContentReader;

namespace Game
{
	// Token: 0x0200015D RID: 349
	public class SurvivalCraftModEntity : ModEntity
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0002B760 File Offset: 0x00029960
		public override bool IsSystemMod
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0002B764 File Offset: 0x00029964
		public SurvivalCraftModEntity()
		{
			List<IContentReader> readers = new List<IContentReader>
			{
				new BitmapFontReader(),
				new DaeModelReader(),
				new ImageReader(),
				new JsonArrayReader(),
				new JsonObjectReader(),
				new JsonModelReader(),
				new MtllibStructReader(),
				new ObjModelReader(),
				new ShaderReader(),
				new SoundBufferReader(),
				new StreamingSourceReader(),
				new Game.IContentReader.StringReader(),
				new SubtextureReader(),
				new Texture2DReader(),
				new XmlReader()
			};
			for (int i = 0; i < readers.Count; i++)
			{
				ContentManager.ReaderList.Add(readers[i].Type, readers[i]);
			}
			Stream stream = Storage.OpenFile("app:Content.scpak", OpenFileMode.Read);
			MemoryStream memoryStream = new MemoryStream();
			stream.CopyTo(memoryStream);
			stream.Close();
			memoryStream.Position = 0L;
			memoryStream = SurvivalCraftModEntity.GetDecipherStream(memoryStream);
			this.ResourcesMd5 = ModsManager.GetMd5(memoryStream.ToArray());
			this.ModArchive = ZipArchive.Open(memoryStream, true);
			this.InitResources();
			LabelWidget.BitmapFont = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
			string str = "加载资源:";
			ModInfo modInfo = this.modInfo;
			LoadingScreen.Info(str + ((modInfo != null) ? modInfo.Name : null));
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0002B8D3 File Offset: 0x00029AD3
		public override void LoadBlocksData()
		{
			string str = "加载方块数据:";
			ModInfo modInfo = this.modInfo;
			LoadingScreen.Info(str + ((modInfo != null) ? modInfo.Name : null));
			BlocksManager.LoadBlocksData(ContentManager.Get<string>("BlocksData", null));
			ContentManager.Dispose("BlocksData");
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0002B910 File Offset: 0x00029B10
		public override void LoadDll()
		{
			List<Type> BlockTypes = new List<Type>();
			Type[] types = typeof(BlocksManager).Assembly.GetTypes();
			for (int i = 0; i < types.Length; i++)
			{
				Type type = types[i];
				if (type.IsSubclassOf(typeof(ModLoader)) && !type.IsAbstract)
				{
					ModLoader modLoader = Activator.CreateInstance(types[i]) as ModLoader;
					modLoader.Entity = this;
					modLoader.__ModInitialize();
					base.Loader = modLoader;
					ModsManager.ModLoaders.Add(modLoader);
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
					ModsManager.AddException(new InvalidOperationException("Block type \"" + type2.FullName + "\" does not have static field Index of type int."), false);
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

		// Token: 0x06000723 RID: 1827 RVA: 0x0002BA8B File Offset: 0x00029C8B
		public override void LoadXdb(ref XElement xElement)
		{
			string str = "加载数据库:";
			ModInfo modInfo = this.modInfo;
			LoadingScreen.Info(str + ((modInfo != null) ? modInfo.Name : null));
			xElement = ContentManager.Get<XElement>("Database", null);
			ContentManager.Dispose("Database");
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0002BAC5 File Offset: 0x00029CC5
		public override void LoadCr(ref XElement xElement)
		{
			string str = "加载合成谱:";
			ModInfo modInfo = this.modInfo;
			LoadingScreen.Info(str + ((modInfo != null) ? modInfo.Name : null));
			xElement = ContentManager.Get<XElement>("CraftingRecipes", null);
			ContentManager.Dispose("CraftingRecipes");
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0002BAFF File Offset: 0x00029CFF
		public override void LoadClo(ClothingBlock block, ref XElement xElement)
		{
			string str = "加载衣物数据:";
			ModInfo modInfo = this.modInfo;
			LoadingScreen.Info(str + ((modInfo != null) ? modInfo.Name : null));
			xElement = ContentManager.Get<XElement>("Clothes", null);
			ContentManager.Dispose("Clothes");
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0002BB39 File Offset: 0x00029D39
		public override void SaveSettings(XElement xElement)
		{
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0002BB3B File Offset: 0x00029D3B
		public override void LoadSettings(XElement xElement)
		{
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0002BB40 File Offset: 0x00029D40
		public override void OnBlocksInitalized()
		{
			BlocksManager.AddCategory("Terrain");
			BlocksManager.AddCategory("Plants");
			BlocksManager.AddCategory("Construction");
			BlocksManager.AddCategory("Items");
			BlocksManager.AddCategory("Tools");
			BlocksManager.AddCategory("Weapons");
			BlocksManager.AddCategory("Clothes");
			BlocksManager.AddCategory("Electrics");
			BlocksManager.AddCategory("Food");
			BlocksManager.AddCategory("Spawner Eggs");
			BlocksManager.AddCategory("Painted");
			BlocksManager.AddCategory("Dyed");
			BlocksManager.AddCategory("Fireworks");
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0002BBD0 File Offset: 0x00029DD0
		private static MemoryStream GetDecipherStream(Stream stream)
		{
			MemoryStream keepOpenStream = new MemoryStream();
			byte[] buff = new byte[stream.Length];
			stream.Read(buff, 0, buff.Length);
			byte[] hc = Encoding.UTF8.GetBytes("再乱改就跑路，谁也别想玩！");
			bool decipher = true;
			for (int i = 0; i < hc.Length; i++)
			{
				if (hc[i] != buff[i])
				{
					decipher = false;
					break;
				}
			}
			if (decipher)
			{
				byte[] buff2 = new byte[buff.Length - hc.Length];
				int j = 0;
				int t = 0;
				int k = (buff2.Length + 1) / 2;
				for (int l = 0; l < buff2.Length; l++)
				{
					if (l % 2 == 0)
					{
						buff2[l] = buff[hc.Length + j];
						j++;
					}
					else
					{
						buff2[l] = buff[hc.Length + k + t];
						t++;
					}
				}
				keepOpenStream.Write(buff2, 0, buff2.Length);
				keepOpenStream.Flush();
			}
			else
			{
				stream.Position = 0L;
				stream.CopyTo(keepOpenStream);
			}
			stream.Dispose();
			keepOpenStream.Position = 0L;
			return keepOpenStream;
		}
	}
}
