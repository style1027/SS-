using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002FE RID: 766
	public class MagmaSplashParticleSystem : ParticleSystem<MagmaSplashParticleSystem.Particle>
	{
		// Token: 0x060019E8 RID: 6632 RVA: 0x000F0444 File Offset: 0x000EE644
		public MagmaSplashParticleSystem(SubsystemTerrain terrain, Vector3 position, bool large) : base(40)
		{
			this.m_subsystemTerrain = terrain;
			this.m_position = position;
			base.Texture = ContentManager.Get<Texture2D>("Textures/MagmaSplashParticle", null);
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
				MagmaSplashParticleSystem.Particle obj = base.Particles[i];
				obj.IsActive = true;
				obj.Position = position;
				obj.Color = white;
				obj.Size = new Vector2(0.2f * num5);
				obj.TimeToLive = (obj.Duration = this.m_random.Float(0.5f, 3.5f));
				Vector3 v = 4f * this.m_random.Float(0.1f, 1f) * Vector3.Normalize(new Vector3(this.m_random.Float(-1f, 1f), 0f, this.m_random.Float(-1f, 1f)));
				obj.Velocity = num5 * (v + new Vector3(0f, this.m_random.Float(0f, 4f), 0f));
			}
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x000F0684 File Offset: 0x000EE884
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.015f, dt);
			this.m_time += dt;
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				MagmaSplashParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.Position += particle.Velocity * dt;
					MagmaSplashParticleSystem.Particle particle2 = particle;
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
							else if (block is MagmaBlock)
							{
								int level = FluidBlock.GetLevel(Terrain.ExtractData(cellValue));
								float levelHeight = ((MagmaBlock)block).GetLevelHeight(level);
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

		// Token: 0x04001186 RID: 4486
		public Game.Random m_random = new Game.Random();

		// Token: 0x04001187 RID: 4487
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04001188 RID: 4488
		public Vector3 m_position;

		// Token: 0x04001189 RID: 4489
		public float m_time;

		// Token: 0x02000695 RID: 1685
		public class Particle : Game.Particle
		{
			// Token: 0x0400221B RID: 8731
			public Vector3 Velocity;

			// Token: 0x0400221C RID: 8732
			public float TimeToLive;

			// Token: 0x0400221D RID: 8733
			public float Duration;
		}
	}
}
