using System;
using System.IO;
using System.Text.RegularExpressions;
using Engine;

namespace Game
{
	// Token: 0x02000152 RID: 338
	public class ShaderCodeManager
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x000277DC File Offset: 0x000259DC
		public static string GetFast(string fname)
		{
			string shaderText = string.Empty;
			string[] parameters = fname.Split(new char[]
			{
				'.'
			});
			if (parameters.Length > 1)
			{
				shaderText = ModsManager.GetInPakOrStorageFile<string>(parameters[0], "." + parameters[1]);
			}
			return shaderText;
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00027820 File Offset: 0x00025A20
		public static string Get(string fname)
		{
			string shaderText = string.Empty;
			return ShaderCodeManager.GetIncludeText(shaderText, fname, false);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00027840 File Offset: 0x00025A40
		public static string GetExternal(string fname)
		{
			string shaderText = string.Empty;
			return ShaderCodeManager.GetIncludeText(shaderText, fname, true);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00027860 File Offset: 0x00025A60
		public static string GetIncludeText(string shaderText, string includefname, bool external)
		{
			string includeText = string.Empty;
			string shaderTextTemp = string.Empty;
			try
			{
				if (external)
				{
					string path = "app:/";
					Stream stream = Storage.OpenFile(Storage.CombinePaths(new string[]
					{
						path,
						includefname
					}), OpenFileMode.Read);
					StreamReader streamReader = new StreamReader(stream);
					shaderTextTemp = streamReader.ReadToEnd();
				}
				else if (includefname.Contains(".txt"))
				{
					includefname = includefname.Split(new char[]
					{
						'.'
					})[0];
					shaderTextTemp = ContentManager.Get<string>(includefname, null);
				}
				else
				{
					shaderTextTemp = ShaderCodeManager.GetFast(includefname);
				}
				if (shaderTextTemp == string.Empty)
				{
					return string.Empty;
				}
				shaderTextTemp = shaderTextTemp.Replace("\n", "$");
				string[] lines = shaderTextTemp.Split(new char[]
				{
					'$'
				}, StringSplitOptions.RemoveEmptyEntries);
				int i = 0;
				while (i < lines.Length)
				{
					lines[i] = lines[i].Trim();
					if (!lines[i].StartsWith("//"))
					{
						goto IL_11F;
					}
					string text = lines[i].Substring(2).TrimStart(Array.Empty<char>());
					if (!text.StartsWith("<") || !text.EndsWith("/>"))
					{
						goto IL_11F;
					}
					includeText = includeText + lines[i] + "\n";
					IL_1DD:
					i++;
					continue;
					IL_11F:
					string[] arline = lines[i].Replace("//", "$").Split(new char[]
					{
						'$'
					});
					if (arline.Length != 0)
					{
						lines[i] = arline[0];
					}
					if (lines[i].StartsWith("#include"))
					{
						Regex regex = new Regex("\"[^\"]*\"");
						string fname = regex.Match(lines[i]).Value.Replace("\"", "");
						includeText += ShaderCodeManager.GetIncludeText(shaderText, fname, external);
						goto IL_1DD;
					}
					includeText = includeText + lines[i].Replace("highp", "").Replace("lowp", "").Replace("mediump", "") + "\n";
					goto IL_1DD;
				}
				shaderText += includeText;
			}
			catch
			{
			}
			return shaderText;
		}
	}
}
