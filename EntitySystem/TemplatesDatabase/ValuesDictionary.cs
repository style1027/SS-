using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Xml.Linq;
using Engine.Serialization;
using MessagePack;
using MessagePack.Resolvers;
using XmlUtilities;

namespace TemplatesDatabase
{
	// Token: 0x02000008 RID: 8
	public class ValuesDictionary : IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000035BB File Offset: 0x000017BB
		public int Count
		{
			get
			{
				return this.m_dictionary.Count;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000035C8 File Offset: 0x000017C8
		public IEnumerable<string> Keys
		{
			get
			{
				return this.m_dictionary.Keys;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000035D5 File Offset: 0x000017D5
		public IEnumerable<object> Values
		{
			get
			{
				return this.m_dictionary.Values;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000035E2 File Offset: 0x000017E2
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000035EA File Offset: 0x000017EA
		public DatabaseObject DatabaseObject
		{
			get
			{
				return this.m_databaseObject;
			}
			set
			{
				this.m_databaseObject = value;
			}
		}

		// Token: 0x17000025 RID: 37
		public object this[string key]
		{
			get
			{
				return this.GetValue<object>(key);
			}
			set
			{
				this.SetValue<object>(key, value);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003606 File Offset: 0x00001806
		public bool ContainsKey(string key)
		{
			return this.m_dictionary.ContainsKey(key);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003614 File Offset: 0x00001814
		public T GetValue<T>(string key)
		{
			object value;
			if (this.m_dictionary.TryGetValue(key, out value))
			{
				return (T)((object)value);
			}
			throw new InvalidOperationException("Required value \"" + key + "\" not found in values dictionary");
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003650 File Offset: 0x00001850
		public T GetValue<T>(string key, T defaultValue)
		{
			object value;
			if (this.m_dictionary.TryGetValue(key, out value))
			{
				return (T)((object)value);
			}
			return defaultValue;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003675 File Offset: 0x00001875
		public void SetValue<T>(string key, T value)
		{
			this.m_dictionary[key] = value;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003689 File Offset: 0x00001889
		public void Add<T>(string key, T value)
		{
			this.m_dictionary.Add(key, value);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000369D File Offset: 0x0000189D
		public void Clear()
		{
			this.m_dictionary.Clear();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000036AC File Offset: 0x000018AC
		public void Save(XElement node)
		{
			foreach (KeyValuePair<string, object> item in this.m_dictionary)
			{
				ValuesDictionary valuesDictionary = item.Value as ValuesDictionary;
				if (valuesDictionary != null)
				{
					XElement node2 = XmlUtils.AddElement(node, "Values");
					XmlUtils.SetAttributeValue(node2, "Name", item.Key);
					valuesDictionary.Save(node2);
				}
				else
				{
					XElement node3 = XmlUtils.AddElement(node, "Value");
					XmlUtils.SetAttributeValue(node3, "Name", item.Key);
					XmlUtils.SetAttributeValue(node3, "Type", TypeCache.GetShortTypeName(item.Value.GetType().FullName));
					XmlUtils.SetAttributeValue(node3, "Value", item.Value);
				}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003784 File Offset: 0x00001984
		public void PopulateFromDatabaseObject(DatabaseObject databaseObject)
		{
			this.m_databaseObject = databaseObject;
			foreach (DatabaseObject effectiveNestingChild in databaseObject.GetEffectiveNestingChildren(null, true))
			{
				if (effectiveNestingChild.Type.SupportsValue)
				{
					if (effectiveNestingChild.Value is ProceduralValue)
					{
						object value = ((ProceduralValue)effectiveNestingChild.Value).Parse(databaseObject);
						this.SetValue<object>(effectiveNestingChild.Name, value);
					}
					else
					{
						this.SetValue<object>(effectiveNestingChild.Name, effectiveNestingChild.Value);
					}
				}
				else
				{
					ValuesDictionary valuesDictionary = new ValuesDictionary();
					valuesDictionary.PopulateFromDatabaseObject(effectiveNestingChild);
					this.SetValue<ValuesDictionary>(effectiveNestingChild.Name, valuesDictionary);
				}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003844 File Offset: 0x00001A44
		public void ApplyOverrides(ValuesDictionary overridesValuesDictionary)
		{
			foreach (KeyValuePair<string, object> item in overridesValuesDictionary)
			{
				ValuesDictionary valuesDictionary = item.Value as ValuesDictionary;
				if (valuesDictionary != null)
				{
					ValuesDictionary valuesDictionary2 = this.GetValue<object>(item.Key, null) as ValuesDictionary;
					if (valuesDictionary2 == null)
					{
						valuesDictionary2 = new ValuesDictionary();
						this.SetValue<ValuesDictionary>(item.Key, valuesDictionary2);
					}
					valuesDictionary2.ApplyOverrides(valuesDictionary);
				}
				else
				{
					this.SetValue<object>(item.Key, item.Value);
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000038E0 File Offset: 0x00001AE0
		public void ApplyOverrides(XElement overridesNode)
		{
			foreach (XElement item in overridesNode.Elements())
			{
				if (item.Name == "Value")
				{
					string attributeValue = XmlUtils.GetAttributeValue<string>(item, "Name");
					string attributeValue2 = XmlUtils.GetAttributeValue<string>(item, "Type", null);
					Type type;
					if (attributeValue2 == null)
					{
						object value = this.GetValue<object>(attributeValue, null);
						if (value == null)
						{
							throw new InvalidOperationException("Type of override \"" + attributeValue + "\" cannot be determined.");
						}
						type = value.GetType();
					}
					else
					{
						type = TypeCache.FindType(attributeValue2, false, true);
					}
					object attributeValue3 = XmlUtils.GetAttributeValue(item, "Value", type);
					this.SetValue<object>(attributeValue, attributeValue3);
				}
				else
				{
					if (!(item.Name == "Values"))
					{
						throw new InvalidOperationException(string.Format("Unrecognized element \"{0}\" in values dictionary overrides XML.", item.Name));
					}
					string attributeValue4 = XmlUtils.GetAttributeValue<string>(item, "Name");
					ValuesDictionary valuesDictionary = this.GetValue<object>(attributeValue4, null) as ValuesDictionary;
					if (valuesDictionary == null)
					{
						valuesDictionary = new ValuesDictionary();
						this.SetValue<ValuesDictionary>(attributeValue4, valuesDictionary);
					}
					valuesDictionary.ApplyOverrides(item);
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003A20 File Offset: 0x00001C20
		public void ApplyOverridesUseMessagePack(byte[] messagePackData)
		{
			IDictionary<object, object> dynamicModel = MessagePackSerializer.Deserialize<IDictionary<object, object>>(messagePackData, ContractlessStandardResolver.Options, default(CancellationToken));
			try
			{
				this.ApplyOverridesUseDictionary(dynamicModel);
			}
			catch (Exception ex)
			{
				throw new Exception("IDictionary to ValuesDictionary  error :" + ex.Message);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003A78 File Offset: 0x00001C78
		private void ApplyOverridesUseDictionary(IDictionary<object, object> dictionary)
		{
			foreach (KeyValuePair<object, object> keyValue in dictionary)
			{
				object[] objs = keyValue.Value as object[];
				if (objs != null)
				{
					string keyName = keyValue.Key.ToString();
					string keyType = objs[0].ToString();
					Type type;
					if (keyType == null)
					{
						object value3 = this.GetValue<object>(keyName, null);
						if (value3 == null)
						{
							throw new InvalidOperationException("Type of override \"" + keyName + "\" cannot be determined.");
						}
						type = value3.GetType();
					}
					else
					{
						type = TypeCache.FindType(keyType, false, true);
					}
					if (type == typeof(bool) || type.IsPrimitive || type == typeof(string))
					{
						object value = Convert.ChangeType(objs[1], type);
						this.SetValue<object>(keyName, value);
					}
					else
					{
						string theData = objs[1].ToString();
						object theValue = HumanReadableConverter.ConvertFromString(type, theData);
						this.SetValue<object>(keyName, theValue);
					}
				}
				else
				{
					IDictionary<object, object> subDic = keyValue.Value as IDictionary<object, object>;
					if (subDic != null)
					{
						string value2 = keyValue.Key.ToString();
						ValuesDictionary valuesDictionary = this.GetValue<object>(value2, null) as ValuesDictionary;
						if (valuesDictionary == null)
						{
							valuesDictionary = new ValuesDictionary();
							this.SetValue<ValuesDictionary>(value2, valuesDictionary);
						}
						valuesDictionary.ApplyOverridesUseDictionary(subDic);
					}
				}
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003BE4 File Offset: 0x00001DE4
		public string ToJsonText()
		{
			return MessagePackSerializer.ConvertToJson(this.ToMessagePack(), null, default(CancellationToken));
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003C0C File Offset: 0x00001E0C
		public void ApplyOverridesUseJson(string jsonText, out byte[] data)
		{
			jsonText = jsonText.Replace("Infinity", "999999999");
			data = MessagePackSerializer.ConvertFromJson(jsonText, null, default(CancellationToken));
			this.ApplyOverridesUseMessagePack(data);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003C48 File Offset: 0x00001E48
		public byte[] ToMessagePack()
		{
			Dictionary<object, object> dic = new Dictionary<object, object>();
			this.SaveToDictionary(dic);
			return MessagePackSerializer.Serialize<Dictionary<object, object>>(dic, null, default(CancellationToken));
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003C74 File Offset: 0x00001E74
		public void SaveToDictionary(IDictionary<object, object> dictionary)
		{
			foreach (KeyValuePair<string, object> item in this.m_dictionary)
			{
				ValuesDictionary valuesDictionary = item.Value as ValuesDictionary;
				if (valuesDictionary != null)
				{
					Dictionary<object, object> subDic = new Dictionary<object, object>();
					dictionary[item.Key] = subDic;
					valuesDictionary.SaveToDictionary(subDic);
				}
				else if (item.Value.GetType() == typeof(bool) || item.Value.GetType().IsPrimitive || item.Value.GetType() == typeof(string))
				{
					dictionary[item.Key] = new object[]
					{
						TypeCache.GetShortTypeName(item.Value.GetType().FullName),
						item.Value
					};
				}
				else
				{
					dictionary[item.Key] = new object[]
					{
						TypeCache.GetShortTypeName(item.Value.GetType().FullName),
						HumanReadableConverter.ConvertToString(item.Value)
					};
				}
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003DC4 File Offset: 0x00001FC4
		public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return this.m_dictionary.GetEnumerator();
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00003DD6 File Offset: 0x00001FD6
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.m_dictionary.GetEnumerator();
		}

		// Token: 0x0400001D RID: 29
		private Dictionary<string, object> m_dictionary = new Dictionary<string, object>();

		// Token: 0x0400001E RID: 30
		private DatabaseObject m_databaseObject;
	}
}
