using System;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001DB RID: 475
	public class SubsystemImpactExplosivesBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x0008BC1F File Offset: 0x00089E1F
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0008BC28 File Offset: 0x00089E28
		public override bool OnHitAsProjectile(CellFace? cellFace, ComponentBody componentBody, WorldItem worldItem)
		{
			return this.m_subsystemExplosions.TryExplodeBlock(Terrain.ToCell(worldItem.Position.X), Terrain.ToCell(worldItem.Position.Y), Terrain.ToCell(worldItem.Position.Z), worldItem.Value, null);
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0008BC77 File Offset: 0x00089E77
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemExplosions = base.Project.FindSubsystem<SubsystemExplosions>(true);
		}

		// Token: 0x04000848 RID: 2120
		public SubsystemExplosions m_subsystemExplosions;
	}
}
