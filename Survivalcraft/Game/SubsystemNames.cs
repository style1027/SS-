using System;
using System.Collections.Generic;
using GameEntitySystem;

namespace Game
{
	// Token: 0x020001E8 RID: 488
	public class SubsystemNames : Subsystem
	{
		// Token: 0x06000E86 RID: 3718 RVA: 0x00090C9A File Offset: 0x0008EE9A
		public Component FindComponentByName(string name, Type componentType, string componentName)
		{
			Entity entity = this.FindEntityByName(name);
			if (entity == null)
			{
				return null;
			}
			return entity.FindComponent(componentType, componentName, false);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00090CB4 File Offset: 0x0008EEB4
		public T FindComponentByName<T>(string name, string componentName) where T : Component
		{
			Entity entity = this.FindEntityByName(name);
			if (entity == null)
			{
				return default(T);
			}
			return entity.FindComponent<T>(componentName, false);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00090CE0 File Offset: 0x0008EEE0
		public Entity FindEntityByName(string name)
		{
			ComponentName value;
			this.m_componentsByName.TryGetValue(name, out value);
			if (value == null)
			{
				return null;
			}
			return value.Entity;
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00090D08 File Offset: 0x0008EF08
		public static string GetEntityName(Entity entity)
		{
			ComponentName componentName = entity.FindComponent<ComponentName>();
			if (componentName != null)
			{
				return componentName.Name;
			}
			return string.Empty;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00090D2C File Offset: 0x0008EF2C
		public override void OnEntityAdded(Entity entity)
		{
			foreach (ComponentName item in entity.FindComponents<ComponentName>())
			{
				this.m_componentsByName.Add(item.Name, item);
			}
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x00090D90 File Offset: 0x0008EF90
		public override void OnEntityRemoved(Entity entity)
		{
			foreach (ComponentName item in entity.FindComponents<ComponentName>())
			{
				this.m_componentsByName.Remove(item.Name);
			}
		}

		// Token: 0x04000893 RID: 2195
		public Dictionary<string, ComponentName> m_componentsByName = new Dictionary<string, ComponentName>();
	}
}
