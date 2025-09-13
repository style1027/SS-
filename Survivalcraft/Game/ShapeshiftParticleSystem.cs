using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000347 RID: 839
	public class ShapeshiftParticleSystem : ParticleSystem<ShapeshiftParticleSystem.Particle>
	{
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06001C35 RID: 7221 RVA: 0x000FDF60 File Offset: 0x000FC160
		// (set) Token: 0x06001C36 RID: 7222 RVA: 0x000FDF68 File Offset: 0x000FC168
		public bool Stopped { get; set; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06001C37 RID: 7223 RVA: 0x000FDF71 File Offset: 0x000FC171
		// (set) Token: 0x06001C38 RID: 7224 RVA: 0x000FDF79 File Offset: 0x000FC179
		public Vector3 Position { get; set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06001C39 RID: 7225 RVA: 0x000FDF82 File Offset: 0x000FC182
		// (set) Token: 0x06001C3A RID: 7226 RVA: 0x000FDF8A File Offset: 0x000FC18A
		public BoundingBox BoundingBox { get; set; }

		// Token: 0x06001C3B RID: 7227 RVA: 0x000FDF93 File Offset: 0x000FC193
		public ShapeshiftParticleSystem() : base(40)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/ShapeshiftParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000FDFC0 File Offset: 0x000FC1C0
		public override bool Simulate(float dt)
		{
			bool flag = false;
			this.m_generationSpeed = MathUtils.Min(this.m_generationSpeed + 15f * dt, 35f);
			this.m_toGenerate += this.m_generationSpeed * dt;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				ShapeshiftParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Time += dt;
					if (particle.Time <= particle.Duration)
					{
						particle.Position += particle.Velocity * dt;
						particle.FlipX = this.m_random.Bool();
						particle.FlipY = this.m_random.Bool();
						particle.TextureSlot = (int)MathUtils.Min(9.900001f * particle.Time / particle.Duration, 8f);
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (!this.Stopped)
				{
					while (this.m_toGenerate >= 1f)
					{
						particle.IsActive = true;
						particle.Position.X = this.m_random.Float(this.BoundingBox.Min.X, this.BoundingBox.Max.X);
						particle.Position.Y = this.m_random.Float(this.BoundingBox.Min.Y, this.BoundingBox.Max.Y);
						particle.Position.Z = this.m_random.Float(this.BoundingBox.Min.Z, this.BoundingBox.Max.Z);
						particle.Velocity = new Vector3(0f, this.m_random.Float(0.5f, 1.5f), 0f);
						particle.Color = Color.White;
						particle.Size = new Vector2(0.4f);
						particle.Time = 0f;
						particle.Duration = this.m_random.Float(0.75f, 1.5f);
						this.m_toGenerate -= 1f;
					}
				}
				else
				{
					this.m_toGenerate = 0f;
				}
			}
			this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			return this.Stopped && !flag;
		}

		// Token: 0x040013A8 RID: 5032
		public Game.Random m_random = new Game.Random();

		// Token: 0x040013A9 RID: 5033
		public float m_generationSpeed;

		// Token: 0x040013AA RID: 5034
		public float m_toGenerate;

		// Token: 0x020006D0 RID: 1744
		public class Particle : Game.Particle
		{
			// Token: 0x040022BD RID: 8893
			public float Time;

			// Token: 0x040022BE RID: 8894
			public float Duration;

			// Token: 0x040022BF RID: 8895
			public Vector3 Velocity;
		}
	}
}
