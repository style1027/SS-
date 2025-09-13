using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000350 RID: 848
	public class SoundParticleSystem : ParticleSystem<SoundParticleSystem.Particle>
	{
		// Token: 0x06001C69 RID: 7273 RVA: 0x000FFBDC File Offset: 0x000FDDDC
		public SoundParticleSystem(SubsystemTerrain terrain, Vector3 position, Vector3 direction) : base(15)
		{
			this.m_position = position;
			this.m_direction = direction;
			base.Texture = ContentManager.Get<Texture2D>("Textures/SoundParticle", null);
			base.TextureSlotsCount = 2;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000FFC18 File Offset: 0x000FDE18
		public void AddNote(Color color)
		{
			for (int num = 0; num < base.Particles.Length; num++)
			{
				SoundParticleSystem.Particle particle = base.Particles[num];
				if (!base.Particles[num].IsActive)
				{
					particle.IsActive = true;
					particle.Position = this.m_position;
					particle.Color = Color.White;
					particle.Size = new Vector2(0.1f);
					particle.TimeToLive = this.m_random.Float(1f, 1.5f);
					particle.Velocity = 3f * (this.m_direction + this.m_random.Vector3(0.5f));
					particle.BaseColor = color;
					particle.TextureSlot = this.m_random.Int(0, base.TextureSlotsCount * base.TextureSlotsCount - 1);
					particle.BillboardingMode = ParticleBillboardingMode.Vertical;
					return;
				}
			}
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000FFCF4 File Offset: 0x000FDEF4
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.02f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				SoundParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.TimeToLive -= dt;
					if (particle.TimeToLive > 0f)
					{
						particle.Velocity += new Vector3(0f, 5f, 0f) * dt;
						particle.Velocity *= num;
						particle.Position += particle.Velocity * dt;
						particle.Color = particle.BaseColor * MathUtils.Saturate(2f * particle.TimeToLive);
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x040013D3 RID: 5075
		public Game.Random m_random = new Game.Random();

		// Token: 0x040013D4 RID: 5076
		public Vector3 m_position;

		// Token: 0x040013D5 RID: 5077
		public Vector3 m_direction;

		// Token: 0x020006D4 RID: 1748
		public class Particle : Game.Particle
		{
			// Token: 0x040022CA RID: 8906
			public float TimeToLive;

			// Token: 0x040022CB RID: 8907
			public Vector3 Velocity;

			// Token: 0x040022CC RID: 8908
			public Color BaseColor;
		}
	}
}
