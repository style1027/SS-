using System;
using System.Text.RegularExpressions;
using Engine.Serialization;

namespace TemplatesDatabase
{
	// Token: 0x02000006 RID: 6
	public struct ProceduralValue
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003304 File Offset: 0x00001504
		public object Parse(DatabaseObject context)
		{
			Match match = ProceduralValue.m_regEx.Match(this.Procedure);
			if (!match.Success || match.Length != this.Procedure.Length)
			{
				return ProceduralValue.m_regEx.Replace(this.Procedure, delegate(Match m)
				{
					string value2 = m.Groups[1].Value;
					DatabaseObject databaseObject2 = ProceduralValue.ResolveReference(context, value2);
					if (databaseObject2 == null)
					{
						return "%'" + value2 + "' not found%";
					}
					if (!databaseObject2.Type.SupportsValue)
					{
						return databaseObject2.Name;
					}
					return HumanReadableConverter.ConvertToString(databaseObject2.Value);
				});
			}
			string value = match.Groups[1].Value;
			DatabaseObject databaseObject = ProceduralValue.ResolveReference(context, value);
			if (databaseObject == null)
			{
				return "%'" + value + "' not found%";
			}
			if (databaseObject.Type.SupportsValue)
			{
				return databaseObject.Value;
			}
			return databaseObject.Name;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000033B4 File Offset: 0x000015B4
		public static DatabaseObject ResolveReference(DatabaseObject context, string reference)
		{
			if (reference.Length == 36 && reference[8] == '-' && reference[13] == '-' && reference[18] == '-' && reference[23] == '-')
			{
				Guid guid = new Guid(reference);
				return context.Database.FindDatabaseObject(guid, null, false);
			}
			if (reference.Contains("/") || reference.Contains(".") || reference.Contains("^"))
			{
				string[] array = reference.Split(new char[]
				{
					'/'
				}, StringSplitOptions.RemoveEmptyEntries);
				int num = 0;
				while (context != null && num < array.Length)
				{
					string text = array[num];
					if (!(text == "."))
					{
						if (text == "..")
						{
							context = context.NestingParent;
						}
						else if (text.StartsWith("..."))
						{
							string text2 = text.Substring(3);
							if (string.IsNullOrEmpty(text2))
							{
								context = context.NestingRoot;
							}
							else
							{
								while (context != null)
								{
									if (!(context.Type.Name != text2))
									{
										break;
									}
									context = context.NestingParent;
								}
							}
						}
						else if (text == "^^")
						{
							context = context.EffectiveInheritanceParent;
						}
						else
						{
							if (!text.StartsWith("^^^"))
							{
								return context.FindEffectiveNestedChild(text, null, true, false);
							}
							string text3 = text.Substring(3);
							if (string.IsNullOrEmpty(text3))
							{
								context = context.EffectiveInheritanceRoot;
							}
							else
							{
								while (context != null && context.Type.Name != text3)
								{
									context = context.EffectiveInheritanceParent;
								}
							}
						}
					}
					num++;
				}
				return context;
			}
			while (context != null)
			{
				DatabaseObject databaseObject = context.FindEffectiveNestedChild(reference, null, true, false);
				if (databaseObject != null)
				{
					return databaseObject;
				}
				context = context.NestingParent;
			}
			return null;
		}

		// Token: 0x0400001B RID: 27
		private static Regex m_regEx = new Regex("\\%([A-Za-z0-9_\\-\\.\\/\\^]+)\\%", RegexOptions.Compiled);

		// Token: 0x0400001C RID: 28
		public string Procedure;
	}
}
