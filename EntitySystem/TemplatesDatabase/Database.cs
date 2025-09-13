using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace TemplatesDatabase
{
	// Token: 0x02000003 RID: 3
	public class Database
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002370 File Offset: 0x00000570
		public IList<DatabaseObjectType> DatabaseObjectTypes
		{
			get
			{
				return this.m_databaseObjectTypes;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000237D File Offset: 0x0000057D
		public DatabaseObject Root
		{
			get
			{
				return this.m_root;
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002388 File Offset: 0x00000588
		public Database(DatabaseObject root, IEnumerable<DatabaseObjectType> databaseObjectTypes)
		{
			if (!databaseObjectTypes.Contains(root.Type))
			{
				throw new Exception("Database root has invalid database object type.");
			}
			if (root.NestingParent != null)
			{
				throw new Exception("Database root cannot be nested.");
			}
			this.m_databaseObjectTypes = new ReadOnlyList<DatabaseObjectType>(new List<DatabaseObjectType>(databaseObjectTypes));
			this.m_root = root;
			this.m_root.m_database = this;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000023F8 File Offset: 0x000005F8
		public DatabaseObjectType FindDatabaseObjectType(string name, bool throwIfNotFound)
		{
			foreach (DatabaseObjectType databaseObjectType in this.m_databaseObjectTypes)
			{
				if (databaseObjectType.Name == name)
				{
					return databaseObjectType;
				}
			}
			if (throwIfNotFound)
			{
				throw new Exception("Required database object type \"" + name + "\" not found.");
			}
			return null;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002474 File Offset: 0x00000674
		public DatabaseObject FindDatabaseObject(Guid guid, DatabaseObjectType type, bool throwIfNotFound)
		{
			DatabaseObject value;
			this.m_databaseObjectsByGuid.TryGetValue(guid, out value);
			if (value != null)
			{
				if (type != null && value.Type != type)
				{
					throw new InvalidOperationException(string.Format("Database object {0} has invalid type. Expected {1}, found {2}.", guid, type.Name, value.Type.Name));
				}
			}
			else if (throwIfNotFound)
			{
				throw new InvalidOperationException(string.Format("Required database object {0} not found.", guid));
			}
			return value;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024E0 File Offset: 0x000006E0
		public DatabaseObject FindDatabaseObject(string name, DatabaseObjectType type, bool throwIfNotFound)
		{
			return this.Root.FindExplicitNestedChild(name, type, false, throwIfNotFound);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024F4 File Offset: 0x000006F4
		public void FindUsedValueTypes(List<Type> typesList)
		{
			foreach (DatabaseObject explicitNestingChild in this.Root.GetExplicitNestingChildren(null, false))
			{
				if (explicitNestingChild.Value != null && !typesList.Contains(explicitNestingChild.Value.GetType()))
				{
					typesList.Add(explicitNestingChild.Value.GetType());
				}
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002570 File Offset: 0x00000770
		internal void AddDatabaseObject(DatabaseObject databaseObject, bool checkThatGuidsAreUnique)
		{
			if (databaseObject.m_database != null)
			{
				throw new InvalidOperationException("Internal error: database object is already in a database.");
			}
			if (!this.m_databaseObjectTypes.Contains(databaseObject.Type))
			{
				throw new InvalidOperationException("Database object type \"" + databaseObject.Type.Name + "\" is not supported by the database.");
			}
			if (checkThatGuidsAreUnique)
			{
				if (databaseObject.Guid != Guid.Empty && this.m_databaseObjectsByGuid.ContainsKey(databaseObject.Guid))
				{
					throw new InvalidOperationException(string.Format("Database object {0} is already present in the database.", databaseObject.Guid));
				}
				foreach (DatabaseObject explicitNestingChild in databaseObject.GetExplicitNestingChildren(null, false))
				{
					if (explicitNestingChild.Guid != Guid.Empty && this.m_databaseObjectsByGuid.ContainsKey(explicitNestingChild.Guid))
					{
						throw new InvalidOperationException(string.Format("Database object {0} is already present in the database.", explicitNestingChild.Guid));
					}
				}
			}
			databaseObject.m_database = this;
			if (databaseObject.Guid != Guid.Empty)
			{
				this.m_databaseObjectsByGuid.Add(databaseObject.Guid, databaseObject);
			}
			foreach (DatabaseObject explicitNestingChild2 in databaseObject.GetExplicitNestingChildren(null, true))
			{
				this.AddDatabaseObject(explicitNestingChild2, false);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026F0 File Offset: 0x000008F0
		internal void RemoveDatabaseObject(DatabaseObject databaseObject)
		{
			if (databaseObject.m_database != this)
			{
				throw new InvalidOperationException("Internal error: database object is not in the database.");
			}
			databaseObject.m_database = null;
			if (databaseObject.Guid != Guid.Empty && !this.m_databaseObjectsByGuid.Remove(databaseObject.Guid))
			{
				throw new InvalidOperationException("Internal error: database object not in dictionary.");
			}
			foreach (DatabaseObject explicitNestingChild in databaseObject.GetExplicitNestingChildren(null, true))
			{
				this.RemoveDatabaseObject(explicitNestingChild);
			}
		}

		// Token: 0x04000001 RID: 1
		private DatabaseObject m_root;

		// Token: 0x04000002 RID: 2
		private ReadOnlyList<DatabaseObjectType> m_databaseObjectTypes;

		// Token: 0x04000003 RID: 3
		private Dictionary<Guid, DatabaseObject> m_databaseObjectsByGuid = new Dictionary<Guid, DatabaseObject>();
	}
}
