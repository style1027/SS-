using System;
using System.Collections.Generic;
using Engine;
using TemplatesDatabase;

namespace GameEntitySystem
{
	// Token: 0x0200000A RID: 10
	public abstract class Component : IDisposable
	{
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004B13 File Offset: 0x00002D13
		public ValuesDictionary ValuesDictionary
		{
			get
			{
				return this.m_valuesDictionary;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00004B1B File Offset: 0x00002D1B
		public Entity Entity
		{
			get
			{
				return this.m_entity;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004B23 File Offset: 0x00002D23
		public Project Project
		{
			get
			{
				return this.m_entity.Project;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00004B30 File Offset: 0x00002D30
		public bool IsAddedToProject
		{
			get
			{
				return this.m_entity.IsAddedToProject;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004B3D File Offset: 0x00002D3D
		public virtual IEnumerable<Entity> GetOwnedEntities()
		{
			return ReadOnlyList<Entity>.Empty;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004B49 File Offset: 0x00002D49
		public virtual void OnEntityAdded()
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004B4B File Offset: 0x00002D4B
		public virtual void OnEntityRemoved()
		{
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004B4D File Offset: 0x00002D4D
		public virtual void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004B4F File Offset: 0x00002D4F
		public virtual void Save(ValuesDictionary valuesDictionary, EntityToIdMap entityToIdMap)
		{
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004B51 File Offset: 0x00002D51
		public virtual void Dispose()
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004B53 File Offset: 0x00002D53
		public void Initialize(Entity entity, ValuesDictionary valuesDictionary)
		{
			if (valuesDictionary.DatabaseObject.Type != entity.Project.GameDatabase.MemberComponentTemplateType)
			{
				throw new InvalidOperationException("ValuesDictionary has invalid type.");
			}
			this.m_entity = entity;
			this.m_valuesDictionary = valuesDictionary;
		}

		// Token: 0x0400001F RID: 31
		public Entity m_entity;

		// Token: 0x04000020 RID: 32
		public ValuesDictionary m_valuesDictionary;
	}
}
