using System;
using System.Collections.Generic;

namespace GameEntitySystem
{
	// Token: 0x02000011 RID: 17
	public class IdToEntityMap
	{
		// Token: 0x060000BF RID: 191 RVA: 0x0000581C File Offset: 0x00003A1C
		public IdToEntityMap(Dictionary<int, Entity> map)
		{
			this.m_map = map;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000582C File Offset: 0x00003A2C
		public Entity FindEntity(int id)
		{
			Entity value;
			if (this.m_map.TryGetValue(id, out value))
			{
				return value;
			}
			return null;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0000584C File Offset: 0x00003A4C
		public T FindComponent<T>(int id, string name) where T : Component
		{
			Entity entity = this.FindEntity(id);
			if (entity != null)
			{
				return entity.FindComponent<T>(name, false);
			}
			return default(T);
		}

		// Token: 0x04000037 RID: 55
		private Dictionary<int, Entity> m_map;
	}
}
