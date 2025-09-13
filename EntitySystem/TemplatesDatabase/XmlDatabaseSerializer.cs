using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Engine.Serialization;
using XmlUtilities;

namespace TemplatesDatabase
{
	// Token: 0x02000009 RID: 9
	public static class XmlDatabaseSerializer
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00003DFC File Offset: 0x00001FFC
		public static Database LoadDatabase(XElement node)
		{
			Dictionary<string, DatabaseObjectType> dictionary = new Dictionary<string, DatabaseObjectType>();
			XElement xElement = XmlUtils.FindChildElement(node, "DatabaseObjectTypes", true);
			foreach (XElement node2 in xElement.Elements())
			{
				string attributeValue = XmlUtils.GetAttributeValue<string>(node2, "Name");
				string attributeValue2 = XmlUtils.GetAttributeValue<string>(node2, "DefaultInstanceName");
				string attributeValue3 = XmlUtils.GetAttributeValue<string>(node2, "IconName");
				int attributeValue4 = XmlUtils.GetAttributeValue<int>(node2, "Order");
				bool attributeValue5 = XmlUtils.GetAttributeValue<bool>(node2, "SupportsValue");
				bool attributeValue6 = XmlUtils.GetAttributeValue<bool>(node2, "MustInherit");
				int attributeValue7 = XmlUtils.GetAttributeValue<int>(node2, "NameLengthLimit");
				bool attributeValue8 = XmlUtils.GetAttributeValue<bool>(node2, "SaveStandalone");
				DatabaseObjectType value = new DatabaseObjectType(attributeValue, attributeValue2, attributeValue3, attributeValue4, attributeValue5, attributeValue6, attributeValue7, attributeValue8);
				dictionary.Add(attributeValue, value);
			}
			foreach (XElement node3 in xElement.Elements())
			{
				string attributeValue9 = XmlUtils.GetAttributeValue<string>(node3, "Name");
				string attributeValue10 = XmlUtils.GetAttributeValue<string>(node3, "AllowedNestingParents");
				string attributeValue11 = XmlUtils.GetAttributeValue<string>(node3, "AllowedInheritanceParents");
				string attributeValue12 = XmlUtils.GetAttributeValue<string>(node3, "NestedValueType");
				List<DatabaseObjectType> list = new List<DatabaseObjectType>();
				foreach (string text in attributeValue10.Split(new char[]
				{
					',',
					' '
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DatabaseObjectType value2;
					if (!dictionary.TryGetValue(text, out value2))
					{
						throw new InvalidOperationException("Database object type \"" + text + "\" not found.");
					}
					list.Add(value2);
				}
				List<DatabaseObjectType> list2 = new List<DatabaseObjectType>();
				foreach (string text2 in attributeValue11.Split(new char[]
				{
					',',
					' '
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					DatabaseObjectType value3;
					if (!dictionary.TryGetValue(text2, out value3))
					{
						throw new InvalidOperationException("Database object type \"" + text2 + "\" not found.");
					}
					list2.Add(value3);
				}
				DatabaseObjectType value4 = null;
				if (!string.IsNullOrEmpty(attributeValue12) && !dictionary.TryGetValue(attributeValue12, out value4))
				{
					throw new InvalidOperationException("Database object type \"" + attributeValue12 + "\" not found.");
				}
				dictionary[attributeValue9].InitializeRelations(list, list2, value4);
			}
			foreach (XElement node4 in XmlUtils.FindChildElement(node, "Assemblies", true).Elements())
			{
				Assembly.Load(new AssemblyName(XmlUtils.GetAttributeValue<string>(node4, "Name")));
			}
			XElement node5 = XmlUtils.FindChildElement(node, "DatabaseObjects", true);
			Guid attributeValue13 = XmlUtils.GetAttributeValue<Guid>(node5, "RootGuid");
			Database database = new Database(new DatabaseObject(dictionary["Root"], attributeValue13, "Root", null), dictionary.Values);
			foreach (DatabaseObject databaseObject in XmlDatabaseSerializer.LoadDatabaseObjectsList(node5, database))
			{
				databaseObject.NestingParent = database.Root;
			}
			return database;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004168 File Offset: 0x00002368
		public static List<DatabaseObject> LoadDatabaseObjectsList(XElement node, Database database)
		{
			return XmlDatabaseSerializer.LoadDatabaseObjectsList(node, database, false);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004174 File Offset: 0x00002374
		public static List<DatabaseObject> LoadDatabaseObjectsList(XElement node, Database database, bool generateNewGuids)
		{
			Dictionary<DatabaseObject, Guid> dictionary = new Dictionary<DatabaseObject, Guid>();
			Dictionary<DatabaseObject, Guid> dictionary2 = new Dictionary<DatabaseObject, Guid>();
			Dictionary<Guid, Guid> dictionary3 = generateNewGuids ? new Dictionary<Guid, Guid>() : null;
			List<DatabaseObject> list = XmlDatabaseSerializer.InternalLoadDatabaseObjectsList(node, database, dictionary, dictionary2, dictionary3);
			Dictionary<Guid, DatabaseObject> dictionary4 = new Dictionary<Guid, DatabaseObject>();
			foreach (DatabaseObject item in list)
			{
				dictionary4.Add(item.Guid, item);
				foreach (DatabaseObject explicitNestingChild in item.GetExplicitNestingChildren(null, false))
				{
					dictionary4.Add(explicitNestingChild.Guid, explicitNestingChild);
				}
			}
			foreach (KeyValuePair<DatabaseObject, Guid> item2 in dictionary)
			{
				Guid key = item2.Value;
				Guid value;
				if (dictionary3 != null && dictionary3.TryGetValue(key, out value))
				{
					key = value;
				}
				DatabaseObject value2;
				if (!dictionary4.TryGetValue(key, out value2))
				{
					throw new InvalidOperationException(string.Format("Required nesting parent {0} not found in database objects list.", item2.Value));
				}
				item2.Key.NestingParent = value2;
			}
			foreach (KeyValuePair<DatabaseObject, Guid> item3 in dictionary2)
			{
				Guid guid = item3.Value;
				Guid value3;
				if (dictionary3 != null && dictionary3.TryGetValue(guid, out value3))
				{
					guid = value3;
				}
				DatabaseObject value4;
				if (dictionary4.TryGetValue(guid, out value4))
				{
					item3.Key.ExplicitInheritanceParent = value4;
				}
				else
				{
					item3.Key.ExplicitInheritanceParent = database.FindDatabaseObject(guid, null, true);
				}
			}
			return (from x in list
			where x.NestingParent == null
			select x).ToList<DatabaseObject>();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004384 File Offset: 0x00002584
		public static DatabaseObject LoadDatabaseObject(XElement node, Database database)
		{
			Dictionary<DatabaseObject, Guid> dictionary = new Dictionary<DatabaseObject, Guid>();
			DatabaseObject result = XmlDatabaseSerializer.InternalLoadDatabaseObject(node, database, null, dictionary, null);
			foreach (KeyValuePair<DatabaseObject, Guid> item in dictionary)
			{
				item.Key.ExplicitInheritanceParent = database.FindDatabaseObject(item.Value, null, true);
			}
			return result;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000043F8 File Offset: 0x000025F8
		public static void SaveDatabase(XElement node, Database database)
		{
			XElement parentNode = XmlUtils.AddElement(node, "DatabaseObjectTypes");
			foreach (DatabaseObjectType databaseObjectType in database.DatabaseObjectTypes)
			{
				XElement node2 = XmlUtils.AddElement(parentNode, "DatabaseObjectType");
				XmlUtils.SetAttributeValue(node2, "Name", databaseObjectType.Name);
				XmlUtils.SetAttributeValue(node2, "DefaultInstanceName", databaseObjectType.DefaultInstanceName);
				XmlUtils.SetAttributeValue(node2, "IconName", (!string.IsNullOrEmpty(databaseObjectType.IconName)) ? databaseObjectType.IconName : string.Empty);
				XmlUtils.SetAttributeValue(node2, "Order", databaseObjectType.Order);
				XmlUtils.SetAttributeValue(node2, "SupportsValue", databaseObjectType.SupportsValue);
				XmlUtils.SetAttributeValue(node2, "MustInherit", databaseObjectType.MustInherit);
				XmlUtils.SetAttributeValue(node2, "NameLengthLimit", databaseObjectType.NameLengthLimit);
				XmlUtils.SetAttributeValue(node2, "SaveStandalone", databaseObjectType.SaveStandalone);
				XmlUtils.SetAttributeValue(node2, "AllowedNestingParents", databaseObjectType.AllowedNestingParents.Aggregate(string.Empty, delegate(string r, DatabaseObjectType d)
				{
					if (r.Length == 0)
					{
						return d.Name;
					}
					return r + "," + d.Name;
				}));
				XmlUtils.SetAttributeValue(node2, "AllowedInheritanceParents", databaseObjectType.AllowedInheritanceParents.Aggregate(string.Empty, delegate(string r, DatabaseObjectType d)
				{
					if (r.Length == 0)
					{
						return d.Name;
					}
					return r + "," + d.Name;
				}));
				XmlUtils.SetAttributeValue(node2, "NestedValueType", (databaseObjectType.NestedValueType != null) ? databaseObjectType.NestedValueType.Name : string.Empty);
			}
			List<Type> list = new List<Type>();
			database.FindUsedValueTypes(list);
			List<Assembly> list2 = new List<Assembly>();
			foreach (Type item in list)
			{
				if (!list2.Contains(item.GetTypeInfo().Assembly))
				{
					list2.Add(item.GetTypeInfo().Assembly);
				}
			}
			list2.Sort((Assembly a1, Assembly a2) => string.CompareOrdinal(a1.FullName, a2.FullName));
			XElement parentNode2 = XmlUtils.AddElement(node, "Assemblies");
			foreach (Assembly item2 in list2)
			{
				XmlUtils.SetAttributeValue(XmlUtils.AddElement(parentNode2, "Assembly"), "Name", item2.GetName().Name);
			}
			XElement node3 = XmlUtils.AddElement(node, "DatabaseObjects");
			XmlUtils.SetAttributeValue(node3, "RootGuid", database.Root.Guid);
			XmlDatabaseSerializer.SaveDatabaseObjectsList(node3, database.Root.GetExplicitNestingChildren(null, true));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x0000471C File Offset: 0x0000291C
		public static void SaveDatabaseObjectsList(XElement node, IEnumerable<DatabaseObject> databaseObjects)
		{
			List<DatabaseObject> list = new List<DatabaseObject>();
			foreach (DatabaseObject databaseObject in databaseObjects)
			{
				list.AddRange(from x in databaseObject.GetExplicitNestingChildren(null, false)
				where x.Type.SaveStandalone
				select x);
			}
			XmlDatabaseSerializer.InternalSaveDatabaseObjectsList(node, list, true);
			XmlDatabaseSerializer.InternalSaveDatabaseObjectsList(node, databaseObjects, false);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000047A8 File Offset: 0x000029A8
		public static void SaveDatabaseObject(XElement node, DatabaseObject databaseObject)
		{
			XmlDatabaseSerializer.InternalSaveDatabaseObject(node, databaseObject, false);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000047B4 File Offset: 0x000029B4
		private static List<DatabaseObject> InternalLoadDatabaseObjectsList(XElement node, Database database, Dictionary<DatabaseObject, Guid> nestingParents, Dictionary<DatabaseObject, Guid> inheritanceParents, Dictionary<Guid, Guid> guidTranslation)
		{
			List<DatabaseObject> list = new List<DatabaseObject>();
			foreach (XElement node2 in node.Elements())
			{
				DatabaseObject item = XmlDatabaseSerializer.InternalLoadDatabaseObject(node2, database, nestingParents, inheritanceParents, guidTranslation);
				list.Add(item);
			}
			return list;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004814 File Offset: 0x00002A14
		private static DatabaseObject InternalLoadDatabaseObject(XElement node, Database database, Dictionary<DatabaseObject, Guid> nestingParents, Dictionary<DatabaseObject, Guid> inheritanceParents, Dictionary<Guid, Guid> guidTranslation)
		{
			Guid guid = XmlUtils.GetAttributeValue<Guid>(node, "Guid", Guid.Empty);
			string attributeValue = XmlUtils.GetAttributeValue<string>(node, "Name", string.Empty);
			string attributeValue2 = XmlUtils.GetAttributeValue<string>(node, "Description", string.Empty);
			Guid attributeValue3 = XmlUtils.GetAttributeValue<Guid>(node, "NestingParent", Guid.Empty);
			Guid attributeValue4 = XmlUtils.GetAttributeValue<Guid>(node, "InheritanceParent", Guid.Empty);
			string attributeValue5 = XmlUtils.GetAttributeValue<string>(node, "Type", string.Empty);
			if (guid == Guid.Empty)
			{
				guid = Guid.NewGuid();
			}
			if (guidTranslation != null)
			{
				Guid guid2 = Guid.NewGuid();
				guidTranslation.Add(guid, guid2);
				guid = guid2;
			}
			DatabaseObjectType databaseObjectType = database.FindDatabaseObjectType(node.Name.ToString(), true);
			object value = null;
			if (!string.IsNullOrEmpty(attributeValue5))
			{
				Type type = TypeCache.FindType(attributeValue5, false, true);
				value = XmlUtils.GetAttributeValue(node, "Value", type);
			}
			DatabaseObject databaseObject = new DatabaseObject(databaseObjectType, guid, attributeValue, value);
			databaseObject.Description = attributeValue2;
			if (nestingParents != null && attributeValue3 != Guid.Empty)
			{
				nestingParents.Add(databaseObject, attributeValue3);
			}
			if (inheritanceParents != null && attributeValue4 != Guid.Empty)
			{
				inheritanceParents.Add(databaseObject, attributeValue4);
			}
			foreach (DatabaseObject databaseObject2 in XmlDatabaseSerializer.InternalLoadDatabaseObjectsList(node, database, nestingParents, inheritanceParents, guidTranslation))
			{
				databaseObject2.NestingParent = databaseObject;
			}
			return databaseObject;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004980 File Offset: 0x00002B80
		public static void InternalSaveDatabaseObjectsList(XElement node, IEnumerable<DatabaseObject> databaseObjects, bool saveNestingParents)
		{
			List<DatabaseObject> list = new List<DatabaseObject>(databaseObjects);
			list.Sort(delegate(DatabaseObject o1, DatabaseObject o2)
			{
				if (o1.Type.Order == o2.Type.Order)
				{
					return o1.Guid.CompareTo(o2.Guid);
				}
				return o1.Type.Order - o2.Type.Order;
			});
			foreach (DatabaseObject item in list)
			{
				XmlDatabaseSerializer.InternalSaveDatabaseObject(XmlUtils.AddElement(node, item.Type.Name), item, saveNestingParents);
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004A0C File Offset: 0x00002C0C
		private static void InternalSaveDatabaseObject(XElement node, DatabaseObject databaseObject, bool saveNestingParent)
		{
			XmlUtils.SetAttributeValue(node, "Name", databaseObject.Name);
			if (!string.IsNullOrEmpty(databaseObject.Description))
			{
				XmlUtils.SetAttributeValue(node, "Description", databaseObject.Description);
			}
			XmlUtils.SetAttributeValue(node, "Guid", databaseObject.Guid);
			if (databaseObject.Value != null)
			{
				XmlUtils.SetAttributeValue(node, "Value", databaseObject.Value);
				XmlUtils.SetAttributeValue(node, "Type", TypeCache.GetShortTypeName(databaseObject.Value.GetType().FullName));
			}
			if (databaseObject.ExplicitInheritanceParent != null)
			{
				XmlUtils.SetAttributeValue(node, "InheritanceParent", databaseObject.ExplicitInheritanceParent.Guid);
			}
			if (saveNestingParent && databaseObject.NestingParent != null)
			{
				XmlUtils.SetAttributeValue(node, "NestingParent", databaseObject.NestingParent.Guid);
			}
			XmlDatabaseSerializer.InternalSaveDatabaseObjectsList(node, from x in databaseObject.GetExplicitNestingChildren(null, true)
			where !x.Type.SaveStandalone
			select x, false);
		}
	}
}
