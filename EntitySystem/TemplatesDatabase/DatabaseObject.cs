using System;
using System.Collections.Generic;

namespace TemplatesDatabase
{
	// Token: 0x02000004 RID: 4
	public class DatabaseObject
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000278C File Offset: 0x0000098C
		public Database Database
		{
			get
			{
				return this.m_database;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002794 File Offset: 0x00000994
		public DatabaseObjectType Type
		{
			get
			{
				return this.m_databaseObjectType;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000279C File Offset: 0x0000099C
		public Guid Guid
		{
			get
			{
				return this.m_guid;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000027A4 File Offset: 0x000009A4
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000027AC File Offset: 0x000009AC
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				if (this.m_readOnly)
				{
					throw new InvalidOperationException("Cannot change name of a read-only database object.");
				}
				if (value != this.m_name)
				{
					if (value.Length > this.Type.NameLengthLimit)
					{
						throw new InvalidOperationException(string.Format("Name \"{0}\" is too long, maximum name length for database object of type \"{1}\" is {2}.", value, this.Type.Name, this.Type.NameLengthLimit));
					}
					if (this.NestingParent != null)
					{
						foreach (DatabaseObject explicitNestingChild in this.NestingParent.GetExplicitNestingChildren(null, true))
						{
							if (explicitNestingChild.Name == value)
							{
								throw new InvalidOperationException(string.Concat(new string[]
								{
									"Database object \"",
									explicitNestingChild.Name,
									"\" is already nested in parent database object \"",
									this.NestingParent.Name,
									"\"."
								}));
							}
						}
					}
					this.m_name = value;
				}
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000028BC File Offset: 0x00000ABC
		// (set) Token: 0x0600001D RID: 29 RVA: 0x000028C4 File Offset: 0x00000AC4
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				if (this.m_readOnly)
				{
					throw new InvalidOperationException("Cannot change description of a read-only database object.");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", "Description cannot be null.");
				}
				this.m_description = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000028F3 File Offset: 0x00000AF3
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000028FC File Offset: 0x00000AFC
		public object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				if (this.m_readOnly)
				{
					throw new InvalidOperationException("Cannot change value of a read-only database object.");
				}
				if (!this.Type.SupportsValue)
				{
					throw new InvalidOperationException("Database objects of type \"" + this.Type.Name + "\" do not support values.");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value", "Value cannot be null.");
				}
				this.m_value = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002963 File Offset: 0x00000B63
		public bool ReadOnly
		{
			get
			{
				return this.m_readOnly;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000296B File Offset: 0x00000B6B
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002974 File Offset: 0x00000B74
		public DatabaseObject NestingParent
		{
			get
			{
				return this.m_nestingParent;
			}
			set
			{
				if (this.m_readOnly)
				{
					throw new InvalidOperationException("Cannot change nesting parent of a read-only database object.");
				}
				if (value == this.m_nestingParent)
				{
					return;
				}
				if (value != null)
				{
					if (this.m_database != null && this.m_database.Root == this)
					{
						throw new InvalidOperationException("Root database object cannot be nested.");
					}
					if (!this.Type.AllowedNestingParents.Contains(value.Type))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Database object of type ",
							this.Type.Name,
							" cannot be nested in ",
							value.Type.Name,
							"."
						}));
					}
					if (value == this || value.EffectivelyInheritsFrom(this) || this.EffectivelyInheritsFrom(value) || value.IsNestedIn(this))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Cannot set nesting parent of database object \"",
							this.Name,
							"\" to database object \"",
							value.Name,
							"\" because it would create recursive nesting/inheritance."
						}));
					}
					if (value.FindExplicitNestedChild(this.Name, null, true, false) != null)
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Another database object with name \"",
							this.Name,
							"\" is already nested in database object \"",
							value.Name,
							"\"."
						}));
					}
				}
				if (this.m_nestingParent != null)
				{
					if (!this.m_nestingParent.InternalNestingChildren.Remove(this))
					{
						throw new InvalidOperationException("DatabaseObject internal error: nested DatabaseObject not found in container.");
					}
					this.m_nestingParent = null;
					if (this.m_database != null)
					{
						this.m_database.RemoveDatabaseObject(this);
					}
				}
				if (value != null)
				{
					if (value.m_database != null)
					{
						value.m_database.AddDatabaseObject(this, true);
					}
					this.m_nestingParent = value;
					this.m_nestingParent.InternalNestingChildren.Add(this);
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002B3C File Offset: 0x00000D3C
		public DatabaseObject NestingRoot
		{
			get
			{
				if (this.m_nestingParent == null)
				{
					return this;
				}
				return this.m_nestingParent.NestingRoot;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002B53 File Offset: 0x00000D53
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002B5C File Offset: 0x00000D5C
		public DatabaseObject ExplicitInheritanceParent
		{
			get
			{
				return this.m_explicitInheritanceParent;
			}
			set
			{
				if (this.m_readOnly)
				{
					throw new InvalidOperationException("Cannot change inheritance parent of a read-only database object.");
				}
				if (value == this.m_explicitInheritanceParent)
				{
					return;
				}
				if (value != null)
				{
					if (value == this || value.EffectivelyInheritsFrom(this) || value.IsNestedIn(this) || this.IsNestedIn(value))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Cannot set inheritance parent of database object \"",
							this.Name,
							"\" to database object \"",
							value.Name,
							"\" because it would create recursive nesting/inheritance."
						}));
					}
					if (!this.Type.AllowedInheritanceParents.Contains(value.Type))
					{
						throw new InvalidOperationException(string.Concat(new string[]
						{
							"Database object of type ",
							this.Type.Name,
							" cannot inherit from ",
							value.Type.Name,
							"."
						}));
					}
				}
				this.m_explicitInheritanceParent = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002C4D File Offset: 0x00000E4D
		public DatabaseObject ExplicitInheritanceRoot
		{
			get
			{
				if (this.m_explicitInheritanceParent == null)
				{
					return this;
				}
				return this.m_explicitInheritanceParent.ExplicitInheritanceRoot;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002C64 File Offset: 0x00000E64
		public DatabaseObject ImplicitInheritanceParent
		{
			get
			{
				if (this.NestingParent == null)
				{
					return null;
				}
				DatabaseObject effectiveInheritanceParent = this.NestingParent.EffectiveInheritanceParent;
				if (effectiveInheritanceParent == null)
				{
					return null;
				}
				return effectiveInheritanceParent.FindEffectiveNestedChild(this.Name, null, true, false);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002C90 File Offset: 0x00000E90
		public DatabaseObject ImplicitInheritanceRoot
		{
			get
			{
				DatabaseObject implicitInheritanceParent = this.ImplicitInheritanceParent;
				if (implicitInheritanceParent == null)
				{
					return this;
				}
				return implicitInheritanceParent.ImplicitInheritanceRoot;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002CAF File Offset: 0x00000EAF
		public DatabaseObject EffectiveInheritanceParent
		{
			get
			{
				if (this.m_explicitInheritanceParent == null)
				{
					return this.ImplicitInheritanceParent;
				}
				return this.m_explicitInheritanceParent;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002CC8 File Offset: 0x00000EC8
		public DatabaseObject EffectiveInheritanceRoot
		{
			get
			{
				DatabaseObject effectiveInheritanceParent = this.EffectiveInheritanceParent;
				if (effectiveInheritanceParent == null)
				{
					return this;
				}
				return effectiveInheritanceParent.EffectiveInheritanceRoot;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002CE7 File Offset: 0x00000EE7
		private List<DatabaseObject> InternalNestingChildren
		{
			get
			{
				if (this.m_nestingChildren == null)
				{
					this.m_nestingChildren = new List<DatabaseObject>();
				}
				return this.m_nestingChildren;
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002D04 File Offset: 0x00000F04
		public DatabaseObject(DatabaseObjectType databaseObjectType, Guid guid, string name, object value)
		{
			if (!databaseObjectType.IsInitialized)
			{
				throw new InvalidOperationException("InitializeRelations of DatabaseObjectType \"" + databaseObjectType.Name + "\" not called.");
			}
			this.m_databaseObjectType = databaseObjectType;
			this.m_guid = guid;
			this.Name = name;
			if (value != null)
			{
				this.Value = value;
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002D66 File Offset: 0x00000F66
		public DatabaseObject(DatabaseObjectType databaseObjectType, string name, object value) : this(databaseObjectType, Guid.NewGuid(), name, value)
		{
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002D76 File Offset: 0x00000F76
		public DatabaseObject(DatabaseObjectType databaseObjectType, string name) : this(databaseObjectType, Guid.NewGuid(), name, null)
		{
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002D86 File Offset: 0x00000F86
		public bool IsNestedIn(DatabaseObject databaseObject)
		{
			return this.NestingParent != null && (this.NestingParent == databaseObject || this.NestingParent.IsNestedIn(databaseObject));
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002DA9 File Offset: 0x00000FA9
		public IEnumerable<DatabaseObject> GetExplicitNestingChildren(DatabaseObjectType type, bool directChildrenOnly)
		{
			DatabaseObject.<GetExplicitNestingChildren>d__52 <GetExplicitNestingChildren>d__ = new DatabaseObject.<GetExplicitNestingChildren>d__52(-2);
			<GetExplicitNestingChildren>d__.<>4__this = this;
			<GetExplicitNestingChildren>d__.<>3__type = type;
			<GetExplicitNestingChildren>d__.<>3__directChildrenOnly = directChildrenOnly;
			return <GetExplicitNestingChildren>d__;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002DC8 File Offset: 0x00000FC8
		public DatabaseObject FindExplicitNestedChild(string name, DatabaseObjectType type, bool directChildrenOnly, bool throwIfNotFound)
		{
			foreach (DatabaseObject explicitNestingChild in this.GetExplicitNestingChildren(type, directChildrenOnly))
			{
				if (explicitNestingChild.Name == name)
				{
					return explicitNestingChild;
				}
			}
			if (throwIfNotFound)
			{
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Required database object \"",
					name,
					"\" not found in database object \"",
					this.Name,
					"\""
				}));
			}
			return null;
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002E60 File Offset: 0x00001060
		public bool ExplicitlyInheritsFrom(DatabaseObject databaseObject)
		{
			DatabaseObject explicitInheritanceParent = this.ExplicitInheritanceParent;
			return explicitInheritanceParent != null && (explicitInheritanceParent == databaseObject || explicitInheritanceParent.ExplicitlyInheritsFrom(databaseObject));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002E88 File Offset: 0x00001088
		public bool ImplicitlyInheritsFrom(DatabaseObject databaseObject)
		{
			DatabaseObject implicitInheritanceParent = this.ImplicitInheritanceParent;
			return implicitInheritanceParent != null && (implicitInheritanceParent == databaseObject || implicitInheritanceParent.ImplicitlyInheritsFrom(databaseObject));
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002EB0 File Offset: 0x000010B0
		public bool EffectivelyInheritsFrom(DatabaseObject databaseObject)
		{
			DatabaseObject effectiveInheritanceParent = this.EffectiveInheritanceParent;
			return effectiveInheritanceParent != null && (effectiveInheritanceParent == databaseObject || effectiveInheritanceParent.EffectivelyInheritsFrom(databaseObject));
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002ED6 File Offset: 0x000010D6
		public IEnumerable<DatabaseObject> GetEffectiveNestingChildren(DatabaseObjectType type, bool directChildrenOnly)
		{
			DatabaseObject.<GetEffectiveNestingChildren>d__57 <GetEffectiveNestingChildren>d__ = new DatabaseObject.<GetEffectiveNestingChildren>d__57(-2);
			<GetEffectiveNestingChildren>d__.<>4__this = this;
			<GetEffectiveNestingChildren>d__.<>3__type = type;
			<GetEffectiveNestingChildren>d__.<>3__directChildrenOnly = directChildrenOnly;
			return <GetEffectiveNestingChildren>d__;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002EF4 File Offset: 0x000010F4
		public DatabaseObject FindEffectiveNestedChild(string name, DatabaseObjectType type, bool directChildrenOnly, bool throwIfNotFound)
		{
			foreach (DatabaseObject effectiveNestingChild in this.GetEffectiveNestingChildren(type, directChildrenOnly))
			{
				if (effectiveNestingChild.Name == name)
				{
					return effectiveNestingChild;
				}
			}
			if (throwIfNotFound)
			{
				throw new InvalidOperationException(string.Concat(new string[]
				{
					"Required database object \"",
					name,
					"\" not found in database object \"",
					this.Name,
					"\""
				}));
			}
			return null;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F8C File Offset: 0x0000118C
		public T GetNestedValue<T>(string name)
		{
			DatabaseObject databaseObject = this.FindEffectiveNestedChild(name, this.Type.NestedValueType, true, true);
			return this.CastValue<T>(databaseObject);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002FB8 File Offset: 0x000011B8
		public T GetNestedValue<T>(string name, T defaultValue)
		{
			DatabaseObject databaseObject = this.FindEffectiveNestedChild(name, this.Type.NestedValueType, true, false);
			if (databaseObject == null)
			{
				return defaultValue;
			}
			return this.CastValue<T>(databaseObject);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002FE8 File Offset: 0x000011E8
		public void SetNestedValue<T>(string name, T value)
		{
			DatabaseObject databaseObject = this.FindEffectiveNestedChild(name, this.Type.NestedValueType, true, false);
			if (databaseObject == null || databaseObject.NestingParent != this)
			{
				new DatabaseObject(this.Type.NestedValueType, Guid.Empty, name, value).NestingParent = this;
				return;
			}
			databaseObject.Value = value;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003045 File Offset: 0x00001245
		public override string ToString()
		{
			if (this.NestingParent != null)
			{
				return this.Name + " in " + this.NestingParent.ToString();
			}
			return this.Name ?? "";
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000307C File Offset: 0x0000127C
		private T CastValue<T>(DatabaseObject databaseObject)
		{
			if (databaseObject.Value != null && !(databaseObject.Value is T))
			{
				throw new Exception(string.Concat(new string[]
				{
					"Database object \"",
					databaseObject.Name,
					"\" has invalid type \"",
					databaseObject.Value.GetType().FullName,
					"\", required type is \"",
					typeof(T).FullName,
					"\"."
				}));
			}
			return (T)((object)databaseObject.Value);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003108 File Offset: 0x00001308
		private IEnumerable<DatabaseObject> InternalGetEffectiveNestingChildren(DatabaseObject.StringBin names, DatabaseObjectType type)
		{
			DatabaseObject.<InternalGetEffectiveNestingChildren>d__64 <InternalGetEffectiveNestingChildren>d__ = new DatabaseObject.<InternalGetEffectiveNestingChildren>d__64(-2);
			<InternalGetEffectiveNestingChildren>d__.<>4__this = this;
			<InternalGetEffectiveNestingChildren>d__.<>3__names = names;
			<InternalGetEffectiveNestingChildren>d__.<>3__type = type;
			return <InternalGetEffectiveNestingChildren>d__;
		}

		// Token: 0x04000004 RID: 4
		internal Database m_database;

		// Token: 0x04000005 RID: 5
		private DatabaseObjectType m_databaseObjectType;

		// Token: 0x04000006 RID: 6
		private Guid m_guid;

		// Token: 0x04000007 RID: 7
		private string m_name;

		// Token: 0x04000008 RID: 8
		private object m_value;

		// Token: 0x04000009 RID: 9
		private string m_description = string.Empty;

		// Token: 0x0400000A RID: 10
		private bool m_readOnly;

		// Token: 0x0400000B RID: 11
		private DatabaseObject m_explicitInheritanceParent;

		// Token: 0x0400000C RID: 12
		private DatabaseObject m_nestingParent;

		// Token: 0x0400000D RID: 13
		private List<DatabaseObject> m_nestingChildren;

		// Token: 0x02000015 RID: 21
		private class StringBin
		{
			// Token: 0x060000F4 RID: 244 RVA: 0x00006A60 File Offset: 0x00004C60
			public bool Contains(string s)
			{
				int num = DatabaseObject.StringBin.Hash(s) & 31;
				int num2 = 1 << num;
				return (this.m_mask & num2) != 0 && this.m_list.Contains(s);
			}

			// Token: 0x060000F5 RID: 245 RVA: 0x00006A98 File Offset: 0x00004C98
			public void Add(string s)
			{
				int num = DatabaseObject.StringBin.Hash(s) & 31;
				int num2 = 1 << num;
				this.m_mask |= num2;
				this.m_list.Add(s);
			}

			// Token: 0x060000F6 RID: 246 RVA: 0x00006AD0 File Offset: 0x00004CD0
			private static int Hash(string s)
			{
				int length = s.Length;
				return (int)(s[0] + s[length >> 1] + s[length - 1]);
			}

			// Token: 0x04000044 RID: 68
			private int m_mask;

			// Token: 0x04000045 RID: 69
			private List<string> m_list = new List<string>();
		}
	}
}
