using System;
using System.Collections.Generic;

namespace GameEntitySystem
{
	// Token: 0x0200000F RID: 15
	public class EntityToIdMap
	{
		// Token: 0x060000A7 RID: 167 RVA: 0x00005670 File Offset: 0x00003870
		public EntityToIdMap(Dictionary<Entity, int> map)
		{
			this.m_map = map;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005680 File Offset: 0x00003880
		public int FindId(Entity entity)
		{
			int value;
			if (entity != null && this.m_map.TryGetValue(entity, out value))
			{
				return value;
			}
			return 0;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000056A3 File Offset: 0x000038A3
		public int FindId(Component component)
		{
			if (component == null)
			{
				return 0;
			}
			return this.FindId(component.Entity);
		}

		// Token: 0x0400002C RID: 44
		private Dictionary<Entity, int> m_map;
	}
}
