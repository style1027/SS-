using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200034C RID: 844
	public class SmokeTrailParticleSystem : ParticleSystem<SmokeTrailParticleSystem.Particle>, ITrailParticleSystem
	{
		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06001C4B RID: 7243 RVA: 0x000FED8E File Offset: 0x000FCF8E
		// (set) Token: 0x06001C4C RID: 7244 RVA: 0x000FED96 File Offset: 0x000FCF96
		public Vector3 Position { get; set; }

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x000FED9F File Offset: 0x000FCF9F
		// (set) Token: 0x06001C4E RID: 7246 RVA: 0x000FEDA7 File Offset: 0x000FCFA7
		public bool IsStopped { get; set; }

		// Token: 0x06001C4F RID: 7247 RVA: 0x000FEDB0 File Offset: 0x000FCFB0
		public SmokeTrailParticleSystem(int particlesCount, float size, float maxDuration, Color color) : base(particlesCount)
		{
			this.m_size = size;
			this.m_maxDuration = maxDuration;
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
			this.m_textureSlotMultiplier = this.m_random.Float(1.1f, 1.9f);
			this.m_textureSlotOffset = (float)((this.m_random.Float(0f, 1f) < 0.33f) ? 3 : 0);
			this.m_color = color;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000FEE40 File Offset: 0x000FD040
		public override bool Simulate(float dt)
		{
			this.m_duration += dt;
			if (this.m_duration > this.m_maxDuration)
			{
				this.IsStopped = true;
			}
			float num = MathUtils.Clamp(50f / this.m_size, 10f, 40f);
			this.m_toGenerate += num * dt;
			float num2 = MathUtils.Pow(0.1f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				SmokeTrailParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Time += dt;
					if (particle.Time <= particle.Duration)
					{
						particle.Position += particle.Velocity * dt;
						particle.Velocity *= num2;
						SmokeTrailParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + 10f * dt;
						particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / particle.Duration * this.m_textureSlotMultiplier + this.m_textureSlotOffset, 8f);
						particle.Size = new Vector2(this.m_size * (0.15f + 0.8f * particle.Time / particle.Duration));
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (!this.IsStopped && this.m_toGenerate >= 1f)
				{
					particle.IsActive = true;
					Vector3 v = new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
					particle.Position = this.Position + 0.025f * v;
					particle.Color = this.m_color;
					particle.Velocity = 0.2f * v;
					particle.Time = 0f;
					particle.Size = new Vector2(0.15f * this.m_size);
					particle.Duration = (float)base.Particles.Length / num * this.m_random.Float(0.8f, 1.05f);
					particle.FlipX = this.m_random.Bool();
					particle.FlipY = this.m_random.Bool();
					this.m_toGenerate -= 1f;
				}
			}
			return this.IsStopped && !flag;
		}

		// Token: 0x040013B9 RID: 5049
		public Game.Random m_random = new Game.Random();

		// Token: 0x040013BA RID: 5050
		public float m_toGenerate;

		// Token: 0x040013BB RID: 5051
		public float m_textureSlotMultiplier;

		// Token: 0x040013BC RID: 5052
		public float m_textureSlotOffset;

		// Token: 0x040013BD RID: 5053
		public float m_duration;

		// Token: 0x040013BE RID: 5054
		public float m_size;

		// Token: 0x040013BF RID: 5055
		public float m_maxDuration;

		// Token: 0x040013C0 RID: 5056
		public Color m_color;

		// Token: 0x020006D1 RID: 1745
		public class Particle : Game.Particle
		{
			// Token: 0x040022C0 RID: 8896
			public float Time;

			// Token: 0x040022C1 RID: 8897
			public float Duration;

			// Token: 0x040022C2 RID: 8898
			public Vector3 Velocity;
		}
	}
}
