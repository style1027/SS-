using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002C8 RID: 712
	public class FireworksTrailParticleSystem : ParticleSystem<FireworksTrailParticleSystem.Particle>, ITrailParticleSystem
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x000E6E84 File Offset: 0x000E5084
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x000E6E8C File Offset: 0x000E508C
		public Vector3 Position { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x000E6E95 File Offset: 0x000E5095
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x000E6E9D File Offset: 0x000E509D
		public bool IsStopped { get; set; }

		// Token: 0x060018C0 RID: 6336 RVA: 0x000E6EA6 File Offset: 0x000E50A6
		public FireworksTrailParticleSystem() : base(60)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x060018C1 RID: 6337 RVA: 0x000E6ED4 File Offset: 0x000E50D4
		public override bool Simulate(float dt)
		{
			float num = 120f;
			this.m_toGenerate += num * dt;
			if (this.m_lastPosition == null)
			{
				this.m_lastPosition = new Vector3?(this.Position);
			}
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				FireworksTrailParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Time += dt;
					if (particle.Time <= particle.Duration)
					{
						particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / particle.Duration, 8f);
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (!this.IsStopped && this.m_toGenerate >= 1f)
				{
					particle.IsActive = true;
					particle.Position = Vector3.Lerp(this.m_lastPosition.Value, this.Position, this.m_random.Float(0f, 1f));
					particle.Color = Color.White;
					particle.Time = this.m_random.Float(0f, 0.75f);
					particle.Size = new Vector2(this.m_random.Float(0.12f, 0.16f));
					particle.Duration = 1f;
					particle.FlipX = this.m_random.Bool();
					particle.FlipY = this.m_random.Bool();
					this.m_toGenerate -= 1f;
				}
			}
			this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			this.m_lastPosition = new Vector3?(this.Position);
			return this.IsStopped && !flag;
		}

		// Token: 0x040010C6 RID: 4294
		public Game.Random m_random = new Game.Random();

		// Token: 0x040010C7 RID: 4295
		public float m_toGenerate;

		// Token: 0x040010C8 RID: 4296
		public Vector3? m_lastPosition;

		// Token: 0x0200067D RID: 1661
		public class Particle : Game.Particle
		{
			// Token: 0x040021BE RID: 8638
			public float Time;

			// Token: 0x040021BF RID: 8639
			public float Duration;
		}
	}
}
