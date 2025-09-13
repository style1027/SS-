using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000285 RID: 645
	public class BurntDebrisParticleSystem : ParticleSystem<BurntDebrisParticleSystem.Particle>
	{
		// Token: 0x06001749 RID: 5961 RVA: 0x000DCD98 File Offset: 0x000DAF98
		public BurntDebrisParticleSystem(SubsystemTerrain terrain, int x, int y, int z) : this(terrain, new Vector3((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f))
		{
		}

		// Token: 0x0600174A RID: 5962 RVA: 0x000DCDC0 File Offset: 0x000DAFC0
		public BurntDebrisParticleSystem(SubsystemTerrain terrain, Vector3 position) : base(15)
		{
			this.m_subsystemTerrain = terrain;
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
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
			base.TextureSlotsCount = 3;
			Color white = Color.White;
			float num4 = LightingManager.LightIntensityByLightValue[x];
			white *= num4;
			white.A = byte.MaxValue;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				BurntDebrisParticleSystem.Particle obj = base.Particles[i];
				obj.IsActive = true;
				obj.Position = position + 0.5f * new Vector3(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
				obj.Color = white;
				obj.Size = new Vector2(0.5f);
				obj.TimeToLive = this.m_random.Float(0.75f, 2f);
				obj.Velocity = new Vector3(3f * this.m_random.Float(-1f, 1f), 2f * this.m_random.Float(-1f, 1f), 3f * this.m_random.Float(-1f, 1f));
				obj.TextureSlot = 8;
			}
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x000DCFFC File Offset: 0x000DB1FC
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.04f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				BurntDebrisParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.TimeToLive -= dt;
					if (particle.TimeToLive > 0f)
					{
						Vector3 position = particle.Position;
						Vector3 vector = position + particle.Velocity * dt;
						TerrainRaycastResult? terrainRaycastResult = this.m_subsystemTerrain.Raycast(position, vector, false, true, (int value, float distance) => BlocksManager.Blocks[Terrain.ExtractContents(value)].IsCollidable);
						if (terrainRaycastResult != null)
						{
							Plane plane = terrainRaycastResult.Value.CellFace.CalculatePlane();
							vector = position;
							if (plane.Normal.X != 0f)
							{
								particle.Velocity *= new Vector3(-0.1f, 0.1f, 0.1f);
							}
							if (plane.Normal.Y != 0f)
							{
								particle.Velocity *= new Vector3(0.1f, -0.1f, 0.1f);
							}
							if (plane.Normal.Z != 0f)
							{
								particle.Velocity *= new Vector3(0.1f, 0.1f, -0.1f);
							}
						}
						particle.Position = vector;
						BurntDebrisParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + -10f * dt;
						particle.Velocity *= num;
						particle.Color *= MathUtils.Saturate(particle.TimeToLive);
						particle.TextureSlot = (int)(8.99f * MathUtils.Saturate(2f - particle.TimeToLive));
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x04000F83 RID: 3971
		public Game.Random m_random = new Game.Random();

		// Token: 0x04000F84 RID: 3972
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x0200064B RID: 1611
		public class Particle : Game.Particle
		{
			// Token: 0x0400212F RID: 8495
			public Vector3 Velocity;

			// Token: 0x04002130 RID: 8496
			public float TimeToLive;
		}
	}
}
