using System;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x0200024B RID: 587
	public class ComponentName : Component
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x000C6149 File Offset: 0x000C4349
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x000C6151 File Offset: 0x000C4351
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_name = valuesDictionary.GetValue<string>("Name");
		}

		// Token: 0x04000D4C RID: 3404
		public string m_name;
	}
}
