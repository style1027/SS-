using System;
using System.Collections.Generic;
using System.Linq;
using Engine;

namespace TemplatesDatabase
{
	// Token: 0x02000005 RID: 5
	public class DatabaseObjectType
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003126 File Offset: 0x00001326
		public bool IsInitialized
		{
			get
			{
				return this.m_allowedNestingParents != null;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00003131 File Offset: 0x00001331
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00003139 File Offset: 0x00001339
		public string DefaultInstanceName
		{
			get
			{
				return this.m_defaultInstanceName;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003141 File Offset: 0x00001341
		public string IconName
		{
			get
			{
				return this.m_iconName;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003149 File Offset: 0x00001349
		public int Order
		{
			get
			{
				return this.m_order;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003151 File Offset: 0x00001351
		public bool SupportsValue
		{
			get
			{
				return this.m_supportsValue;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003159 File Offset: 0x00001359
		public bool MustInherit
		{
			get
			{
				return this.m_mustInherit;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003161 File Offset: 0x00001361
		public int NameLengthLimit
		{
			get
			{
				return this.m_nameLengthLimit;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003169 File Offset: 0x00001369
		public bool SaveStandalone
		{
			get
			{
				return this.m_saveStandalone;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003171 File Offset: 0x00001371
		public ReadOnlyList<DatabaseObjectType> AllowedNestingParents
		{
			get
			{
				return new ReadOnlyList<DatabaseObjectType>(this.m_allowedNestingParents);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000317E File Offset: 0x0000137E
		public ReadOnlyList<DatabaseObjectType> AllowedInheritanceParents
		{
			get
			{
				return new ReadOnlyList<DatabaseObjectType>(this.m_allowedInheritanceParents);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000048 RID: 72 RVA: 0x0000318B File Offset: 0x0000138B
		public ReadOnlyList<DatabaseObjectType> AllowedNestingChildren
		{
			get
			{
				return new ReadOnlyList<DatabaseObjectType>(this.m_allowedNestingChildren);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003198 File Offset: 0x00001398
		public ReadOnlyList<DatabaseObjectType> AllowedInheritanceChildren
		{
			get
			{
				return new ReadOnlyList<DatabaseObjectType>(this.m_allowedInheritanceChildren);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000031A5 File Offset: 0x000013A5
		public DatabaseObjectType NestedValueType
		{
			get
			{
				return this.m_nestedValueType;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000031B0 File Offset: 0x000013B0
		public DatabaseObjectType(string name, string defaultInstanceName, string iconName, int order, bool supportsValue, bool mustInherit, int nameLengthLimit, bool saveStandalone)
		{
			this.m_name = name;
			this.m_defaultInstanceName = defaultInstanceName;
			this.m_iconName = iconName;
			this.m_order = order;
			this.m_supportsValue = supportsValue;
			this.m_mustInherit = mustInherit;
			this.m_nameLengthLimit = nameLengthLimit;
			this.m_saveStandalone = saveStandalone;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003218 File Offset: 0x00001418
		public void InitializeRelations(IEnumerable<DatabaseObjectType> allowedNestingParents, IEnumerable<DatabaseObjectType> allowedInheritanceParents, DatabaseObjectType nestedValueType)
		{
			if (this.IsInitialized)
			{
				throw new InvalidOperationException("InitializeRelations of this DatabaseObjectType was already called.");
			}
			this.m_allowedNestingParents = ((allowedNestingParents != null) ? allowedNestingParents.Distinct<DatabaseObjectType>().ToList<DatabaseObjectType>() : new List<DatabaseObjectType>(0));
			this.m_allowedInheritanceParents = ((allowedInheritanceParents != null) ? allowedInheritanceParents.Distinct<DatabaseObjectType>().ToList<DatabaseObjectType>() : new List<DatabaseObjectType>(0));
			this.m_nestedValueType = nestedValueType;
			foreach (DatabaseObjectType databaseObjectType in this.m_allowedNestingParents)
			{
				databaseObjectType.m_allowedNestingChildren.Add(this);
			}
			foreach (DatabaseObjectType databaseObjectType2 in allowedInheritanceParents)
			{
				databaseObjectType2.m_allowedInheritanceChildren.Add(this);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000032FC File Offset: 0x000014FC
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x0400000E RID: 14
		private string m_name;

		// Token: 0x0400000F RID: 15
		private string m_defaultInstanceName;

		// Token: 0x04000010 RID: 16
		private string m_iconName;

		// Token: 0x04000011 RID: 17
		private int m_order;

		// Token: 0x04000012 RID: 18
		private bool m_supportsValue;

		// Token: 0x04000013 RID: 19
		private bool m_mustInherit;

		// Token: 0x04000014 RID: 20
		private int m_nameLengthLimit;

		// Token: 0x04000015 RID: 21
		private bool m_saveStandalone;

		// Token: 0x04000016 RID: 22
		private List<DatabaseObjectType> m_allowedNestingParents;

		// Token: 0x04000017 RID: 23
		private List<DatabaseObjectType> m_allowedInheritanceParents;

		// Token: 0x04000018 RID: 24
		private List<DatabaseObjectType> m_allowedNestingChildren = new List<DatabaseObjectType>();

		// Token: 0x04000019 RID: 25
		private List<DatabaseObjectType> m_allowedInheritanceChildren = new List<DatabaseObjectType>();

		// Token: 0x0400001A RID: 26
		private DatabaseObjectType m_nestedValueType;
	}
}
