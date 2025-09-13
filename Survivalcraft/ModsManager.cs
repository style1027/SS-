using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Engine;
using Game;
using SimpleJson;
using XmlUtilities;

// Token: 0x02000002 RID: 2
public static class ModsManager
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
	public static bool GetModEntity(string packagename, out ModEntity modEntity)
	{
		modEntity = ModsManager.ModList.Find((ModEntity px) => px.modInfo.PackageName == packagename);
		return modEntity != null;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000207F File Offset: 0x0000027F
	public static bool GetAllowContinue()
	{
		return ModsManager.AllowContinue;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002088 File Offset: 0x00000288
	internal static void Reboot()
	{
		SettingsManager.SaveSettings();
		SettingsManager.LoadSettings();
		foreach (ModEntity mod in ModsManager.ModList)
		{
			mod.Dispose();
		}
		ScreensManager.SwitchScreen("Loading", Array.Empty<object>());
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000020F4 File Offset: 0x000002F4
	public static void HookAction(string HookName, Func<ModLoader, bool> action)
	{
		ModsManager.ModHook modHook;
		if (ModsManager.ModHooks.TryGetValue(HookName, out modHook))
		{
			foreach (ModLoader modLoader in modHook.Loaders.Keys)
			{
				if (action(modLoader))
				{
					break;
				}
			}
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002160 File Offset: 0x00000360
	public static void RegisterHook(string HookName, ModLoader modLoader)
	{
		ModsManager.ModHook modHook;
		if (!ModsManager.ModHooks.TryGetValue(HookName, out modHook))
		{
			modHook = new ModsManager.ModHook(HookName);
			ModsManager.ModHooks.Add(HookName, modHook);
		}
		modHook.Add(modLoader);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002198 File Offset: 0x00000398
	public static void DisableHook(ModLoader from, string HookName, string packageName, string reason)
	{
		ModEntity modEntity = ModsManager.ModList.Find((ModEntity p) => p.modInfo.PackageName == packageName);
		ModsManager.ModHook modHook;
		if (ModsManager.ModHooks.TryGetValue(HookName, out modHook))
		{
			modHook.Disable(from, modEntity.Loader, reason);
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x000021E6 File Offset: 0x000003E6
	public static T GetInPakOrStorageFile<T>(string filepath, string suffix = ".txt") where T : class
	{
		return ContentManager.Get<T>(filepath, suffix);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000021F0 File Offset: 0x000003F0
	public static T DeserializeJson<T>(string text) where T : class
	{
		JsonObject obj = (JsonObject)SimpleJson.DeserializeObject(text, typeof(JsonObject));
		T outobj = Activator.CreateInstance(typeof(T)) as T;
		Type outtype = outobj.GetType();
		foreach (KeyValuePair<string, object> c in obj)
		{
			FieldInfo field = outtype.GetField(c.Key, BindingFlags.Instance | BindingFlags.Public);
			if (!(field == null))
			{
				if (c.Value is JsonArray)
				{
					JsonArray jsonArray = c.Value as JsonArray;
					Type[] types = field.FieldType.GetGenericArguments();
					object list = Activator.CreateInstance(typeof(List<>).MakeGenericType(types));
					foreach (object item in jsonArray)
					{
						Type type = list.GetType();
						MethodInfo methodInfo = type.GetMethod("Add");
						if (types.Length == 1)
						{
							Type t = types[0];
							string tn = t.Name.ToLower();
							if (!(tn == "int32"))
							{
								if (!(tn == "int64"))
								{
									if (!(tn == "single"))
									{
										if (!(tn == "double"))
										{
											if (!(tn == "bool"))
											{
												JsonObject jo = item as JsonObject;
												if (jo != null)
												{
													object o = Activator.CreateInstance(t);
													foreach (FieldInfo f in t.GetFields())
													{
														object v;
														if (jo.TryGetValue(f.Name, out v))
														{
															f.SetValue(o, v);
														}
													}
													methodInfo.Invoke(list, new object[]
													{
														o
													});
												}
											}
											else
											{
												bool r4;
												bool.TryParse(item.ToString(), out r4);
												methodInfo.Invoke(list, new object[]
												{
													r4
												});
											}
										}
										else
										{
											double r5;
											double.TryParse(item.ToString(), out r5);
											methodInfo.Invoke(list, new object[]
											{
												r5
											});
										}
									}
									else
									{
										float r6;
										float.TryParse(item.ToString(), out r6);
										methodInfo.Invoke(list, new object[]
										{
											r6
										});
									}
								}
								else
								{
									long r7;
									long.TryParse(item.ToString(), out r7);
									methodInfo.Invoke(list, new object[]
									{
										r7
									});
								}
							}
							else
							{
								int r8;
								int.TryParse(item.ToString(), out r8);
								methodInfo.Invoke(list, new object[]
								{
									r8
								});
							}
						}
					}
					if (list != null)
					{
						field.SetValue(outobj, list);
					}
				}
				else
				{
					field.SetValue(outobj, c.Value);
				}
			}
		}
		return outobj;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002530 File Offset: 0x00000730
	public static void SaveModSettings(XElement xElement)
	{
		foreach (ModEntity modEntity in ModsManager.ModList)
		{
			modEntity.SaveSettings(xElement);
		}
		using (Stream stream = Storage.OpenFile("app:/ModSettings.xml", OpenFileMode.Create))
		{
			XmlUtils.SaveXmlToStream(xElement, stream, null, true);
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000025B0 File Offset: 0x000007B0
	public static void SaveSettings(XElement xElement)
	{
		XElement element = new XElement("Configs");
		foreach (KeyValuePair<string, string> c in ModsManager.Configs)
		{
			element.SetAttributeValue(c.Key, c.Value);
		}
		xElement.Add(element);
		XElement saveConnects = new XElement("SaveConnects");
		foreach (NetPlayScreen.Connect connect in ModsManager.SaveConnects)
		{
			XElement lc = XmlUtils.AddElement(saveConnects, "SaveConnects");
			lc.SetAttributeValue("IP", connect.ip);
			lc.SetAttributeValue("Name", connect.name);
			lc.SetAttributeValue("Pass", connect.savedPassword);
		}
		xElement.Add(saveConnects);
		XElement collectConnects = new XElement("CollectConnects");
		foreach (NetPlayScreen.Connect connect2 in ModsManager.CollectConnects)
		{
			XElement lc2 = XmlUtils.AddElement(collectConnects, "CollectConnects");
			lc2.SetAttributeValue("IP", connect2.ip);
			lc2.SetAttributeValue("Name", connect2.name);
			lc2.SetAttributeValue("Pass", connect2.savedPassword);
		}
		xElement.Add(collectConnects);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000277C File Offset: 0x0000097C
	public static void LoadSettings(XElement xElement)
	{
		ModsManager.SaveConnects.Clear();
		ModsManager.CollectConnects.Clear();
		XElement config = xElement.Element("Configs");
		if (config != null)
		{
			foreach (XAttribute c in config.Attributes())
			{
				if (!ModsManager.Configs.ContainsKey(c.Name.LocalName))
				{
					ModsManager.SetConfig(c.Name.LocalName, c.Value);
				}
			}
			ModsManager.ConfigLoaded = true;
		}
		XElement saveConnects = xElement.Element("SaveConnects");
		if (saveConnects != null)
		{
			foreach (XElement elem in saveConnects.Elements())
			{
				XAttribute xattribute = elem.Attribute("IP");
				string ip = (xattribute != null) ? xattribute.Value : null;
				XAttribute xattribute2 = elem.Attribute("Name");
				string name = (xattribute2 != null) ? xattribute2.Value : null;
				XAttribute xattribute3 = elem.Attribute("Pass");
				string passWd = (xattribute3 != null) ? xattribute3.Value : null;
				ModsManager.SaveConnects.Add(new NetPlayScreen.Connect
				{
					ip = ip,
					name = name,
					savedPassword = passWd
				});
			}
		}
		XElement collectConnects = xElement.Element("CollectConnects");
		if (collectConnects != null)
		{
			foreach (XElement elem2 in collectConnects.Elements())
			{
				XAttribute xattribute4 = elem2.Attribute("IP");
				string ip2 = (xattribute4 != null) ? xattribute4.Value : null;
				XAttribute xattribute5 = elem2.Attribute("Name");
				string name2 = (xattribute5 != null) ? xattribute5.Value : null;
				XAttribute xattribute6 = elem2.Attribute("Pass");
				string passWd2 = (xattribute6 != null) ? xattribute6.Value : null;
				ModsManager.CollectConnects.Add(new NetPlayScreen.Connect
				{
					ip = ip2,
					name = name2,
					savedPassword = passWd2
				});
			}
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000029DC File Offset: 0x00000BDC
	public static void LoadModSettings(XElement xElement)
	{
		foreach (ModEntity modEntity in ModsManager.ModList)
		{
			modEntity.LoadSettings(xElement);
		}
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002A30 File Offset: 0x00000C30
	public static void SetConfig(string key, string value)
	{
		ModsManager.Configs[key] = value;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002A40 File Offset: 0x00000C40
	public static string ImportMod(string name, Stream stream)
	{
		if (!Storage.DirectoryExists("app:/ModsCache"))
		{
			Storage.CreateDirectory("app:/ModsCache");
		}
		string path = Storage.CombinePaths(new string[]
		{
			"app:/ModsCache",
			name + ".netmod"
		});
		int num = 1;
		while (Storage.FileExists(path))
		{
			path = Storage.CombinePaths(new string[]
			{
				"app:/ModsCache",
				name + "(" + num.ToString() + ").netmod"
			});
			num++;
		}
		using (Stream fileStream = Storage.OpenFile(path, OpenFileMode.CreateOrOpen))
		{
			stream.CopyTo(fileStream);
		}
		DialogsManager.ShowDialog(null, new MessageDialog("Mod下载成功", "请到Mod管理器中进行手动安装，是否跳转", "前往", "返回", delegate(MessageDialogButton result)
		{
			if (result == MessageDialogButton.Button1)
			{
				ScreensManager.SwitchScreen("ModsManageContent", Array.Empty<object>());
			}
		}));
		return "Mod下载成功";
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002B34 File Offset: 0x00000D34
	public static void ModListAllDo(Action<ModEntity> entity)
	{
		for (int i = 0; i < ModsManager.ModList.Count; i++)
		{
			if (entity != null)
			{
				entity(ModsManager.ModList[i]);
			}
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002B6C File Offset: 0x00000D6C
	public static void Initialize()
	{
		if (!Storage.DirectoryExists(ModsManager.ModsPath))
		{
			Storage.CreateDirectory(ModsManager.ModsPath);
		}
		ModsManager.ModHooks.Clear();
		ModsManager.ModListAll.Clear();
		ModsManager.ModLoaders.Clear();
		ModsManager.SurvivalCraftModEntity = new SurvivalCraftModEntity();
		ModEntity FastDebug = new FastDebugModEntity();
		ModsManager.ModListAll.Add(ModsManager.SurvivalCraftModEntity);
		ModsManager.ModListAll.Add(FastDebug);
		ModsManager.GetScmods(ModsManager.ModsPath);
		List<ModInfo> ToDisable = new List<ModInfo>();
		ToDisable.AddRange(ModsManager.DisabledMods);
		ModsManager.DisabledMods.Clear();
		List<ModEntity> ToRemove = new List<ModEntity>();
		foreach (ModEntity modEntity in ModsManager.ModListAll)
		{
			ModInfo modInfo = modEntity.modInfo;
			if (modInfo == null)
			{
				LoadingScreen.Info("[" + modEntity.ModFilePath + "]缺少ModInfo文件，忽略加载");
			}
			ModInfo disabledmod = ToDisable.Find((ModInfo l) => l.PackageName == modInfo.PackageName);
			if (disabledmod != null && disabledmod.PackageName != ModsManager.SurvivalCraftModEntity.modInfo.PackageName && disabledmod.PackageName != FastDebug.modInfo.PackageName)
			{
				ToDisable.Add(modInfo);
				ToRemove.Add(modEntity);
			}
			else
			{
				List<ModEntity> modEntities = ModsManager.ModListAll.FindAll((ModEntity px) => px.modInfo.PackageName == modInfo.PackageName);
				if (modEntities.Count > 1)
				{
					ModsManager.AddException(new Exception("Multiple installed [" + modInfo.PackageName + "]"), false);
				}
			}
		}
		ModsManager.DisabledMods.Clear();
		foreach (ModInfo item in ToDisable)
		{
			ModsManager.DisabledMods.Add(item);
		}
		foreach (ModEntity item2 in ToRemove)
		{
			ModsManager.ModListAll.Remove(item2);
		}
		AppDomain.CurrentDomain.AssemblyResolve += ModsManager.CurrentDomain_AssemblyResolve;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002DFC File Offset: 0x00000FFC
	private static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
	{
		Assembly result;
		try
		{
			Assembly dll;
			if (ModsManager.Dlls.TryGetValue(args.Name, out dll))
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
			Log.Information("加载程序集" + args.Name + "失败:" + e.Message);
			throw;
		}
		return result;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002E5C File Offset: 0x0000105C
	public static void AddException(Exception e, bool AllowContinue_ = false)
	{
		LoadingScreen.Error(e.Message);
		ModsManager.AllowContinue = (!SettingsManager.DisplayLog || AllowContinue_);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002E7C File Offset: 0x0000107C
	public static void GetScmods(string path)
	{
		foreach (string item in Storage.ListFileNames(path))
		{
			string ms = Storage.GetExtension(item);
			string ks = Storage.CombinePaths(new string[]
			{
				path,
				item
			});
			using (Stream stream = Storage.OpenFile(ks, OpenFileMode.Read))
			{
				try
				{
					if (ms == ".netmod")
					{
						Stream keepOpenStream = ModsManager.GetDecipherStream(stream);
						ModEntity modEntity = new ModEntity(ks, ZipArchive.Open(keepOpenStream, true));
						if (modEntity.modInfo != null)
						{
							if (!string.IsNullOrEmpty(modEntity.modInfo.PackageName))
							{
								ModsManager.ModListAll.Add(modEntity);
							}
						}
					}
				}
				catch (Exception e)
				{
					ModsManager.AddException(e, false);
				}
			}
		}
		foreach (string dir in Storage.ListDirectoryNames(path))
		{
			ModsManager.GetScmods(Storage.CombinePaths(new string[]
			{
				path,
				dir
			}));
		}
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002FC4 File Offset: 0x000011C4
	public static string StreamToString(Stream stream)
	{
		stream.Seek(0L, SeekOrigin.Begin);
		return new StreamReader(stream).ReadToEnd();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002FDC File Offset: 0x000011DC
	public static byte[] StreamToBytes(Stream stream)
	{
		byte[] bytes = new byte[stream.Length];
		stream.Seek(0L, SeekOrigin.Begin);
		stream.Read(bytes, 0, bytes.Length);
		return bytes;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x0000300D File Offset: 0x0000120D
	public static string GetMd5(string input)
	{
		return ModsManager.GetMd5(Encoding.Default.GetBytes(input));
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00003020 File Offset: 0x00001220
	public static string GetMd5(byte[] input)
	{
		MD5 md5Hasher = MD5.Create();
		byte[] data = md5Hasher.ComputeHash(input);
		StringBuilder sBuilder = new StringBuilder();
		for (int i = 0; i < data.Length; i++)
		{
			sBuilder.Append(data[i].ToString("x2"));
		}
		return sBuilder.ToString();
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00003070 File Offset: 0x00001270
	public static bool FindElement(XElement xElement, Func<XElement, bool> func, out XElement elementout)
	{
		foreach (XElement element in xElement.Elements())
		{
			if (func(element))
			{
				elementout = element;
				return true;
			}
			XElement element2;
			if (ModsManager.FindElement(element, func, out element2))
			{
				elementout = element2;
				return true;
			}
		}
		elementout = null;
		return false;
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000030E0 File Offset: 0x000012E0
	public static bool FindElementByGuid(XElement xElement, string guid, out XElement elementout)
	{
		foreach (XElement element in xElement.Elements())
		{
			foreach (XAttribute xAttribute in element.Attributes())
			{
				if (xAttribute.Name.ToString() == "Guid" && xAttribute.Value == guid)
				{
					elementout = element;
					return true;
				}
			}
			XElement element2;
			if (ModsManager.FindElementByGuid(element, guid, out element2))
			{
				elementout = element2;
				return true;
			}
		}
		elementout = null;
		return false;
	}

	// Token: 0x0600001A RID: 26 RVA: 0x000031A8 File Offset: 0x000013A8
	public static bool HasAttribute(XElement element, Func<string, bool> func, out XAttribute xAttributeout)
	{
		foreach (XAttribute xAttribute in element.Attributes())
		{
			if (func(xAttribute.Name.LocalName))
			{
				xAttributeout = xAttribute;
				return true;
			}
		}
		xAttributeout = null;
		return false;
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00003210 File Offset: 0x00001410
	public static void CombineClo(XElement xElement, Stream cloorcr)
	{
		XElement MergeXml = XmlUtils.LoadXmlFromStream(cloorcr, Encoding.UTF8, true);
		using (IEnumerator<XElement> enumerator = MergeXml.Elements().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				XElement element = enumerator.Current;
				XAttribute attribute;
				XAttribute attribute2;
				if (ModsManager.HasAttribute(element, (string name) => name.StartsWith("new-"), out attribute))
				{
					XElement element3;
					XAttribute xAttribute;
					if (ModsManager.HasAttribute(element, (string name) => name == "Index", out xAttribute) && ModsManager.FindElement(xElement, (XElement ele) => element.Attribute("Index").Value == xAttribute.Value, out element3))
					{
						string[] px = attribute.Name.ToString().Split(new string[]
						{
							"new-"
						}, StringSplitOptions.RemoveEmptyEntries);
						if (px.Length == 1)
						{
							element3.SetAttributeValue(px[0], attribute.Value);
						}
					}
				}
				else if (ModsManager.HasAttribute(element, (string name) => name.StartsWith("r-"), out attribute2))
				{
					XElement element2;
					XAttribute xAttribute;
					if (ModsManager.HasAttribute(element, (string name) => name == "Index", out xAttribute) && ModsManager.FindElement(xElement, (XElement ele) => element.Attribute("Index").Value == xAttribute.Value, out element2))
					{
						element2.Remove();
						element.Remove();
					}
				}
				xElement.Add(MergeXml);
			}
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00003408 File Offset: 0x00001608
	public static void CombineCr(XElement xElement, Stream cloorcr)
	{
		XElement MergeXml = XmlUtils.LoadXmlFromStream(cloorcr, Encoding.UTF8, true);
		ModsManager.CombineCrLogic(xElement, MergeXml);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000342C File Offset: 0x0000162C
	public static void CombineCrLogic(XElement xElement, XElement needCombine)
	{
		using (IEnumerator<XElement> enumerator = needCombine.Elements().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				XElement element = enumerator.Current;
				XAttribute xAttribute;
				if (ModsManager.HasAttribute(element, (string name) => name == "Result", out xAttribute))
				{
					XAttribute attribute;
					if (ModsManager.HasAttribute(element, (string name) => name.StartsWith("new-"), out attribute))
					{
						string[] px = attribute.Name.ToString().Split(new string[]
						{
							"new-"
						}, StringSplitOptions.RemoveEmptyEntries);
						if (px.Length == 1)
						{
							string editName = px[0];
						}
						XElement element3;
						if (ModsManager.FindElement(xElement, delegate(XElement ele)
						{
							using (IEnumerator<XAttribute> enumerator2 = element.Attributes().GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									XAttribute xAttribute = enumerator2.Current;
									XAttribute attribute;
									if (!(xAttribute.Name == attribute.Name) && !ModsManager.HasAttribute(ele, (string tname) => tname == xAttribute.Name, out attribute))
									{
										return false;
									}
								}
							}
							return true;
						}, out element3) && px.Length == 1)
						{
							element3.SetAttributeValue(px[0], attribute.Value);
							element3.SetValue(element.Value);
						}
					}
					else
					{
						XAttribute attribute1;
						if (ModsManager.HasAttribute(element, (string name) => name.StartsWith("r-"), out attribute1))
						{
							XElement element2;
							if (ModsManager.FindElement(xElement, delegate(XElement ele)
							{
								using (IEnumerator<XAttribute> enumerator2 = element.Attributes().GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										XAttribute xAttribute = enumerator2.Current;
										XAttribute attribute2;
										if (!(xAttribute.Name == attribute1.Name) && !ModsManager.HasAttribute(ele, (string tname) => tname == xAttribute.Name, out attribute2))
										{
											return false;
										}
									}
								}
								return true;
							}, out element2))
							{
								element2.Remove();
								element.Remove();
							}
						}
						else
						{
							xElement.Add(element);
						}
					}
				}
				ModsManager.CombineCrLogic(xElement, element);
			}
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00003618 File Offset: 0x00001818
	public static void Modify(XElement source, XElement change)
	{
		XElement xElement;
		if (ModsManager.FindElement(source, (XElement item) => item.Name.LocalName == change.Name.LocalName && item.Attribute("Guid") != null && change.Attribute("Guid") != null && item.Attribute("Guid").Value == change.Attribute("Guid").Value, out xElement))
		{
			using (IEnumerator<XElement> enumerator = change.Elements().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					XElement xElement2 = enumerator.Current;
					ModsManager.Modify(xElement, xElement2);
				}
				return;
			}
		}
		if (change.Name.LocalName.StartsWith("Parameter") || change.Name.LocalName == "MemberComponentTemplate")
		{
			XElement x;
			if (ModsManager.FindElement(source, (XElement item) => item.Name.LocalName == change.Name.LocalName && item.Attribute("Name").Name == change.Attribute("Name").Name, out x))
			{
				Console.WriteLine(string.Concat(new string[]
				{
					"重复的参数",
					x.Name.LocalName,
					":",
					x.Attribute("Name").Value,
					"设置"
				}));
				return;
			}
			source.Add(change);
			return;
		}
		else
		{
			source.Add(change);
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00003748 File Offset: 0x00001948
	public static void CombineDataBase(XElement DataBaseXml, Stream Xdb)
	{
		XElement MergeXml = XmlUtils.LoadXmlFromStream(Xdb, Encoding.UTF8, true);
		XElement DataObjects = DataBaseXml.Element("DatabaseObjects");
		foreach (XElement element in MergeXml.Elements())
		{
			XAttribute attribute;
			if (ModsManager.HasAttribute(element, (string str) => str.Contains("new-"), out attribute))
			{
				XAttribute attribute2;
				XElement xElement;
				if (ModsManager.HasAttribute(element, (string str) => str == "Guid", out attribute2) && ModsManager.FindElementByGuid(DataObjects, attribute2.Value, out xElement))
				{
					string[] px = attribute.Name.ToString().Split(new string[]
					{
						"new-"
					}, StringSplitOptions.RemoveEmptyEntries);
					if (px.Length == 1)
					{
						xElement.SetAttributeValue(px[0], attribute.Value);
					}
				}
			}
			ModsManager.Modify(DataObjects, element);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x0000385C File Offset: 0x00001A5C
	private static Stream GetDecipherStream(Stream stream)
	{
		string HeadingCode = ModsManageContentScreen.HeadingCode;
		string HeadingCode2 = ModsManageContentScreen.HeadingCode2;
		MemoryStream keepOpenStream = new MemoryStream();
		byte[] buff = new byte[stream.Length];
		stream.Read(buff, 0, buff.Length);
		byte[] hc = Encoding.UTF8.GetBytes(HeadingCode);
		bool decipher = true;
		for (int i = 0; i < hc.Length; i++)
		{
			if (hc[i] != buff[i])
			{
				decipher = false;
				break;
			}
		}
		byte[] hc2 = Encoding.UTF8.GetBytes(HeadingCode2);
		bool decipher2 = true;
		for (int j = 0; j < hc2.Length; j++)
		{
			if (hc2[j] != buff[j])
			{
				decipher2 = false;
				break;
			}
		}
		if (decipher)
		{
			byte[] buff2 = new byte[buff.Length - hc.Length];
			for (int k = 0; k < buff2.Length; k++)
			{
				buff2[k] = buff[buff.Length - 1 - k];
			}
			keepOpenStream.Write(buff2, 0, buff2.Length);
			keepOpenStream.Flush();
		}
		else if (decipher2)
		{
			byte[] buff3 = new byte[buff.Length - hc2.Length];
			int l = 0;
			int t = 0;
			int m = (buff3.Length + 1) / 2;
			for (int n = 0; n < buff3.Length; n++)
			{
				if (n % 2 == 0)
				{
					buff3[n] = buff[hc2.Length + l];
					l++;
				}
				else
				{
					buff3[n] = buff[hc2.Length + m + t];
					t++;
				}
			}
			keepOpenStream.Write(buff3, 0, buff3.Length);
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

	// Token: 0x04000001 RID: 1
	public const string APIVersion = "1.42";

	// Token: 0x04000002 RID: 2
	public const string SCVersion = "2.4.40.6";

	// Token: 0x04000003 RID: 3
	public const int Apiv = 3;

	// Token: 0x04000004 RID: 4
	public const string ExternelPath = "app:";

	// Token: 0x04000005 RID: 5
	public const string UserDataPath = "app:/UserId.dat";

	// Token: 0x04000006 RID: 6
	public const string CharacterSkinsDirectoryName = "app:/CharacterSkins";

	// Token: 0x04000007 RID: 7
	public const string FurniturePacksDirectoryName = "app:/FurniturePacks";

	// Token: 0x04000008 RID: 8
	public const string BlockTexturesDirectoryName = "app:/TexturePacks";

	// Token: 0x04000009 RID: 9
	public const string WorldsDirectoryName = "app:/Worlds";

	// Token: 0x0400000A RID: 10
	public const string CommunityContentCachePath = "app:CommunityContentCache.xml";

	// Token: 0x0400000B RID: 11
	public const string ModsSetPath = "app:/ModSettings.xml";

	// Token: 0x0400000C RID: 12
	public const string SettingPath = "app:/Settings.xml";

	// Token: 0x0400000D RID: 13
	public const string ModCachePath = "app:/ModsCache";

	// Token: 0x0400000E RID: 14
	public const string LogPath = "app:/Bugs";

	// Token: 0x0400000F RID: 15
	public const bool IsAndroid = false;

	// Token: 0x04000010 RID: 16
	public static string ModsPath = "app:/NetMods";

	// Token: 0x04000011 RID: 17
	public static string path;

	// Token: 0x04000012 RID: 18
	internal static ModEntity SurvivalCraftModEntity;

	// Token: 0x04000013 RID: 19
	internal static bool ConfigLoaded = false;

	// Token: 0x04000014 RID: 20
	public static List<NetPlayScreen.Connect> SaveConnects = new List<NetPlayScreen.Connect>();

	// Token: 0x04000015 RID: 21
	public static List<NetPlayScreen.Connect> CollectConnects = new List<NetPlayScreen.Connect>();

	// Token: 0x04000016 RID: 22
	public static List<NetPlayScreen.Connect> OnlineConnects = new List<NetPlayScreen.Connect>();

	// Token: 0x04000017 RID: 23
	private static bool AllowContinue = true;

	// Token: 0x04000018 RID: 24
	public static Dictionary<string, string> Configs = new Dictionary<string, string>();

	// Token: 0x04000019 RID: 25
	public static List<ModEntity> ModListAll = new List<ModEntity>();

	// Token: 0x0400001A RID: 26
	public static List<ModEntity> ModList = new List<ModEntity>();

	// Token: 0x0400001B RID: 27
	public static List<ModLoader> ModLoaders = new List<ModLoader>();

	// Token: 0x0400001C RID: 28
	public static List<ModInfo> DisabledMods = new List<ModInfo>();

	// Token: 0x0400001D RID: 29
	public static Dictionary<string, ModsManager.ModHook> ModHooks = new Dictionary<string, ModsManager.ModHook>();

	// Token: 0x0400001E RID: 30
	public static Dictionary<string, Assembly> Dlls = new Dictionary<string, Assembly>();

	// Token: 0x020004AC RID: 1196
	public class ModSettings
	{
		// Token: 0x04001BBB RID: 7099
		public string languageType;
	}

	// Token: 0x020004AD RID: 1197
	public class ModHook
	{
		// Token: 0x060029B8 RID: 10680 RVA: 0x00153A76 File Offset: 0x00151C76
		public ModHook(string name)
		{
			this.HookName = name;
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00153A9C File Offset: 0x00151C9C
		public void Add(ModLoader modLoader)
		{
			bool flag;
			if (!this.Loaders.TryGetValue(modLoader, out flag))
			{
				this.Loaders.Add(modLoader, true);
			}
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x00153AC8 File Offset: 0x00151CC8
		public void Remove(ModLoader modLoader)
		{
			bool flag;
			if (this.Loaders.TryGetValue(modLoader, out flag))
			{
				this.Loaders.Remove(modLoader);
			}
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x00153AF4 File Offset: 0x00151CF4
		public void Disable(ModLoader from, ModLoader toDisable, string reason)
		{
			bool flag;
			string text;
			if (this.Loaders.TryGetValue(toDisable, out flag) && !this.DisableReason.TryGetValue(from, out text))
			{
				this.DisableReason.Add(from, reason);
			}
		}

		// Token: 0x04001BBC RID: 7100
		public string HookName;

		// Token: 0x04001BBD RID: 7101
		public Dictionary<ModLoader, bool> Loaders = new Dictionary<ModLoader, bool>();

		// Token: 0x04001BBE RID: 7102
		public Dictionary<ModLoader, string> DisableReason = new Dictionary<ModLoader, string>();
	}
}
