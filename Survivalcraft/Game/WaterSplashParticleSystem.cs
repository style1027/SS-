using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003A8 RID: 936
	public class WaterSplashParticleSystem : ParticleSystem<WaterSplashParticleSystem.Particle>
	{
		// Token: 0x06001EE2 RID: 7906 RVA: 0x00118D50 File Offset: 0x00116F50
		public WaterSplashParticleSystem(SubsystemTerrain terrain, Vector3 position, bool large) : base(60)
		{
			this.m_subsystemTerrain = terrain;
			this.m_position = position;
			base.Texture = ContentManager.Get<Texture2D>("Textures/WaterSplashParticle", null);
			base.TextureSlotsCount = 2;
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
			Color white = Color.White;
			float num4 = LightingManager.LightIntensityByLightValue[x];
			white *= num4;
			white.A = byte.MaxValue;
			float num5 = large ? 1.5f : 1f;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				WaterSplashParticleSystem.Particle obj = base.Particles[i];
				obj.IsActive = true;
				obj.Position = position;
				obj.Color = white;
				obj.Size = new Vector2(0.14f * num5);
				obj.TimeToLive = (obj.Duration = this.m_random.Float(0.5f, 2.5f));
				Vector3 v = 1.5f * this.m_random.Float(0f, 1f) * Vector3.Normalize(new Vector3(this.m_random.Float(-1f, 1f), 0f, this.m_random.Float(-1f, 1f)));
				obj.Velocity = num5 * (v + new Vector3(0f, this.m_random.Float(0f, 5f), 0f));
			}
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x00118F90 File Offset: 0x00117190
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.1f, dt);
			this.m_time += dt;
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				WaterSplashParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Position += particle.Velocity * dt;
					WaterSplashParticleSystem.Particle particle2 = particle;
					particle2.Velocity.Y = particle2.Velocity.Y + -10f * dt;
					particle.Velocity *= num;
					particle.Color *= MathUtils.Saturate(particle.TimeToLive);
					particle.TimeToLive -= dt;
					particle.TextureSlot = (int)(3.99f * particle.TimeToLive / particle.Duration);
					particle.FlipX = (this.m_random.Sign() > 0);
					particle.FlipY = (this.m_random.Sign() > 0);
					if (particle.TimeToLive <= 0f || particle.Size.X <= 0f)
					{
						particle.IsActive = false;
					}
					else
					{
						int cellValue = this.m_subsystemTerrain.Terrain.GetCellValue(Terrain.ToCell(particle.Position.X), Terrain.ToCell(particle.Position.Y), Terrain.ToCell(particle.Position.Z));
						int num2 = Terrain.ExtractContents(cellValue);
						if (num2 != 0)
						{
							Block block = BlocksManager.Blocks[num2];
							if (block.IsCollidable)
							{
								particle.IsActive = true;
							}
							else if (block is WaterBlock)
							{
								int level = FluidBlock.GetLevel(Terrain.ExtractData(cellValue));
								float levelHeight = ((WaterBlock)block).GetLevelHeight(level);
								if (particle.Position.Y <= MathUtils.Floor(particle.Position.Y) + levelHeight)
								{
									particle.Velocity.Y = 0f;
									float num3 = Vector2.Distance(new Vector2(particle.Position.X, particle.Position.Z), new Vector2(this.m_position.X, this.m_position.Z));
									float num4 = 0.02f * MathUtils.Sin(2f * num3 + 10f * this.m_time);
									particle.Position.Y = MathUtils.Floor(particle.Position.Y) + levelHeight + num4;
									particle.TimeToLive -= 1f * dt;
									particle.Size -= new Vector2(0.04f * dt);
								}
							}
						}
					}
				}
			}
			return !flag;
		}

		// Token: 0x0400157E RID: 5502
		public Game.Random m_random = new Game.Random();

		// Token: 0x0400157F RID: 5503
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04001580 RID: 5504
		public Vector3 m_position;

		// Token: 0x04001581 RID: 5505
		public float m_time;

		// Token: 0x020006F9 RID: 1785
		public class Particle : Game.Particle
		{
			// Token: 0x0400235A RID: 9050
			public Vector3 Velocity;

			// Token: 0x0400235B RID: 9051
			public float TimeToLive;

			// Token: 0x0400235C RID: 9052
			public float Duration;
		}
	}
}
