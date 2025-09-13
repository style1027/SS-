using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000312 RID: 786
	public class OnFireParticleSystem : ParticleSystem<OnFireParticleSystem.Particle>
	{
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x000F3468 File Offset: 0x000F1668
		// (set) Token: 0x06001A4E RID: 6734 RVA: 0x000F3470 File Offset: 0x000F1670
		public bool IsStopped { get; set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x000F3479 File Offset: 0x000F1679
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x000F3481 File Offset: 0x000F1681
		public Vector3 Position { get; set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x000F348A File Offset: 0x000F168A
		// (set) Token: 0x06001A52 RID: 6738 RVA: 0x000F3492 File Offset: 0x000F1692
		public float Radius { get; set; }

		// Token: 0x06001A53 RID: 6739 RVA: 0x000F349B File Offset: 0x000F169B
		public OnFireParticleSystem() : base(25)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000F34C8 File Offset: 0x000F16C8
		public override bool Simulate(float dt)
		{
			bool flag = false;
			if (this.m_visible)
			{
				this.m_toGenerate += 20f * dt;
				float num = MathUtils.Pow(0.02f, dt);
				for (int i = 0; i < base.Particles.Length; i++)
				{
					OnFireParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						flag = true;
						particle.Time += dt;
						if (particle.Time <= particle.Duration)
						{
							particle.Position += particle.Velocity * dt;
							particle.Velocity *= num;
							OnFireParticleSystem.Particle particle2 = particle;
							particle2.Velocity.Y = particle2.Velocity.Y + 10f * dt;
							particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / particle.Duration * 1.2f, 8f);
						}
						else
						{
							particle.IsActive = false;
						}
					}
					else if (!this.IsStopped)
					{
						if (this.m_toGenerate >= 1f)
						{
							particle.IsActive = true;
							Vector3 v = new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(0f, 1f), this.m_random.Float(-1f, 1f));
							particle.Position = this.Position + 0.75f * this.Radius * v;
							particle.Color = Color.White;
							particle.Velocity = 1.5f * v;
							particle.Size = new Vector2(0.5f);
							particle.Time = 0f;
							particle.Duration = this.m_random.Float(0.5f, 1.5f);
							particle.FlipX = this.m_random.Bool();
							particle.FlipY = this.m_random.Bool();
							this.m_toGenerate -= 1f;
						}
					}
					else
					{
						this.m_toGenerate = 0f;
					}
				}
				this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
				this.m_visible = false;
			}
			return this.IsStopped && !flag;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x000F3718 File Offset: 0x000F1918
		public override void Draw(Camera camera)
		{
			float num = Vector3.Dot(this.Position - camera.ViewPosition, camera.ViewDirection);
			if (num > -5f && num <= 48f)
			{
				this.m_visible = true;
				base.Draw(camera);
			}
		}

		// Token: 0x040011E6 RID: 4582
		public Game.Random m_random = new Game.Random();

		// Token: 0x040011E7 RID: 4583
		public float m_toGenerate;

		// Token: 0x040011E8 RID: 4584
		public bool m_visible;

		// Token: 0x020006A2 RID: 1698
		public class Particle : Game.Particle
		{
			// Token: 0x0400224B RID: 8779
			public float Time;

			// Token: 0x0400224C RID: 8780
			public float Duration;

			// Token: 0x0400224D RID: 8781
			public Vector3 Velocity;
		}
	}
}
