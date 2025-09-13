using System;

namespace GameEntitySystem
{
	// Token: 0x0200000C RID: 12
	public class EntityAddRemoveEventArgs : EventArgs
	{
		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000051E8 File Offset: 0x000033E8
		public Entity Entity
		{
			get
			{
				return this.m_entity;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000051F0 File Offset: 0x000033F0
		public EntityAddRemoveEventArgs(Entity entity)
		{
			this.m_entity = entity;
		}

		// Token: 0x04000028 RID: 40
		private Entity m_entity;
	}
}
