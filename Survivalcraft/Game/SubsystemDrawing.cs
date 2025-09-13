using System;
using System.Collections.Generic;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001C6 RID: 454
	public class SubsystemDrawing : Subsystem
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x000816DA File Offset: 0x0007F8DA
		public int DrawablesCount
		{
			get
			{
				return this.m_drawables.Count;
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x000816E7 File Offset: 0x0007F8E7
		public void AddDrawable(IDrawable drawable)
		{
			this.m_drawables.Add(drawable, true);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x000816F6 File Offset: 0x0007F8F6
		public void RemoveDrawable(IDrawable drawable)
		{
			this.m_drawables.Remove(drawable);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00081705 File Offset: 0x0007F905
		public void Draw(Camera camera)
		{
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00081708 File Offset: 0x0007F908
		public override void Load(ValuesDictionary valuesDictionary)
		{
			foreach (IDrawable item in base.Project.FindSubsystems<IDrawable>())
			{
				this.AddDrawable(item);
			}
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0008175C File Offset: 0x0007F95C
		public override void OnEntityAdded(Entity entity)
		{
			foreach (IDrawable item in entity.FindComponents<IDrawable>())
			{
				this.AddDrawable(item);
			}
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x000817B4 File Offset: 0x0007F9B4
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (IDrawable item in entity.FindComponents<IDrawable>())
			{
				this.RemoveDrawable(item);
			}
		}

		// Token: 0x040007BD RID: 1981
		public Dictionary<IDrawable, bool> m_drawables = new Dictionary<IDrawable, bool>();

		// Token: 0x040007BE RID: 1982
		public SortedMultiCollection<int, IDrawable> m_sortedDrawables = new SortedMultiCollection<int, IDrawable>();
	}
}
