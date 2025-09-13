using System;
using System.Linq;
using Engine;
using Engine.Serialization;
using SimpleJson;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020003AF RID: 943
	public class WorldPalette
	{
		// Token: 0x06001EFF RID: 7935 RVA: 0x00119B50 File Offset: 0x00117D50
		public WorldPalette()
		{
			this.Colors = WorldPalette.DefaultColors.ToArray<Color>();
			JsonObject obj = LanguageControl.KeyWords[base.GetType().Name] as JsonObject;
			JsonArray jsonArray = obj["Colors"] as JsonArray;
			this.Names = new string[jsonArray.Count];
			int i = 0;
			foreach (object iyt in jsonArray)
			{
				this.Names[i++] = iyt.ToString();
			}
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00119C00 File Offset: 0x00117E00
		public WorldPalette(ValuesDictionary valuesDictionary)
		{
			string[] array = valuesDictionary.GetValue<string>("Colors", new string(';', 15)).Split(new char[]
			{
				';'
			});
			if (array.Length != 16)
			{
				throw new InvalidOperationException(LanguageControl.Get(base.GetType().Name, 0));
			}
			this.Colors = array.Select(delegate(string s, int i)
			{
				if (string.IsNullOrEmpty(s))
				{
					return WorldPalette.DefaultColors[i];
				}
				return HumanReadableConverter.ConvertFromString<Color>(s);
			}).ToArray<Color>();
			string[] array2 = valuesDictionary.GetValue<string>("Names", new string(';', 15)).Split(new char[]
			{
				';'
			});
			if (array2.Length != 16)
			{
				throw new InvalidOperationException(LanguageControl.Get(base.GetType().Name, 1));
			}
			this.Names = array2.Select(delegate(string s, int i)
			{
				if (string.IsNullOrEmpty(s))
				{
					return LanguageControl.GetWorldPalette(i);
				}
				return s;
			}).ToArray<string>();
			string[] names = this.Names;
			for (int num = 0; num < names.Length; num++)
			{
				if (!WorldPalette.VerifyColorName(names[num]))
				{
					throw new InvalidOperationException(LanguageControl.Get(base.GetType().Name, 2));
				}
			}
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00119D30 File Offset: 0x00117F30
		public ValuesDictionary Save()
		{
			ValuesDictionary valuesDictionary = new ValuesDictionary();
			string value = string.Join(";", this.Colors.Select(delegate(Color c, int i)
			{
				if (c == WorldPalette.DefaultColors[i])
				{
					return string.Empty;
				}
				return HumanReadableConverter.ConvertToString(c);
			}));
			string value2 = string.Join(";", this.Names.Select(delegate(string n, int i)
			{
				if (n == LanguageControl.Get(base.GetType().Name, i))
				{
					return string.Empty;
				}
				return n;
			}));
			valuesDictionary.SetValue<string>("Colors", value);
			valuesDictionary.SetValue<string>("Names", value2);
			return valuesDictionary;
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x00119DB3 File Offset: 0x00117FB3
		public void CopyTo(WorldPalette palette)
		{
			palette.Colors = this.Colors.ToArray<Color>();
			palette.Names = this.Names.ToArray<string>();
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00119DD8 File Offset: 0x00117FD8
		public static bool VerifyColorName(string name)
		{
			if (name.Length < 1 || name.Length > 16)
			{
				return false;
			}
			foreach (char c in name)
			{
				if (!char.IsLetterOrDigit(c) && c != '-' && c != ' ')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04001597 RID: 5527
		public const int MaxColors = 16;

		// Token: 0x04001598 RID: 5528
		public const int MaxNameLength = 16;

		// Token: 0x04001599 RID: 5529
		public static readonly Color[] DefaultColors = new Color[]
		{
			new Color(255, 255, 255),
			new Color(181, 255, 255),
			new Color(255, 181, 255),
			new Color(160, 181, 255),
			new Color(255, 240, 160),
			new Color(181, 255, 181),
			new Color(255, 181, 160),
			new Color(181, 181, 181),
			new Color(112, 112, 112),
			new Color(32, 112, 112),
			new Color(112, 32, 112),
			new Color(26, 52, 128),
			new Color(87, 54, 31),
			new Color(24, 116, 24),
			new Color(136, 32, 32),
			new Color(24, 24, 24)
		};

		// Token: 0x0400159A RID: 5530
		public Color[] Colors;

		// Token: 0x0400159B RID: 5531
		public string[] Names;
	}
}
