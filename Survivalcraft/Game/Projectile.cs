using System;
using Engine;

namespace Game
{
	// Token: 0x0200032F RID: 815
	public class Projectile : WorldItem
	{
		// Token: 0x040012E0 RID: 4832
		public Vector3 Rotation;

		// Token: 0x040012E1 RID: 4833
		public Vector3 AngularVelocity;

		// Token: 0x040012E2 RID: 4834
		public bool IsInWater;

		// Token: 0x040012E3 RID: 4835
		public double LastNoiseTime;

		// Token: 0x040012E4 RID: 4836
		public ComponentCreature Owner;

		// Token: 0x040012E5 RID: 4837
		public ProjectileStoppedAction ProjectileStoppedAction;

		// Token: 0x040012E6 RID: 4838
		public ITrailParticleSystem TrailParticleSystem;

		// Token: 0x040012E7 RID: 4839
		public Vector3 TrailOffset;

		// Token: 0x040012E8 RID: 4840
		public bool NoChunk;

		// Token: 0x040012E9 RID: 4841
		public bool IsIncendiary;

		// Token: 0x040012EA RID: 4842
		public bool IsFireProjectile;
	}
}
