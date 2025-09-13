using System;
using Engine;

namespace Game
{
	// Token: 0x02000315 RID: 789
	public class PaintParticleSystem : ParticleSystem<PaintParticleSystem.Particle>
	{
		// Token: 0x06001A5E RID: 6750 RVA: 0x000F3B9C File Offset: 0x000F1D9C
		public PaintParticleSystem(SubsystemTerrain terrain, Vector3 position, Vector3 normal, Color color) : base(20)
		{
			this.m_subsystemTerrain = terrain;
			base.Texture = terrain.Project.FindSubsystem<SubsystemBlocksTexture>(true).BlocksTexture;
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
			base.TextureSlotsCount = 16;
			float s = LightingManager.LightIntensityByLightValue[x];
			this.m_color = color * s;
			this.m_color.A = color.A;
			Vector3 vector = Vector3.Normalize(Vector3.Cross(normal, new Vector3(0.37f, 0.15f, 0.17f)));
			Vector3 v = Vector3.Normalize(Vector3.Cross(normal, vector));
			for (int i = 0; i < base.Particles.Length; i++)
			{
				PaintParticleSystem.Particle obj = base.Particles[i];
				obj.IsActive = true;
				Vector2 vector2 = new Vector2(this.m_random.Float(-1f, 1f), this.m_random.Float(-1f, 1f));
				obj.Position = position + 0.4f * (vector2.X * vector + vector2.Y * v) + 0.03f * normal;
				obj.Color = this.m_color;
				obj.Size = new Vector2(this.m_random.Float(0.025f, 0.035f));
				obj.TimeToLive = this.m_random.Float(0.5f, 1.5f);
				obj.Velocity = 1f * (vector2.X * vector + vector2.Y * v) + this.m_random.Float(-3f, 0.5f) * normal;
				obj.TextureSlot = 15;
				obj.Alpha = this.m_random.Float(0.3f, 0.6f);
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000F3E58 File Offset: 0x000F2058
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.2f, dt);
			float num2 = MathUtils.Pow(1E-07f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				PaintParticleSystem.Particle particle = base.Particles[i];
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
							particle.Velocity = Vector3.Zero;
							particle.Position = terrainRaycastResult.Value.HitPoint(0.03f);
							particle.HighDampingFactor = this.m_random.Float(0.5f, 1f);
							if (terrainRaycastResult.Value.CellFace.Face >= 4)
							{
								particle.NoGravity = true;
							}
						}
						else
						{
							particle.Position = vector;
						}
						if (!particle.NoGravity)
						{
							PaintParticleSystem.Particle particle2 = particle;
							particle2.Velocity.Y = particle2.Velocity.Y + -9.81f * dt;
						}
						particle.Velocity *= ((particle.HighDampingFactor > 0f) ? (num2 * particle.HighDampingFactor) : num);
						particle.Color = this.m_color * MathUtils.Saturate(1.5f * particle.TimeToLive * particle.Alpha);
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x040011F0 RID: 4592
		public Game.Random m_random = new Game.Random();

		// Token: 0x040011F1 RID: 4593
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040011F2 RID: 4594
		public Color m_color;

		// Token: 0x020006A4 RID: 1700
		public class Particle : Game.Particle
		{
			// Token: 0x04002250 RID: 8784
			public Vector3 Velocity;

			// Token: 0x04002251 RID: 8785
			public float TimeToLive;

			// Token: 0x04002252 RID: 8786
			public float HighDampingFactor;

			// Token: 0x04002253 RID: 8787
			public bool NoGravity;

			// Token: 0x04002254 RID: 8788
			public float Alpha;
		}
	}
}
