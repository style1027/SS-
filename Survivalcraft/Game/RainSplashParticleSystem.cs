using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000333 RID: 819
	public class RainSplashParticleSystem : ParticleSystem<RainSplashParticleSystem.Particle>
	{
		// Token: 0x06001B1F RID: 6943 RVA: 0x000FA583 File Offset: 0x000F8783
		public RainSplashParticleSystem() : base(150)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/RainSplashParticle", null);
			base.TextureSlotsCount = 1;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000FA5B4 File Offset: 0x000F87B4
		public void AddSplash(int value, Vector3 position, Color color)
		{
			int i = 0;
			while (i < base.Particles.Length)
			{
				RainSplashParticleSystem.Particle particle = base.Particles[i];
				if (!particle.IsActive)
				{
					Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
					particle.IsActive = true;
					particle.Position = position;
					particle.BaseColor = color;
					if (block is WaterBlock)
					{
						RainSplashParticleSystem.Particle particle2 = particle;
						particle2.Position.Y = particle2.Position.Y + 0.05f;
						particle.BaseSize1 = 0.02f;
						particle.BaseSize2 = 0.09f;
						particle.Duration = (particle.TimeToLive = this.m_random.Float(0.3f, 0.5f));
						particle.Velocity = Vector3.Zero;
						particle.Gravity = 0f;
						particle.BillboardingMode = ParticleBillboardingMode.Horizontal;
						particle.FadeFactor = 1.6f;
						break;
					}
					if (block.IsCollidable)
					{
						particle.BaseSize1 = 0.03f;
						particle.BaseSize2 = 0.08f;
						particle.Duration = (particle.TimeToLive = this.m_random.Float(0.25f, 0.3f));
						particle.Velocity = this.m_random.Float(0.7f, 0.9f) * Vector3.UnitY;
						particle.Gravity = -10f;
						particle.BillboardingMode = ParticleBillboardingMode.Camera;
						particle.FadeFactor = 2.8f;
						break;
					}
					if (this.m_random.Bool(0.33f))
					{
						particle.BaseSize1 = this.m_random.Float(0.015f, 0.025f);
						particle.BaseSize2 = particle.BaseSize1;
						particle.Duration = (particle.TimeToLive = this.m_random.Float(0.25f, 0.3f));
						particle.Velocity = this.m_random.Vector3(0f, 1.5f) * new Vector3(1f, 0f, 1f);
						particle.Gravity = -10f;
						particle.BillboardingMode = ParticleBillboardingMode.Camera;
						particle.FadeFactor = 2.8f;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			this.m_isActive = true;
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x000FA7DC File Offset: 0x000F89DC
		public override bool Simulate(float dt)
		{
			if (this.m_isActive)
			{
				dt = MathUtils.Clamp(dt, 0f, 0.1f);
				float num = MathUtils.Pow(0.0005f, dt);
				bool flag = false;
				for (int i = 0; i < base.Particles.Length; i++)
				{
					RainSplashParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						particle.Position += particle.Velocity * dt;
						RainSplashParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + particle.Gravity * dt;
						particle.Velocity *= num;
						particle.Size = new Vector2(MathUtils.Lerp(particle.BaseSize1, particle.BaseSize2, (particle.Duration - particle.TimeToLive) / particle.Duration));
						particle.Color = particle.BaseColor * MathUtils.Saturate(particle.FadeFactor * particle.TimeToLive);
						particle.TimeToLive -= dt;
						particle.FlipX = this.m_random.Bool();
						particle.FlipY = this.m_random.Bool();
						if (particle.TimeToLive <= 0f)
						{
							particle.IsActive = false;
						}
						else
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					this.m_isActive = false;
				}
			}
			return false;
		}

		// Token: 0x040012FF RID: 4863
		public Game.Random m_random = new Game.Random();

		// Token: 0x04001300 RID: 4864
		public bool m_isActive;

		// Token: 0x020006C1 RID: 1729
		public class Particle : Game.Particle
		{
			// Token: 0x0400229B RID: 8859
			public Vector3 Velocity;

			// Token: 0x0400229C RID: 8860
			public float Duration;

			// Token: 0x0400229D RID: 8861
			public float TimeToLive;

			// Token: 0x0400229E RID: 8862
			public Color BaseColor;

			// Token: 0x0400229F RID: 8863
			public float BaseSize1;

			// Token: 0x040022A0 RID: 8864
			public float BaseSize2;

			// Token: 0x040022A1 RID: 8865
			public float Gravity;

			// Token: 0x040022A2 RID: 8866
			public float FadeFactor;
		}
	}
}
