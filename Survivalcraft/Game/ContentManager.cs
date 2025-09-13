using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;
using Engine;
using Engine.Audio;
using Engine.Graphics;
using Engine.Media;
using Game.IContentReader;
using SimpleJson;

namespace Game
{
	// Token: 0x020003B9 RID: 953
	public static class ContentManager
	{
		// Token: 0x06001F75 RID: 8053 RVA: 0x0011F8D0 File Offset: 0x0011DAD0
		public static void Initialize()
		{
			ContentManager.ReaderList.Clear();
			ContentManager.Resources.Clear();
			ContentManager.Caches.Clear();
			Display.DeviceReset += ContentManager.Display_DeviceReset;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x0011F901 File Offset: 0x0011DB01
		public static T Get<T>(string name, string suffix = null) where T : class
		{
			return ContentManager.Get(typeof(T), name, suffix) as T;
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x0011F920 File Offset: 0x0011DB20
		public static object Get(Type type, string name, string suffix = null)
		{
			object obj2 = ContentManager.syncobj;
			object result;
			lock (obj2)
			{
				object obj = null;
				string key = (suffix == null) ? name : (name + "." + suffix);
				if (type == typeof(Subtexture))
				{
					result = TextureAtlasManager.GetSubtexture(name);
				}
				else
				{
					List<object> cacheList;
					if (ContentManager.Caches.TryGetValue(key, out cacheList))
					{
						obj = cacheList.Find((object f) => f.GetType() == type);
					}
					if (obj != null)
					{
						result = obj;
					}
					else
					{
						IContentReader reader;
						if (ContentManager.ReaderList.TryGetValue(type.FullName, out reader))
						{
							List<ContentInfo> contents = new List<ContentInfo>();
							string p = string.Empty;
							if (suffix == null)
							{
								for (int i = 0; i < reader.DefaultSuffix.Length; i++)
								{
									p = name + "." + reader.DefaultSuffix[i];
									ContentInfo contentInfo;
									if (ContentManager.Resources.TryGetValue(p, out contentInfo))
									{
										contents.Add(contentInfo);
									}
								}
							}
							else
							{
								p = name + suffix;
								ContentInfo contentInfo2;
								if (ContentManager.Resources.TryGetValue(p, out contentInfo2))
								{
									contents.Add(contentInfo2);
								}
							}
							if (contents.Count == 0)
							{
								throw new Exception(string.Concat(new string[]
								{
									"未能找到资源[",
									name,
									"][",
									type.FullName,
									"]"
								}));
							}
							obj = reader.Get(contents.ToArray());
						}
						if (cacheList == null)
						{
							cacheList = new List<object>();
							ContentManager.Caches.Add(key, cacheList);
						}
						cacheList.Add(obj);
						result = obj;
					}
				}
			}
			return result;
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x0011FAF0 File Offset: 0x0011DCF0
		public static object StreamConvertType(Type type, Stream stream)
		{
			string fullName = type.FullName;
			if (fullName != null)
			{
				int length = fullName.Length;
				switch (length)
				{
				case 13:
				{
					char c = fullName[0];
					if (c != 'G')
					{
						if (c == 'S')
						{
							if (fullName == "System.String")
							{
								return new StreamReader(stream).ReadToEnd();
							}
						}
					}
					else if (fullName == "Game.ObjModel")
					{
						return ObjModelReader.Load(stream);
					}
					break;
				}
				case 14:
					if (fullName == "Game.JsonModel")
					{
						return JsonModelReader.Load(stream);
					}
					break;
				case 15:
				case 16:
				case 19:
				case 20:
				case 22:
				case 23:
					break;
				case 17:
					if (fullName == "Game.MtllibStruct")
					{
						return MtllibStruct.Load(stream);
					}
					break;
				case 18:
					if (fullName == "Engine.Media.Image")
					{
						return Image.Load(stream);
					}
					break;
				case 21:
				{
					char c = fullName[0];
					if (c != 'E')
					{
						if (c == 'S')
						{
							if (fullName == "SimpleJson.JsonObject")
							{
								return SimpleJson.DeserializeObject(new StreamReader(stream).ReadToEnd());
							}
						}
					}
					else if (fullName == "Engine.Graphics.Model")
					{
						return Model.Load(stream, true);
					}
					break;
				}
				case 24:
				{
					char c = fullName[0];
					if (c != 'E')
					{
						if (c == 'S')
						{
							if (fullName == "System.Xml.Linq.XElement")
							{
								return XElement.Load(stream);
							}
						}
					}
					else if (fullName == "Engine.Audio.SoundBuffer")
					{
						return SoundBuffer.Load(stream);
					}
					break;
				}
				case 25:
					if (fullName == "Engine.Graphics.Texture2D")
					{
						return Texture2D.Load(stream, false, 1);
					}
					break;
				default:
					if (length == 28)
					{
						if (fullName == "Engine.Media.StreamingSource")
						{
							return SoundData.Stream(stream);
						}
					}
					break;
				}
			}
			return null;
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x0011FCD0 File Offset: 0x0011DED0
		public static void Add(ContentInfo contentInfo)
		{
			object obj = ContentManager.syncobj;
			lock (obj)
			{
				ContentInfo info;
				if (!ContentManager.Resources.TryGetValue(contentInfo.AbsolutePath, out info))
				{
					ContentManager.Resources.Add(contentInfo.AbsolutePath, contentInfo);
				}
				else
				{
					ContentManager.Resources[contentInfo.AbsolutePath] = contentInfo;
				}
			}
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x0011FD44 File Offset: 0x0011DF44
		public static void Dispose(string name)
		{
			object obj = ContentManager.syncobj;
			lock (obj)
			{
				List<object> list;
				if (ContentManager.Caches.TryGetValue(name, out list))
				{
					List<object> toRemove = new List<object>();
					foreach (object t in list)
					{
						IDisposable d = t as IDisposable;
						if (d != null)
						{
							d.Dispose();
						}
						toRemove.Add(t);
					}
					foreach (object t2 in toRemove)
					{
						list.Remove(t2);
					}
				}
			}
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x0011FE2C File Offset: 0x0011E02C
		public static bool ContainsKey(string key)
		{
			return ContentManager.Resources.ContainsKey(key);
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x0011FE3C File Offset: 0x0011E03C
		public static bool IsContent(object content)
		{
			foreach (List<object> i in ContentManager.Caches.Values)
			{
				foreach (object d in i)
				{
					if (d == content)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001F7D RID: 8061 RVA: 0x0011FED0 File Offset: 0x0011E0D0
		public static void Display_DeviceReset()
		{
			foreach (KeyValuePair<string, List<object>> i in ContentManager.Caches)
			{
				string j = i.Key;
				for (int k = 0; k < i.Value.Count; k++)
				{
					object t = i.Value[k];
					if (t is Texture2D || t is Model || t is BitmapFont)
					{
						i.Value[k] = ContentManager.Get(t.GetType(), j, null);
					}
				}
			}
		}

		// Token: 0x06001F7E RID: 8062 RVA: 0x0011FF80 File Offset: 0x0011E180
		public static ReadOnlyList<ContentInfo> List()
		{
			return new ReadOnlyList<ContentInfo>(ContentManager.Resources.Values.ToDynamicArray<ContentInfo>());
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x0011FF98 File Offset: 0x0011E198
		public static ReadOnlyList<ContentInfo> List(string directory)
		{
			List<ContentInfo> contents = new List<ContentInfo>();
			if (!directory.EndsWith("/"))
			{
				directory += "/";
			}
			foreach (ContentInfo content in ContentManager.Resources.Values)
			{
				if (content.ContentPath.StartsWith(directory))
				{
					contents.Add(content);
				}
			}
			return new ReadOnlyList<ContentInfo>(contents);
		}

		// Token: 0x04001600 RID: 5632
		internal static Dictionary<string, ContentInfo> Resources = new Dictionary<string, ContentInfo>();

		// Token: 0x04001601 RID: 5633
		internal static Dictionary<string, IContentReader> ReaderList = new Dictionary<string, IContentReader>();

		// Token: 0x04001602 RID: 5634
		internal static Dictionary<string, List<object>> Caches = new Dictionary<string, List<object>>();

		// Token: 0x04001603 RID: 5635
		internal static object syncobj = new object();
	}
}
