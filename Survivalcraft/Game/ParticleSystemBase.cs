using System;

namespace Game
{
	// Token: 0x02000319 RID: 793
	public abstract class ParticleSystemBase
	{
		// Token: 0x06001A69 RID: 6761
		public abstract void Draw(Camera camera);

		// Token: 0x06001A6A RID: 6762
		public abstract bool Simulate(float dt);

		// Token: 0x06001A6B RID: 6763 RVA: 0x000F4682 File Offset: 0x000F2882
		public virtual void OnAdded()
		{
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x000F4684 File Offset: 0x000F2884
		public virtual void OnRemoved()
		{
		}

		// Token: 0x0400120C RID: 4620
		public SubsystemParticles SubsystemParticles;
	}
}
