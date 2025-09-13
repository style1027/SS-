using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002F4 RID: 756
	public class KillParticleSystem : ParticleSystem<KillParticleSystem.Particle>
	{
		// Token: 0x060019C3 RID: 6595 RVA: 0x000EEEC4 File Offset: 0x000ED0C4
		public KillParticleSystem(SubsystemTerrain terrain, Vector3 position, float size) : base(20)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/KillParticle", null);
			int num = Terrain.ToCell(position.X);
			int num2 = Terrain.ToCell(position.Y);
			int num3 = Terrain.ToCell(position.Z);
			int x = 0;
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num + 1, num2, num3));
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num - 1, num2, num3));
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num, num2 + 1, num3));
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num, num2 - 1, num3));
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num, num2, num3 + 1));
			x = MathUtils.Max(x, terrain.Terrain.GetCellLight(num, num2, num3 - 1));
			base.TextureSlotsCount = 2;
			Color white = Color.White;
			float num4 = LightingManager.LightIntensityByLightValue[x];
			white *= num4;
			white.A = byte.MaxValue;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				KillParticleSystem.Particle obj = base.Particles[i];
				obj.IsActive = true;
				obj.Position = position + 0.4f * size * new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
				obj.Color = white;
				obj.Size = new Vector2(0.3f * size);
				obj.TimeToLive = this.m_random.Float(0.5f, 3.5f);
				obj.Velocity = 1.2f * size * new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
				obj.FlipX = this.m_random.Bool();
				obj.FlipY = this.m_random.Bool();
			}
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000EF114 File Offset: 0x000ED314
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.1f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				KillParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.TimeToLive -= dt;
					if (particle.TimeToLive > 0f)
					{
						particle.Position += particle.Velocity * dt;
						KillParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + 1f * dt;
						particle.Velocity *= num;
						particle.TextureSlot = (int)(3.99f * MathUtils.Saturate(2f - particle.TimeToLive));
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x0400115B RID: 4443
		public Game.Random m_random = new Game.Random();

		// Token: 0x0200068E RID: 1678
		public class Particle : Game.Particle
		{
			// Token: 0x0400220B RID: 8715
			public Vector3 Velocity;

			// Token: 0x0400220C RID: 8716
			public float TimeToLive;
		}
	}
}
