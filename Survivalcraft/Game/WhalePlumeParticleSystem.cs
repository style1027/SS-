using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003AB RID: 939
	public class WhalePlumeParticleSystem : ParticleSystem<WhalePlumeParticleSystem.Particle>
	{
		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001EF3 RID: 7923 RVA: 0x00119577 File Offset: 0x00117777
		// (set) Token: 0x06001EF4 RID: 7924 RVA: 0x0011957F File Offset: 0x0011777F
		public bool IsStopped { get; set; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x00119588 File Offset: 0x00117788
		// (set) Token: 0x06001EF6 RID: 7926 RVA: 0x00119590 File Offset: 0x00117790
		public Vector3 Position { get; set; }

		// Token: 0x06001EF7 RID: 7927 RVA: 0x00119599 File Offset: 0x00117799
		public WhalePlumeParticleSystem(SubsystemTerrain terrain, float size, float duration) : base(100)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/WaterSplashParticle", null);
			base.TextureSlotsCount = 2;
			this.m_size = size;
			this.m_duration = duration;
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x001195D4 File Offset: 0x001177D4
		public override bool Simulate(float dt)
		{
			this.m_time += dt;
			if (this.m_time < this.m_duration && !this.IsStopped)
			{
				this.m_toGenerate += 60f * dt;
			}
			else
			{
				this.m_toGenerate = 0f;
			}
			float num = MathUtils.Pow(0.001f, dt);
			float num2 = MathUtils.Lerp(4f, 10f, MathUtils.Saturate(2f * this.m_time / this.m_duration));
			Vector3 v = new Vector3(0f, 1f, 2f);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				WhalePlumeParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Time += dt;
					if (particle.Time <= particle.Duration)
					{
						particle.Position += particle.Velocity * dt;
						particle.Velocity *= num;
						particle.Velocity += v * dt;
						particle.TextureSlot = (int)MathUtils.Min(4f * particle.Time / particle.Duration * 1.2f, 3f);
						particle.Size = new Vector2(this.m_size) * MathUtils.Lerp(0.1f, 0.2f, particle.Time / particle.Duration);
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (this.m_toGenerate >= 1f)
				{
					particle.IsActive = true;
					Vector3 v2 = 0.1f * this.m_size * new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(0f, 2f), this.m_random.Float(-1f, 1f));
					particle.Position = this.Position + v2;
					particle.Color = new Color(200, 220, 210);
					particle.Velocity = 1f * this.m_size * new Vector3(this.m_random.Float(-1f, 1f), num2 * this.m_random.Float(0.3f, 1f), this.m_random.Float(-1f, 1f));
					particle.Size = Vector2.Zero;
					particle.Time = 0f;
					particle.Duration = this.m_random.Float(1f, 3f);
					particle.FlipX = this.m_random.Bool();
					particle.FlipY = this.m_random.Bool();
					this.m_toGenerate -= 1f;
				}
			}
			this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			return !flag && (this.m_time >= this.m_duration || this.IsStopped);
		}

		// Token: 0x04001582 RID: 5506
		public Game.Random m_random = new Game.Random();

		// Token: 0x04001583 RID: 5507
		public float m_time;

		// Token: 0x04001584 RID: 5508
		public float m_duration;

		// Token: 0x04001585 RID: 5509
		public float m_size;

		// Token: 0x04001586 RID: 5510
		public float m_toGenerate;

		// Token: 0x020006FF RID: 1791
		public class Particle : Game.Particle
		{
			// Token: 0x04002377 RID: 9079
			public Vector3 Velocity;

			// Token: 0x04002378 RID: 9080
			public float Time;

			// Token: 0x04002379 RID: 9081
			public float Duration;
		}
	}
}
