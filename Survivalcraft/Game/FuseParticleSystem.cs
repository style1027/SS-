using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002D7 RID: 727
	public class FuseParticleSystem : ParticleSystem<FuseParticleSystem.Particle>
	{
		// Token: 0x06001944 RID: 6468 RVA: 0x000EBBC4 File Offset: 0x000E9DC4
		public FuseParticleSystem(Vector3 position) : base(15)
		{
			this.m_position = position;
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x000EBBF8 File Offset: 0x000E9DF8
		public override bool Simulate(float dt)
		{
			if (this.m_visible)
			{
				this.m_toGenerate += 15f * dt;
				for (int i = 0; i < base.Particles.Length; i++)
				{
					FuseParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						particle.Time += dt;
						particle.TimeToLive -= dt;
						if (particle.TimeToLive > 0f)
						{
							FuseParticleSystem.Particle particle2 = particle;
							particle2.Position.Y = particle2.Position.Y + particle.Speed * dt;
							particle.Speed = MathUtils.Max(particle.Speed - 1.5f * dt, particle.TargetSpeed);
							particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / 0.75f, 8f);
							particle.Size = new Vector2(0.07f * (1f + 2f * particle.Time));
						}
						else
						{
							particle.IsActive = false;
						}
					}
					else if (this.m_toGenerate >= 1f)
					{
						particle.IsActive = true;
						particle.Position = this.m_position + 0.02f * new Vector3(0f, this.m_random.Float(-1f, 1f), 0f);
						particle.Color = Color.White;
						particle.TargetSpeed = this.m_random.Float(0.45f, 0.55f) * 0.4f;
						particle.Speed = this.m_random.Float(0.45f, 0.55f) * 2.5f;
						particle.Time = 0f;
						particle.Size = Vector2.Zero;
						particle.TimeToLive = this.m_random.Float(0.3f, 1f);
						particle.FlipX = (this.m_random.Int(0, 1) == 0);
						particle.FlipY = (this.m_random.Int(0, 1) == 0);
						this.m_toGenerate -= 1f;
					}
				}
				this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			}
			this.m_visible = false;
			return false;
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x000EBE3C File Offset: 0x000EA03C
		public override void Draw(Camera camera)
		{
			float num = Vector3.Dot(this.m_position - camera.ViewPosition, camera.ViewDirection);
			if (num > -0.5f && num <= 32f && Vector3.DistanceSquared(this.m_position, camera.ViewPosition) <= 1024f)
			{
				this.m_visible = true;
				base.Draw(camera);
			}
		}

		// Token: 0x04001115 RID: 4373
		public Game.Random m_random = new Game.Random();

		// Token: 0x04001116 RID: 4374
		public Vector3 m_position;

		// Token: 0x04001117 RID: 4375
		public float m_toGenerate;

		// Token: 0x04001118 RID: 4376
		public bool m_visible;

		// Token: 0x02000685 RID: 1669
		public class Particle : Game.Particle
		{
			// Token: 0x040021DF RID: 8671
			public float Time;

			// Token: 0x040021E0 RID: 8672
			public float TimeToLive;

			// Token: 0x040021E1 RID: 8673
			public float Speed;

			// Token: 0x040021E2 RID: 8674
			public float TargetSpeed;
		}
	}
}
