using System;
using Engine;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000249 RID: 585
	public class ComponentMount : Component
	{
		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x000C5D00 File Offset: 0x000C3F00
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x000C5D08 File Offset: 0x000C3F08
		public ComponentBody ComponentBody { get; set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x000C5D11 File Offset: 0x000C3F11
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x000C5D19 File Offset: 0x000C3F19
		public Vector3 MountOffset { get; set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x000C5D22 File Offset: 0x000C3F22
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x000C5D2A File Offset: 0x000C3F2A
		public Vector3 DismountOffset { get; set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600147C RID: 5244 RVA: 0x000C5D34 File Offset: 0x000C3F34
		public ComponentRider Rider
		{
			get
			{
				foreach (ComponentBody childBody in this.ComponentBody.ChildBodies)
				{
					ComponentRider componentRider = childBody.Entity.FindComponent<ComponentRider>();
					if (componentRider != null)
					{
						return componentRider;
					}
				}
				return null;
			}
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x000C5DA0 File Offset: 0x000C3FA0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.ComponentBody = base.Entity.FindComponent<ComponentBody>(true);
			this.MountOffset = valuesDictionary.GetValue<Vector3>("MountOffset");
			this.DismountOffset = valuesDictionary.GetValue<Vector3>("DismountOffset");
		}
	}
}
