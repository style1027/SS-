using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Engine.Serialization;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020003BB RID: 955
	public static class DatabaseManager
	{
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x00120A5D File Offset: 0x0011EC5D
		public static GameDatabase GameDatabase
		{
			get
			{
				if (DatabaseManager.m_gameDatabase != null)
				{
					return DatabaseManager.m_gameDatabase;
				}
				throw new InvalidOperationException("Database not loaded.");
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x00120A76 File Offset: 0x0011EC76
		public static ICollection<ValuesDictionary> EntitiesValuesDictionaries
		{
			get
			{
				return DatabaseManager.m_valueDictionaries.Values;
			}
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x00120A82 File Offset: 0x0011EC82
		public static void Initialize()
		{
			DatabaseManager.DatabaseNode = null;
			DatabaseManager.m_valueDictionaries.Clear();
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00120A94 File Offset: 0x0011EC94
		public static void LoadDataBaseFromXml(XElement node)
		{
			DatabaseManager.m_gameDatabase = new GameDatabase(XmlDatabaseSerializer.LoadDatabase(node));
			foreach (DatabaseObject explicitNestingChild in DatabaseManager.GameDatabase.Database.Root.GetExplicitNestingChildren(DatabaseManager.GameDatabase.EntityTemplateType, false))
			{
				ValuesDictionary valuesDictionary = new ValuesDictionary();
				valuesDictionary.PopulateFromDatabaseObject(explicitNestingChild);
				DatabaseManager.m_valueDictionaries.Add(explicitNestingChild.Name, valuesDictionary);
			}
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00120B24 File Offset: 0x0011ED24
		public static ValuesDictionary FindEntityValuesDictionary(string entityTemplateName, bool throwIfNotFound)
		{
			ValuesDictionary value;
			if (!DatabaseManager.m_valueDictionaries.TryGetValue(entityTemplateName, out value) && throwIfNotFound)
			{
				throw new InvalidOperationException("EntityTemplate \"" + entityTemplateName + "\" not found.");
			}
			return value;
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x00120B5C File Offset: 0x0011ED5C
		public static ValuesDictionary FindValuesDictionaryForComponent(ValuesDictionary entityVd, Type componentType)
		{
			foreach (ValuesDictionary item in entityVd.Values.OfType<ValuesDictionary>())
			{
				if (item.DatabaseObject.Type == DatabaseManager.GameDatabase.MemberComponentTemplateType)
				{
					Type type = TypeCache.FindType(item.GetValue<string>("Class"), true, true);
					if (componentType.GetTypeInfo().IsAssignableFrom(type.GetTypeInfo()))
					{
						return item;
					}
				}
			}
			return null;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x00120BEC File Offset: 0x0011EDEC
		public static Entity CreateEntity(Project project, string entityTemplateName, bool throwIfNotFound)
		{
			ValuesDictionary valuesDictionary = DatabaseManager.FindEntityValuesDictionary(entityTemplateName, throwIfNotFound);
			if (valuesDictionary == null)
			{
				return null;
			}
			return project.CreateEntity(valuesDictionary);
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00120C10 File Offset: 0x0011EE10
		public static Entity CreateEntity(Project project, string entityTemplateName, ValuesDictionary overrides, bool throwIfNotFound)
		{
			ValuesDictionary valuesDictionary = DatabaseManager.FindEntityValuesDictionary(entityTemplateName, throwIfNotFound);
			if (valuesDictionary != null)
			{
				valuesDictionary.ApplyOverrides(overrides);
				return project.CreateEntity(valuesDictionary);
			}
			return null;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x00120C38 File Offset: 0x0011EE38
		public static void CheckDataBaseValid()
		{
			Task.Run(delegate()
			{
				double startTime = Time.RealTime;
				GameDatabase d = new GameDatabase(XmlDatabaseSerializer.LoadDatabase(DatabaseManager.DatabaseNode));
				List<DatabaseObject> llBase = DatabaseManager.GetParameterTypeList(DatabaseManager.GameDatabase);
				List<DatabaseObject> ll = DatabaseManager.GetParameterTypeList(d);
				double useTime = Time.RealTime - startTime;
				for (int i = 0; i < ll.Count; i++)
				{
					DatabaseObject a = ll[i];
					DatabaseObject b = llBase[i];
					if (a.Value.ToString() != b.Value.ToString())
					{
						Program.RamDataChangeException("Database", a.Name);
					}
				}
			});
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00120C60 File Offset: 0x0011EE60
		public static List<DatabaseObject> GetParameterTypeList(GameDatabase database)
		{
			Guid playerEntityGuid = new Guid("4be6c1c5-d65d-4537-8a8b-a391969e6dc2");
			DatabaseObject djBase = database.Database.FindDatabaseObject(playerEntityGuid, database.EntityTemplateType, true);
			IEnumerable<DatabaseObject> pp = djBase.GetExplicitNestingChildren(database.MemberComponentTemplateType, true);
			List<DatabaseObject> Parameters = new List<DatabaseObject>();
			foreach (DatabaseObject pa in pp)
			{
				IEnumerable<DatabaseObject> ll = pa.GetExplicitNestingChildren(database.ParameterType, true);
				foreach (DatabaseObject la in ll)
				{
					Parameters.Add(la);
				}
			}
			return Parameters;
		}

		// Token: 0x04001608 RID: 5640
		public static GameDatabase m_gameDatabase;

		// Token: 0x04001609 RID: 5641
		public static Dictionary<string, ValuesDictionary> m_valueDictionaries = new Dictionary<string, ValuesDictionary>();

		// Token: 0x0400160A RID: 5642
		public static XElement DatabaseNode = null;
	}
}
