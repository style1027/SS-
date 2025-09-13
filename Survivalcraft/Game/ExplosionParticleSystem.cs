using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002C0 RID: 704
	public class ExplosionParticleSystem : ParticleSystem<ExplosionParticleSystem.Particle>
	{
		// Token: 0x0600189C RID: 6300 RVA: 0x000E5500 File Offset: 0x000E3700
		public ExplosionParticleSystem() : base(1000)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
			this.m_inactiveParticles.AddRange(base.Particles);
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000E5564 File Offset: 0x000E3764
		public void SetExplosionCell(Point3 point, float strength)
		{
			ExplosionParticleSystem.Particle value;
			if (!this.m_particlesByPoint.TryGetValue(point, out value))
			{
				if (this.m_inactiveParticles.Count > 0)
				{
					value = this.m_inactiveParticles[this.m_inactiveParticles.Count - 1];
					this.m_inactiveParticles.RemoveAt(this.m_inactiveParticles.Count - 1);
				}
				else
				{
					for (int i = 0; i < 5; i++)
					{
						int num = this.m_random.Int(0, base.Particles.Length - 1);
						if (strength > base.Particles[num].Strength)
						{
							value = base.Particles[num];
						}
					}
				}
				if (value != null)
				{
					this.m_particlesByPoint.Add(point, value);
				}
			}
			if (value != null)
			{
				value.IsActive = true;
				value.Position = new Vector3((float)point.X, (float)point.Y, (float)point.Z) + new Vector3(0.5f) + 0.2f * new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
				value.Size = new Vector2(this.m_random.Float(0.6f, 0.9f));
				value.Strength = strength;
				value.Color = Color.White;
				this.m_isEmpty = false;
			}
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000E56DC File Offset: 0x000E38DC
		public override bool Simulate(float dt)
		{
			if (!this.m_isEmpty)
			{
				this.m_isEmpty = true;
				for (int i = 0; i < base.Particles.Length; i++)
				{
					ExplosionParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						this.m_isEmpty = false;
						particle.Strength -= dt / 1.5f;
						if (particle.Strength > 0f)
						{
							particle.TextureSlot = (int)MathUtils.Min(9f * (1f - particle.Strength) * 0.6f, 8f);
							ExplosionParticleSystem.Particle particle2 = particle;
							particle2.Position.Y = particle2.Position.Y + 2f * MathUtils.Max(1f - particle.Strength - 0.25f, 0f) * dt;
						}
						else
						{
							particle.IsActive = false;
							this.m_inactiveParticles.Add(particle);
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x000E57C2 File Offset: 0x000E39C2
		public override void Draw(Camera camera)
		{
			if (!this.m_isEmpty)
			{
				base.Draw(camera);
			}
		}

		// Token: 0x040010A1 RID: 4257
		public Dictionary<Point3, ExplosionParticleSystem.Particle> m_particlesByPoint = new Dictionary<Point3, ExplosionParticleSystem.Particle>();

		// Token: 0x040010A2 RID: 4258
		public List<ExplosionParticleSystem.Particle> m_inactiveParticles = new List<ExplosionParticleSystem.Particle>();

		// Token: 0x040010A3 RID: 4259
		public Game.Random m_random = new Game.Random();

		// Token: 0x040010A4 RID: 4260
		public const float m_duration = 1.5f;

		// Token: 0x040010A5 RID: 4261
		public bool m_isEmpty;

		// Token: 0x02000670 RID: 1648
		public class Particle : Game.Particle
		{
			// Token: 0x04002195 RID: 8597
			public float Strength;
		}
	}
}
