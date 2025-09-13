using System;
using System.Collections.Generic;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200020A RID: 522
	public class SubsystemUpdate : Subsystem
	{
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x000A23CC File Offset: 0x000A05CC
		public int UpdateablesCount
		{
			get
			{
				return this.m_updateables.Count;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x000A23D9 File Offset: 0x000A05D9
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x000A23E1 File Offset: 0x000A05E1
		public int UpdatesPerFrame { get; set; }

		// Token: 0x06001045 RID: 4165 RVA: 0x000A23EC File Offset: 0x000A05EC
		public void Update()
		{
			for (int i = 0; i < this.UpdatesPerFrame; i++)
			{
				this.m_subsystemTime.NextFrame();
				bool flag = false;
				foreach (KeyValuePair<IUpdateable, bool> item in this.m_toAddOrRemove)
				{
					if (item.Value)
					{
						if (!this.m_updateables.ContainsKey(item.Key))
						{
							this.m_updateables.Add(item.Key, new SubsystemUpdate.UpdateableInfo
							{
								UpdateOrder = item.Key.UpdateOrder
							});
							flag = true;
						}
					}
					else
					{
						this.m_updateables.Remove(item.Key);
						flag = true;
					}
				}
				this.m_toAddOrRemove.Clear();
				foreach (KeyValuePair<IUpdateable, SubsystemUpdate.UpdateableInfo> updateable in this.m_updateables)
				{
					UpdateOrder updateOrder = updateable.Key.UpdateOrder;
					if (updateOrder != updateable.Value.UpdateOrder)
					{
						flag = true;
						updateable.Value.UpdateOrder = updateOrder;
					}
				}
				if (flag)
				{
					this.m_sortedUpdateables.Clear();
					foreach (IUpdateable key in this.m_updateables.Keys)
					{
						this.m_sortedUpdateables.Add(key);
					}
					this.m_sortedUpdateables.Sort(SubsystemUpdate.Comparer.Instance);
				}
				float dt = MathUtils.Clamp(this.m_subsystemTime.GameTimeDelta, 0f, 0.1f);
				foreach (IUpdateable sortedUpdateable in this.m_sortedUpdateables)
				{
					try
					{
						sortedUpdateable.Update(dt);
					}
					catch
					{
					}
				}
				ModsManager.HookAction("SubsystemUpdate", delegate(ModLoader loader)
				{
					loader.SubsystemUpdate(dt);
					return false;
				});
			}
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x000A2638 File Offset: 0x000A0838
		public void AddUpdateable(IUpdateable updateable)
		{
			this.m_toAddOrRemove[updateable] = true;
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x000A2647 File Offset: 0x000A0847
		public void RemoveUpdateable(IUpdateable updateable)
		{
			this.m_toAddOrRemove[updateable] = false;
		}

		// Token: 0x06001048 RID: 4168 RVA: 0x000A2658 File Offset: 0x000A0858
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			foreach (IUpdateable item in base.Project.FindSubsystems<IUpdateable>())
			{
				this.AddUpdateable(item);
			}
			this.UpdatesPerFrame = 1;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x000A26C4 File Offset: 0x000A08C4
		public override void OnEntityAdded(Entity entity)
		{
			foreach (IUpdateable item in entity.FindComponents<IUpdateable>())
			{
				this.AddUpdateable(item);
			}
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x000A271C File Offset: 0x000A091C
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (IUpdateable item in entity.FindComponents<IUpdateable>())
			{
				this.RemoveUpdateable(item);
			}
		}

		// Token: 0x040009B5 RID: 2485
		public SubsystemTime m_subsystemTime;

		// Token: 0x040009B6 RID: 2486
		public Dictionary<IUpdateable, SubsystemUpdate.UpdateableInfo> m_updateables = new Dictionary<IUpdateable, SubsystemUpdate.UpdateableInfo>();

		// Token: 0x040009B7 RID: 2487
		public Dictionary<IUpdateable, bool> m_toAddOrRemove = new Dictionary<IUpdateable, bool>();

		// Token: 0x040009B8 RID: 2488
		public List<IUpdateable> m_sortedUpdateables = new List<IUpdateable>();

		// Token: 0x02000601 RID: 1537
		public class UpdateableInfo
		{
			// Token: 0x04002053 RID: 8275
			public UpdateOrder UpdateOrder;
		}

		// Token: 0x02000602 RID: 1538
		public class Comparer : IComparer<IUpdateable>
		{
			// Token: 0x06002E4E RID: 11854 RVA: 0x001618B0 File Offset: 0x0015FAB0
			public int Compare(IUpdateable u1, IUpdateable u2)
			{
				int num = u1.UpdateOrder - u2.UpdateOrder;
				if (num != 0)
				{
					return num;
				}
				return u1.GetHashCode() - u2.GetHashCode();
			}

			// Token: 0x04002054 RID: 8276
			public static SubsystemUpdate.Comparer Instance = new SubsystemUpdate.Comparer();
		}
	}
}
