using System;
using System.Collections.Generic;
using Game.NetWork;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000215 RID: 533
	public class ComponentBehaviorSelector : Component, IUpdateable
	{
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x000A5D3F File Offset: 0x000A3F3F
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x000A5D48 File Offset: 0x000A3F48
		public bool IsDisableBehavior
		{
			get
			{
				return this.m_isActive;
			}
			set
			{
				this.m_isActive = value;
				if (!value)
				{
					foreach (ComponentBehavior b in this.m_behaviors)
					{
						b.IsActive = false;
					}
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x000A5DA8 File Offset: 0x000A3FA8
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Default;
			}
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x000A5DAC File Offset: 0x000A3FAC
		public void Update(float dt)
		{
			if (this.IsDisableBehavior)
			{
				return;
			}
			ComponentBehavior componentBehavior = null;
			if (this.m_componentCreature.ComponentHealth.Health > 0f)
			{
				float num = 0f;
				foreach (ComponentBehavior behavior in this.m_behaviors)
				{
					float importanceLevel = behavior.ImportanceLevel;
					if (importanceLevel > num)
					{
						num = importanceLevel;
						componentBehavior = behavior;
					}
				}
			}
			foreach (ComponentBehavior behavior2 in this.m_behaviors)
			{
				if (behavior2 == componentBehavior)
				{
					if (!behavior2.IsActive)
					{
						behavior2.IsActive = true;
					}
				}
				else if (behavior2.IsActive)
				{
					behavior2.IsActive = false;
				}
			}
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x000A5E98 File Offset: 0x000A4098
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			base.Load(valuesDictionary, idToEntityMap);
			this.m_componentCreature = base.Entity.FindComponent<ComponentCreature>(true);
			if (CommonLib.WorkType == WorkType.Client)
			{
				this.IsDisableBehavior = true;
			}
			foreach (ComponentBehavior item in base.Entity.FindComponents<ComponentBehavior>())
			{
				this.m_behaviors.Add(item);
			}
		}

		// Token: 0x04000A10 RID: 2576
		public ComponentCreature m_componentCreature;

		// Token: 0x04000A11 RID: 2577
		public List<ComponentBehavior> m_behaviors = new List<ComponentBehavior>();

		// Token: 0x04000A12 RID: 2578
		private bool m_isActive;
	}
}
