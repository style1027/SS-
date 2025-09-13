using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002E1 RID: 737
	public class GunSmokeParticleSystem : ParticleSystem<GunSmokeParticleSystem.Particle>
	{
		// Token: 0x06001967 RID: 6503 RVA: 0x000EE1F0 File Offset: 0x000EC3F0
		public GunSmokeParticleSystem(SubsystemTerrain terrain, Vector3 position, Vector3 direction) : base(50)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/GunSmokeParticle", null);
			base.TextureSlotsCount = 3;
			this.m_position = position;
			this.m_direction = Vector3.Normalize(direction);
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
			float num4 = LightingManager.LightIntensityByLightValue[x];
			this.m_color = new Color(num4, num4, num4);
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x000EE308 File Offset: 0x000EC508
		public override bool Simulate(float dt)
		{
			this.m_time += dt;
			float num = MathUtils.Lerp(150f, 20f, MathUtils.Saturate(2f * this.m_time / 0.5f));
			float num2 = MathUtils.Pow(0.01f, dt);
			float s = MathUtils.Lerp(20f, 0f, MathUtils.Saturate(2f * this.m_time / 0.5f));
			Vector3 v = new Vector3(2f, 2f, 1f);
			if (this.m_time < 0.5f)
			{
				this.m_toGenerate += num * dt;
			}
			else
			{
				this.m_toGenerate = 0f;
			}
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				GunSmokeParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Time += dt;
					if (particle.Time <= particle.Duration)
					{
						particle.Position += particle.Velocity * dt;
						particle.Velocity *= num2;
						particle.Velocity += v * dt;
						particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / particle.Duration, 8f);
						particle.Size = new Vector2(0.3f);
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (this.m_toGenerate >= 1f)
				{
					particle.IsActive = true;
					Vector3 v2 = this.m_random.Vector3(0f, 1f);
					particle.Position = this.m_position + 0.3f * v2;
					particle.Color = this.m_color;
					particle.Velocity = s * (this.m_direction + this.m_random.Vector3(0f, 0.1f)) + 2.5f * v2;
					particle.Size = Vector2.Zero;
					particle.Time = 0f;
					particle.Duration = this.m_random.Float(0.5f, 2f);
					particle.FlipX = this.m_random.Bool();
					particle.FlipY = this.m_random.Bool();
					this.m_toGenerate -= 1f;
				}
			}
			this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			return !flag && this.m_time >= 0.5f;
		}

		// Token: 0x04001143 RID: 4419
		public Game.Random m_random = new Game.Random();

		// Token: 0x04001144 RID: 4420
		public float m_time;

		// Token: 0x04001145 RID: 4421
		public float m_toGenerate;

		// Token: 0x04001146 RID: 4422
		public Vector3 m_position;

		// Token: 0x04001147 RID: 4423
		public Vector3 m_direction;

		// Token: 0x04001148 RID: 4424
		public Color m_color;

		// Token: 0x02000689 RID: 1673
		public class Particle : Game.Particle
		{
			// Token: 0x040021F2 RID: 8690
			public Vector3 Velocity;

			// Token: 0x040021F3 RID: 8691
			public float Time;

			// Token: 0x040021F4 RID: 8692
			public float Duration;
		}
	}
}
