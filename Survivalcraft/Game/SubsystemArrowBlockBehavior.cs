using System;
using Engine;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001AD RID: 429
	public class SubsystemArrowBlockBehavior : SubsystemBlockBehavior
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x00073997 File Offset: 0x00071B97
		public override int[] HandledBlocks
		{
			get
			{
				return new int[0];
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x000739A0 File Offset: 0x00071BA0
		public override void OnFiredAsProjectile(Projectile projectile)
		{
			if (ArrowBlock.GetArrowType(Terrain.ExtractData(projectile.Value)) == ArrowBlock.ArrowType.FireArrow)
			{
				this.m_subsystemProjectiles.AddTrail(projectile, Vector3.Zero, new SmokeTrailParticleSystem(20, 0.5f, float.MaxValue, Color.White));
				projectile.ProjectileStoppedAction = ProjectileStoppedAction.Disappear;
				projectile.IsIncendiary = true;
			}
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x000739F8 File Offset: 0x00071BF8
		public override bool OnHitAsProjectile(CellFace? cellFace, ComponentBody componentBody, WorldItem worldItem)
		{
			ArrowBlock.ArrowType arrowType = ArrowBlock.GetArrowType(Terrain.ExtractData(worldItem.Value));
			if (worldItem.Velocity.Length() > 10f)
			{
				float num = 0.1f;
				if (arrowType == ArrowBlock.ArrowType.FireArrow)
				{
					num = 0.5f;
				}
				if (arrowType == ArrowBlock.ArrowType.WoodenArrow)
				{
					num = 0.2f;
				}
				if (arrowType == ArrowBlock.ArrowType.DiamondArrow)
				{
					num = 0f;
				}
				if (arrowType == ArrowBlock.ArrowType.IronBolt)
				{
					num = 0.05f;
				}
				if (arrowType == ArrowBlock.ArrowType.DiamondBolt)
				{
					num = 0f;
				}
				if (this.m_random.Float(0f, 1f) < num)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x00073A7A File Offset: 0x00071C7A
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemProjectiles = base.Project.FindSubsystem<SubsystemProjectiles>(true);
		}

		// Token: 0x04000746 RID: 1862
		public SubsystemProjectiles m_subsystemProjectiles;

		// Token: 0x04000747 RID: 1863
		public Game.Random m_random = new Game.Random();
	}
}
