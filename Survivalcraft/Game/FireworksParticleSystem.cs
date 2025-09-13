using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002C7 RID: 711
	public class FireworksParticleSystem : ParticleSystem<FireworksParticleSystem.Particle>
	{
		// Token: 0x060018BA RID: 6330 RVA: 0x000E6214 File Offset: 0x000E4414
		public FireworksParticleSystem(Vector3 position, Color color, FireworksBlock.Shape shape, float flickering, float particleSize) : base(300)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireworksParticle", null);
			this.m_color = color;
			this.m_flickering = flickering;
			base.TextureSlotsCount = 2;
			if (shape == FireworksBlock.Shape.SmallBurst || shape == FireworksBlock.Shape.LargeBurst)
			{
				int num = (shape == FireworksBlock.Shape.SmallBurst) ? 100 : 200;
				while (this.m_nextParticle < num)
				{
					FireworksParticleSystem.Particle[] particles = base.Particles;
					int nextParticle = this.m_nextParticle;
					this.m_nextParticle = nextParticle + 1;
					FireworksParticleSystem.Particle particle = particles[nextParticle];
					particle.IsActive = true;
					particle.Position = position;
					particle.Size = new Vector2(0.2f * particleSize);
					particle.TimeToLive = ((shape == FireworksBlock.Shape.SmallBurst) ? this.m_random.Float(0.5f, 2f) : this.m_random.Float(1f, 3f));
					particle.Velocity = this.m_random.Vector3(0.5f, 1f);
					particle.Velocity *= (float)((shape == FireworksBlock.Shape.SmallBurst) ? 16 : 26) * particle.Velocity.LengthSquared();
					particle.TextureSlot = this.m_random.Int(0, 3);
					particle.FadeRate = this.m_random.Float(1f, 3f);
					particle.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
					particle.RotationSpeed = 0f;
				}
			}
			switch (shape)
			{
			case FireworksBlock.Shape.Circle:
			{
				float num2 = this.m_random.Float(0f, 6.2831855f);
				int num3 = 150;
				for (int i = 0; i < num3; i++)
				{
					float x2 = 6.2831855f * (float)i / (float)num3 + num2;
					Vector3 v2 = new Vector3(MathUtils.Sin(x2) + 0.1f * this.m_random.Float(-1f, 1f), 0f, MathUtils.Cos(x2) + 0.1f * this.m_random.Float(-1f, 1f));
					FireworksParticleSystem.Particle[] particles2 = base.Particles;
					int nextParticle = this.m_nextParticle;
					this.m_nextParticle = nextParticle + 1;
					FireworksParticleSystem.Particle obj2 = particles2[nextParticle];
					obj2.IsActive = true;
					obj2.Position = position;
					obj2.Size = new Vector2(0.2f * particleSize);
					obj2.TimeToLive = this.m_random.Float(1f, 3f);
					obj2.Velocity = 20f * v2;
					obj2.TextureSlot = this.m_random.Int(0, 3);
					obj2.FadeRate = this.m_random.Float(1f, 3f);
					obj2.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
					obj2.RotationSpeed = 0f;
				}
				return;
			}
			case FireworksBlock.Shape.Disc:
			{
				float num4 = this.m_random.Float(0f, 6.2831855f);
				int num5 = 13;
				for (int j = 0; j <= num5; j++)
				{
					float num6 = (float)j / (float)num5;
					int num7 = (int)MathUtils.Round(num6 * 2f * (float)num5);
					for (int k = 0; k < num7; k++)
					{
						float x3 = 6.2831855f * (float)k / (float)num7 + num4;
						Vector3 v3 = new Vector3(num6 * MathUtils.Sin(x3) + 0.1f * this.m_random.Float(-1f, 1f), 0f, num6 * MathUtils.Cos(x3) + 0.1f * this.m_random.Float(-1f, 1f));
						FireworksParticleSystem.Particle[] particles3 = base.Particles;
						int nextParticle = this.m_nextParticle;
						this.m_nextParticle = nextParticle + 1;
						FireworksParticleSystem.Particle obj3 = particles3[nextParticle];
						obj3.IsActive = true;
						obj3.Position = position;
						obj3.Size = new Vector2(0.2f * particleSize);
						obj3.TimeToLive = this.m_random.Float(1f, 3f);
						obj3.Velocity = 22f * v3;
						obj3.TextureSlot = this.m_random.Int(0, 3);
						obj3.FadeRate = this.m_random.Float(1f, 3f);
						obj3.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
						obj3.RotationSpeed = 0f;
					}
				}
				return;
			}
			case FireworksBlock.Shape.Ball:
			{
				float num8 = this.m_random.Float(0f, 6.2831855f);
				int num9 = 12;
				Vector3 v4 = default(Vector3);
				for (int num10 = 0; num10 <= num9; num10++)
				{
					float x4 = 3.1415927f * (float)num10 / (float)num9;
					v4.Y = MathUtils.Cos(x4);
					float num11 = MathUtils.Sin(x4);
					int num12 = (int)MathUtils.Round(num11 * 2f * (float)num9);
					for (int num13 = 0; num13 < num12; num13++)
					{
						float x5 = 6.2831855f * (float)num13 / (float)num12 + num8;
						v4.X = num11 * MathUtils.Sin(x5);
						v4.Z = num11 * MathUtils.Cos(x5);
						FireworksParticleSystem.Particle[] particles4 = base.Particles;
						int nextParticle = this.m_nextParticle;
						this.m_nextParticle = nextParticle + 1;
						FireworksParticleSystem.Particle obj4 = particles4[nextParticle];
						obj4.IsActive = true;
						obj4.Position = position;
						obj4.Size = new Vector2(0.2f * particleSize);
						obj4.TimeToLive = this.m_random.Float(1f, 3f);
						obj4.Velocity = 20f * v4;
						obj4.TextureSlot = this.m_random.Int(0, 3);
						obj4.FadeRate = this.m_random.Float(1f, 3f);
						obj4.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
						obj4.RotationSpeed = 0f;
					}
				}
				return;
			}
			case FireworksBlock.Shape.ShortTrails:
			case FireworksBlock.Shape.LongTrails:
			{
				float num14 = this.m_random.Float(0f, 6.2831855f);
				int num15 = 3;
				Vector3 v5 = default(Vector3);
				for (int l = 0; l <= num15; l++)
				{
					float x6 = 3.1415927f * (float)l / (float)num15;
					float num16 = MathUtils.Sin(x6);
					int num17 = (int)MathUtils.Round(num16 * (float)((shape == FireworksBlock.Shape.ShortTrails) ? 3 : 2) * (float)num15);
					for (int m = 0; m < num17; m++)
					{
						float x7 = 6.2831855f * (float)m / (float)num17 + num14;
						v5.X = num16 * MathUtils.Sin(x7) + 0.3f * this.m_random.Float(-1f, 1f);
						v5.Y = MathUtils.Cos(x6) + 0.3f * this.m_random.Float(-1f, 1f);
						v5.Z = num16 * MathUtils.Cos(x7) + 0.3f * this.m_random.Float(-1f, 1f);
						FireworksParticleSystem.Particle[] particles5 = base.Particles;
						int nextParticle = this.m_nextParticle;
						this.m_nextParticle = nextParticle + 1;
						FireworksParticleSystem.Particle obj5 = particles5[nextParticle];
						obj5.IsActive = true;
						obj5.Position = position;
						obj5.Size = new Vector2(0.25f);
						obj5.TimeToLive = this.m_random.Float(0.5f, 2.5f);
						obj5.Velocity = ((shape == FireworksBlock.Shape.ShortTrails) ? (25f * v5) : (35f * v5));
						obj5.TextureSlot = this.m_random.Int(0, 3);
						obj5.FadeRate = this.m_random.Float(1f, 3f);
						obj5.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
						obj5.GenerationFrequency = ((shape == FireworksBlock.Shape.ShortTrails) ? 1.9f : 2.1f);
						obj5.RotationSpeed = this.m_random.Float(-40f, 40f);
					}
				}
				return;
			}
			case FireworksBlock.Shape.FlatTrails:
			{
				float num18 = this.m_random.Float(0f, 6.2831855f);
				int num19 = 13;
				for (int n = 0; n < num19; n++)
				{
					float x8 = 6.2831855f * (float)n / (float)num19 + num18;
					Vector3 v6 = new Vector3(MathUtils.Sin(x8) + 0.1f * this.m_random.Float(-1f, 1f), 0f, MathUtils.Cos(x8) + 0.1f * this.m_random.Float(-1f, 1f));
					FireworksParticleSystem.Particle[] particles6 = base.Particles;
					int nextParticle = this.m_nextParticle;
					this.m_nextParticle = nextParticle + 1;
					FireworksParticleSystem.Particle obj6 = particles6[nextParticle];
					obj6.IsActive = true;
					obj6.Position = position;
					obj6.Size = new Vector2(0.25f);
					obj6.TimeToLive = this.m_random.Float(0.5f, 2.5f);
					obj6.Velocity = 25f * v6;
					obj6.TextureSlot = this.m_random.Int(0, 3);
					obj6.FadeRate = this.m_random.Float(1f, 3f);
					obj6.BaseColor = this.m_color * this.m_random.Float(0.5f, 1f);
					obj6.GenerationFrequency = 2.5f;
					obj6.RotationSpeed = this.m_random.Float(-40f, 40f);
				}
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x000E6BEC File Offset: 0x000E4DEC
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.01f, dt);
			float num2 = MathUtils.Pow(0.1f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				FireworksParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.TimeToLive -= dt;
					if (particle.TimeToLive > 0f)
					{
						Vector3 position = particle.Position += particle.Velocity * dt;
						FireworksParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + -9.81f * dt;
						particle.Velocity *= (particle.HighDamping ? num : num2);
						particle.Color = particle.BaseColor * MathUtils.Min(particle.FadeRate * particle.TimeToLive, 1f);
						particle.Rotation += particle.RotationSpeed * dt;
						if (!particle.HighDamping && this.m_random.Float(0f, 1f) < this.m_flickering)
						{
							particle.Color = Color.Transparent;
						}
						if (this.m_random.Float(0f, 1f) < 20f * dt)
						{
							particle.TextureSlot = this.m_random.Int(0, 3);
						}
						if (particle.GenerationFrequency > 0f)
						{
							float num3 = particle.Velocity.Length();
							particle.GenerationAccumulator += particle.GenerationFrequency * num3 * dt;
							if (particle.GenerationAccumulator > 1f && this.m_nextParticle < base.Particles.Length)
							{
								particle.GenerationAccumulator -= 1f;
								FireworksParticleSystem.Particle[] particles = base.Particles;
								int nextParticle = this.m_nextParticle;
								this.m_nextParticle = nextParticle + 1;
								FireworksParticleSystem.Particle obj = particles[nextParticle];
								obj.IsActive = true;
								obj.Position = position;
								obj.Size = new Vector2(0.2f);
								obj.TimeToLive = 1f;
								obj.TextureSlot = this.m_random.Int(0, 3);
								obj.FadeRate = 1f;
								obj.BaseColor = particle.BaseColor;
								obj.HighDamping = true;
								obj.RotationSpeed = 0f;
							}
						}
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x040010C2 RID: 4290
		public Game.Random m_random = new Game.Random();

		// Token: 0x040010C3 RID: 4291
		public Color m_color;

		// Token: 0x040010C4 RID: 4292
		public float m_flickering;

		// Token: 0x040010C5 RID: 4293
		public int m_nextParticle;

		// Token: 0x0200067C RID: 1660
		public class Particle : Game.Particle
		{
			// Token: 0x040021B6 RID: 8630
			public Vector3 Velocity;

			// Token: 0x040021B7 RID: 8631
			public float TimeToLive;

			// Token: 0x040021B8 RID: 8632
			public float FadeRate;

			// Token: 0x040021B9 RID: 8633
			public Color BaseColor;

			// Token: 0x040021BA RID: 8634
			public float RotationSpeed;

			// Token: 0x040021BB RID: 8635
			public float GenerationFrequency;

			// Token: 0x040021BC RID: 8636
			public float GenerationAccumulator;

			// Token: 0x040021BD RID: 8637
			public bool HighDamping;
		}
	}
}
