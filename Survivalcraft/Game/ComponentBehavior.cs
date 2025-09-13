using System;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000214 RID: 532
	public abstract class ComponentBehavior : Component
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060010B7 RID: 4279
		public abstract float ImportanceLevel { get; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060010B8 RID: 4280 RVA: 0x000A5D0A File Offset: 0x000A3F0A
		// (set) Token: 0x060010B9 RID: 4281 RVA: 0x000A5D12 File Offset: 0x000A3F12
		public virtual bool IsActive
		{
			get
			{
				return this.m_active;
			}
			set
			{
				this.m_active = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x000A5D1B File Offset: 0x000A3F1B
		public virtual string DebugInfo
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x000A5D22 File Offset: 0x000A3F22
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
		}

		// Token: 0x04000A0E RID: 2574
		public bool m_active;

		// Token: 0x04000A0F RID: 2575
		public StateMachine m_stateMachine = new StateMachine();
	}
}
