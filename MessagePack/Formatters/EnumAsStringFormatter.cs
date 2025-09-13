using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;

namespace MessagePack.Formatters
{
	// Token: 0x02000103 RID: 259
	public sealed class EnumAsStringFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x0001AC18 File Offset: 0x00018E18
		public EnumAsStringFormatter()
		{
			this.isFlags = (typeof(T).GetCustomAttribute<FlagsAttribute>() != null);
			FieldInfo[] fields = typeof(T).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public);
			Dictionary<string, T> dictionary = new Dictionary<string, T>(fields.Length);
			Dictionary<T, string> dictionary2 = new Dictionary<T, string>();
			Dictionary<string, string> dictionary3 = null;
			Dictionary<string, string> dictionary4 = null;
			foreach (FieldInfo fieldInfo in fields)
			{
				string text = fieldInfo.Name;
				T t = (T)((object)fieldInfo.GetValue(null));
				EnumMemberAttribute customAttribute = fieldInfo.GetCustomAttribute<EnumMemberAttribute>();
				if (customAttribute != null && customAttribute.IsValueSetExplicitly)
				{
					dictionary3 = (dictionary3 ?? new Dictionary<string, string>());
					dictionary4 = (dictionary4 ?? new Dictionary<string, string>());
					dictionary3.Add(text, customAttribute.Value);
					dictionary4.Add(customAttribute.Value, text);
					text = customAttribute.Value;
					this.enumMemberOverridesPresent = true;
				}
				dictionary[text] = t;
				dictionary2[t] = text;
			}
			this.nameValueMapping = dictionary;
			this.valueNameMapping = dictionary2;
			this.clrToSerializationName = dictionary3;
			this.serializationToClrName = dictionary4;
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001AD28 File Offset: 0x00018F28
		public void Serialize(ref MessagePackWriter writer, T value, MessagePackSerializerOptions options)
		{
			string serializedNames;
			if (!this.valueNameMapping.TryGetValue(value, out serializedNames))
			{
				serializedNames = this.GetSerializedNames(value.ToString());
			}
			writer.Write(serializedNames);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001AD60 File Offset: 0x00018F60
		public T Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			string text = reader.ReadString();
			T result;
			if (!this.nameValueMapping.TryGetValue(text, out result))
			{
				result = (T)((object)Enum.Parse(typeof(T), this.GetClrNames(text)));
			}
			return result;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001ADA1 File Offset: 0x00018FA1
		private string GetClrNames(string serializedNames)
		{
			if (this.enumMemberOverridesPresent && this.isFlags && serializedNames.IndexOf(", ", StringComparison.Ordinal) >= 0)
			{
				return EnumAsStringFormatter<T>.Translate(serializedNames, this.serializationToClrName);
			}
			return serializedNames;
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001ADD0 File Offset: 0x00018FD0
		private string GetSerializedNames(string clrNames)
		{
			if (this.enumMemberOverridesPresent && this.isFlags && clrNames.IndexOf(", ", StringComparison.Ordinal) >= 0)
			{
				return EnumAsStringFormatter<T>.Translate(clrNames, this.clrToSerializationName);
			}
			return clrNames;
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001AE00 File Offset: 0x00019000
		private static string Translate(string items, IReadOnlyDictionary<string, string> mapping)
		{
			string[] array = items.Split(new char[]
			{
				','
			});
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (i > 0 && array[i].Length > 0 && array[i][0] == ' ')
					{
						array[i] = array[i].Substring(1);
					}
					string text;
					if (mapping.TryGetValue(array[i], out text))
					{
						array[i] = text;
					}
				}
				return string.Join(", ", array);
			}
		}

		// Token: 0x040001E9 RID: 489
		private readonly IReadOnlyDictionary<string, T> nameValueMapping;

		// Token: 0x040001EA RID: 490
		private readonly IReadOnlyDictionary<T, string> valueNameMapping;

		// Token: 0x040001EB RID: 491
		private readonly IReadOnlyDictionary<string, string> clrToSerializationName;

		// Token: 0x040001EC RID: 492
		private readonly IReadOnlyDictionary<string, string> serializationToClrName;

		// Token: 0x040001ED RID: 493
		private readonly bool enumMemberOverridesPresent;

		// Token: 0x040001EE RID: 494
		private readonly bool isFlags;
	}
}
