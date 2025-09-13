using System;
using TemplatesDatabase;

namespace GameEntitySystem
{
	// Token: 0x02000014 RID: 20
	public abstract class Subsystem : IDisposable
	{
		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006A0A File Offset: 0x00004C0A
		public Project Project
		{
			get
			{
				return this.m_project;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006A12 File Offset: 0x00004C12
		public ValuesDictionary ValuesDictionary
		{
			get
			{
				return this.m_valuesDictionary;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00006A1A File Offset: 0x00004C1A
		public virtual void OnEntityAdded(Entity entity)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006A1C File Offset: 0x00004C1C
		public virtual void OnEntityRemoved(Entity entity)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006A1E File Offset: 0x00004C1E
		public virtual void Load(ValuesDictionary valuesDictionary)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006A20 File Offset: 0x00004C20
		public virtual void Save(ValuesDictionary valuesDictionary)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00006A22 File Offset: 0x00004C22
		public virtual void Dispose()
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006A24 File Offset: 0x00004C24
		public void Initialize(Project project, ValuesDictionary valuesDictionary)
		{
			if (valuesDictionary.DatabaseObject.Type != project.GameDatabase.MemberSubsystemTemplateType)
			{
				throw new InvalidOperationException("ValuesDictionary has invalid type.");
			}
			this.m_project = project;
			this.m_valuesDictionary = valuesDictionary;
		}

		// Token: 0x04000042 RID: 66
		private Project m_project;

		// Token: 0x04000043 RID: 67
		private ValuesDictionary m_valuesDictionary;
	}
}
