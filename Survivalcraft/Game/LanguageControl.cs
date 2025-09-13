using System;
using System.Collections.Generic;
using System.IO;
using Engine;
using SimpleJson;

namespace Game
{
	// Token: 0x02000156 RID: 342
	public static class LanguageControl
	{
		// Token: 0x060006AC RID: 1708 RVA: 0x000297D8 File Offset: 0x000279D8
		public static void Initialize(string languageType)
		{
			LanguageControl.Ok = null;
			LanguageControl.Cancel = null;
			LanguageControl.None = null;
			LanguageControl.Nothing = null;
			LanguageControl.Error = null;
			LanguageControl.On = null;
			LanguageControl.Off = null;
			LanguageControl.Disable = null;
			LanguageControl.Enable = null;
			LanguageControl.Warning = null;
			LanguageControl.Back = null;
			LanguageControl.Allowed = null;
			LanguageControl.NAllowed = null;
			LanguageControl.Unknown = null;
			LanguageControl.Yes = null;
			LanguageControl.No = null;
			LanguageControl.Unavailable = null;
			LanguageControl.Exists = null;
			LanguageControl.Success = null;
			LanguageControl.Delete = null;
			LanguageControl.KeyWords.Clear();
			ModsManager.SetConfig("Language", languageType);
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00029874 File Offset: 0x00027A74
		public static void loadJson(Stream stream, string id)
		{
			try
			{
				string txt = new StreamReader(stream).ReadToEnd();
				if (txt.Length > 0)
				{
					JsonObject newJsonObject = SimpleJson.DeserializeObject(txt) as JsonObject;
					if (LanguageControl.KeyWords == null)
					{
						LanguageControl.KeyWords = newJsonObject;
					}
					else
					{
						LanguageControl.MergeJsonObject(LanguageControl.KeyWords, newJsonObject);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Error("加载语言文件时出错: " + ex.Message);
			}
			finally
			{
				if (LanguageControl.Ok == null)
				{
					LanguageControl.Ok = LanguageControl.Get(new string[]
					{
						"Usual",
						"ok"
					});
				}
				if (LanguageControl.Cancel == null)
				{
					LanguageControl.Cancel = LanguageControl.Get(new string[]
					{
						"Usual",
						"cancel"
					});
				}
				if (LanguageControl.None == null)
				{
					LanguageControl.None = LanguageControl.Get(new string[]
					{
						"Usual",
						"none"
					});
				}
				if (LanguageControl.Nothing == null)
				{
					LanguageControl.Nothing = LanguageControl.Get(new string[]
					{
						"Usual",
						"nothing"
					});
				}
				if (LanguageControl.Error == null)
				{
					LanguageControl.Error = LanguageControl.Get(new string[]
					{
						"Usual",
						"error"
					});
				}
				if (LanguageControl.On == null)
				{
					LanguageControl.On = LanguageControl.Get(new string[]
					{
						"Usual",
						"on"
					});
				}
				if (LanguageControl.Off == null)
				{
					LanguageControl.Off = LanguageControl.Get(new string[]
					{
						"Usual",
						"off"
					});
				}
				if (LanguageControl.Disable == null)
				{
					LanguageControl.Disable = LanguageControl.Get(new string[]
					{
						"Usual",
						"disable"
					});
				}
				if (LanguageControl.Enable == null)
				{
					LanguageControl.Enable = LanguageControl.Get(new string[]
					{
						"Usual",
						"enable"
					});
				}
				if (LanguageControl.Warning == null)
				{
					LanguageControl.Warning = LanguageControl.Get(new string[]
					{
						"Usual",
						"warning"
					});
				}
				if (LanguageControl.Back == null)
				{
					LanguageControl.Back = LanguageControl.Get(new string[]
					{
						"Usual",
						"back"
					});
				}
				if (LanguageControl.Allowed == null)
				{
					LanguageControl.Allowed = LanguageControl.Get(new string[]
					{
						"Usual",
						"allowed"
					});
				}
				if (LanguageControl.NAllowed == null)
				{
					LanguageControl.NAllowed = LanguageControl.Get(new string[]
					{
						"Usual",
						"not allowed"
					});
				}
				if (LanguageControl.Unknown == null)
				{
					LanguageControl.Unknown = LanguageControl.Get(new string[]
					{
						"Usual",
						"unknown"
					});
				}
				if (LanguageControl.Yes == null)
				{
					LanguageControl.Yes = LanguageControl.Get(new string[]
					{
						"Usual",
						"yes"
					});
				}
				if (LanguageControl.No == null)
				{
					LanguageControl.No = LanguageControl.Get(new string[]
					{
						"Usual",
						"no"
					});
				}
				if (LanguageControl.Unavailable == null)
				{
					LanguageControl.Unavailable = LanguageControl.Get(new string[]
					{
						"Usual",
						"Unavailable"
					});
				}
				if (LanguageControl.Exists == null)
				{
					LanguageControl.Exists = LanguageControl.Get(new string[]
					{
						"Usual",
						"exist"
					});
				}
				if (LanguageControl.Success == null)
				{
					LanguageControl.Success = LanguageControl.Get(new string[]
					{
						"Usual",
						"success"
					});
				}
				if (LanguageControl.Delete == null)
				{
					LanguageControl.Success = LanguageControl.Get(new string[]
					{
						"Usual",
						"delete"
					});
				}
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00029C20 File Offset: 0x00027E20
		private static void MergeJsonObject(JsonObject oldObject, JsonObject newObject)
		{
			if (oldObject == null || newObject == null)
			{
				return;
			}
			foreach (KeyValuePair<string, object> newChild in newObject)
			{
				if (oldObject.ContainsKey(newChild.Key))
				{
					object oldChild = oldObject[newChild.Key];
					JsonObject oldJsonObject = oldChild as JsonObject;
					if (oldJsonObject != null)
					{
						JsonObject newJsonObject = newChild.Value as JsonObject;
						if (newJsonObject != null)
						{
							LanguageControl.MergeJsonObject(oldJsonObject, newJsonObject);
							continue;
						}
					}
					JsonArray oldJsonArray = oldChild as JsonArray;
					if (oldJsonArray != null)
					{
						JsonArray newJsonArray = newChild.Value as JsonArray;
						if (newJsonArray != null)
						{
							LanguageControl.MergeJsonArray(oldJsonArray, newJsonArray);
							continue;
						}
					}
					oldObject[newChild.Key] = newChild.Value;
				}
				else
				{
					oldObject.Add(newChild.Key, newChild.Value);
				}
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00029D04 File Offset: 0x00027F04
		private static void MergeJsonArray(JsonArray oldArray, JsonArray newArray)
		{
			if (newArray.Count >= oldArray.Count)
			{
				oldArray.Clear();
				using (List<object>.Enumerator enumerator = newArray.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object item = enumerator.Current;
						oldArray.Add(item);
					}
					return;
				}
			}
			for (int i = 0; i < newArray.Count; i++)
			{
				oldArray[i] = newArray[i];
			}
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00029D88 File Offset: 0x00027F88
		public static void loadJsonLogic(JsonObject node, object obj)
		{
			if (obj is JsonObject)
			{
				JsonObject jsonobj = obj as JsonObject;
				using (IEnumerator<KeyValuePair<string, object>> enumerator = jsonobj.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, object> item = enumerator.Current;
						if (item.Value is string)
						{
							if (node.ContainsKey(item.Key))
							{
								node[item.Key] = item.Value;
							}
							else
							{
								node.Add(item.Key, item.Value);
							}
						}
						else if (node.ContainsKey(item.Key))
						{
							LanguageControl.loadJsonLogic(node[item.Key] as JsonObject, item.Value);
						}
						else
						{
							node.Add(item.Key, item.Value);
						}
					}
					return;
				}
			}
			if (obj is JsonArray)
			{
				JsonArray jsonArray = obj as JsonArray;
				for (int i = 0; i < jsonArray.Count; i++)
				{
					if (jsonArray[i] is string)
					{
						if (node.ContainsKey(i.ToString()))
						{
							node[i.ToString()] = jsonArray[i];
						}
						else
						{
							node.Add(i.ToString(), jsonArray[i]);
						}
					}
					else
					{
						JsonObject keys = new JsonObject();
						if (node.ContainsKey(i.ToString()))
						{
							node[i.ToString()] = keys;
						}
						else
						{
							node.Add(i.ToString(), jsonArray[i]);
						}
						LanguageControl.loadJsonLogic(keys, jsonArray[i]);
					}
				}
			}
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00029F34 File Offset: 0x00028134
		public static string LName()
		{
			return ModsManager.Configs["Language"];
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00029F45 File Offset: 0x00028145
		public static string Get(string className, int key)
		{
			return LanguageControl.Get(new string[]
			{
				className,
				key.ToString()
			});
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00029F60 File Offset: 0x00028160
		public static string AutoGet(object className, int key)
		{
			return LanguageControl.Get(new string[]
			{
				className.GetType().Name,
				key.ToString()
			});
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00029F85 File Offset: 0x00028185
		public static string GetWorldPalette(int index)
		{
			return LanguageControl.Get(new string[]
			{
				"WorldPalette",
				"Colors",
				index.ToString()
			});
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00029FAC File Offset: 0x000281AC
		public static string Get(params string[] key)
		{
			bool r;
			return LanguageControl.Get(out r, key);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00029FC4 File Offset: 0x000281C4
		public static string Get(out bool r, params string[] key)
		{
			r = false;
			JsonObject obj = LanguageControl.KeyWords;
			JsonArray arr = null;
			for (int i = 0; i < key.Length; i++)
			{
				bool flag = false;
				object obj3;
				if (arr != null)
				{
					int p;
					int.TryParse(key[i], out p);
					object obj2 = arr[p];
					JsonObject jo = obj2 as JsonObject;
					if (jo != null)
					{
						obj = jo;
						arr = null;
						flag = true;
					}
					else
					{
						JsonArray ja = obj2 as JsonArray;
						if (ja == null)
						{
							r = true;
							return obj2.ToString();
						}
						obj = null;
						arr = ja;
						flag = true;
					}
				}
				else if (obj.TryGetValue(key[i], out obj3))
				{
					JsonObject jo2 = obj3 as JsonObject;
					if (jo2 != null)
					{
						obj = jo2;
						arr = null;
						flag = true;
					}
					else
					{
						JsonArray ja2 = obj3 as JsonArray;
						if (ja2 == null)
						{
							r = true;
							return obj3.ToString();
						}
						obj = null;
						arr = ja2;
						flag = true;
					}
				}
				if (!flag)
				{
					return key[i];
				}
			}
			string str = "";
			foreach (string s in key)
			{
				str = str + s + ":";
			}
			return str;
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x0002A0C4 File Offset: 0x000282C4
		public static string GetBlock(string blockName, string prop)
		{
			string result;
			LanguageControl.TryGetBlock(blockName, prop, out result);
			return result;
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x0002A0DC File Offset: 0x000282DC
		public static bool TryGetBlock(string blockName, string prop, out string result)
		{
			string[] nm = blockName.Split(new char[]
			{
				':'
			}, StringSplitOptions.None);
			bool r;
			result = LanguageControl.Get(out r, new string[]
			{
				"Blocks",
				(nm.Length < 2) ? (blockName + ":0") : blockName,
				prop
			});
			if (!r)
			{
				result = LanguageControl.Get(out r, new string[]
				{
					"Blocks",
					nm[0] + ":0",
					prop
				});
			}
			return r;
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0002A15D File Offset: 0x0002835D
		public static string GetContentWidgets(string name, string prop)
		{
			return LanguageControl.Get(new string[]
			{
				"ContentWidgets",
				name,
				prop
			});
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002A17A File Offset: 0x0002837A
		public static string GetContentWidgets(string name, int pos)
		{
			return LanguageControl.Get(new string[]
			{
				"ContentWidgets",
				name,
				pos.ToString()
			});
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0002A19D File Offset: 0x0002839D
		public static string GetDatabase(string name, string prop)
		{
			return LanguageControl.Get(new string[]
			{
				"Database",
				name,
				prop
			});
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0002A1BA File Offset: 0x000283BA
		public static string GetFireworks(string name, string prop)
		{
			return LanguageControl.Get(new string[]
			{
				"FireworksBlock",
				name,
				prop
			});
		}

		// Token: 0x04000331 RID: 817
		public static JsonObject KeyWords = new JsonObject();

		// Token: 0x04000332 RID: 818
		public static string Ok = null;

		// Token: 0x04000333 RID: 819
		public static string Cancel = null;

		// Token: 0x04000334 RID: 820
		public static string None = null;

		// Token: 0x04000335 RID: 821
		public static string Nothing = null;

		// Token: 0x04000336 RID: 822
		public static string Error = null;

		// Token: 0x04000337 RID: 823
		public static string On = null;

		// Token: 0x04000338 RID: 824
		public static string Off = null;

		// Token: 0x04000339 RID: 825
		public static string Disable = null;

		// Token: 0x0400033A RID: 826
		public static string Enable = null;

		// Token: 0x0400033B RID: 827
		public static string Warning = null;

		// Token: 0x0400033C RID: 828
		public static string Back = null;

		// Token: 0x0400033D RID: 829
		public static string Allowed = null;

		// Token: 0x0400033E RID: 830
		public static string NAllowed = null;

		// Token: 0x0400033F RID: 831
		public static string Unknown = null;

		// Token: 0x04000340 RID: 832
		public static string Yes = null;

		// Token: 0x04000341 RID: 833
		public static string No = null;

		// Token: 0x04000342 RID: 834
		public static string Unavailable = null;

		// Token: 0x04000343 RID: 835
		public static string Exists = null;

		// Token: 0x04000344 RID: 836
		public static string Success = null;

		// Token: 0x04000345 RID: 837
		public static string Delete = null;

		// Token: 0x04000346 RID: 838
		public static List<string> LanguageTypes = new List<string>();
	}
}
