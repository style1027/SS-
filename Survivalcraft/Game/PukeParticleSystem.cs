using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000332 RID: 818
	public class PukeParticleSystem : ParticleSystem<PukeParticleSystem.Particle>
	{
		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001B17 RID: 6935 RVA: 0x000FA067 File Offset: 0x000F8267
		// (set) Token: 0x06001B18 RID: 6936 RVA: 0x000FA06F File Offset: 0x000F826F
		public Vector3 Position { get; set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001B19 RID: 6937 RVA: 0x000FA078 File Offset: 0x000F8278
		// (set) Token: 0x06001B1A RID: 6938 RVA: 0x000FA080 File Offset: 0x000F8280
		public Vector3 Direction { get; set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x000FA089 File Offset: 0x000F8289
		// (set) Token: 0x06001B1C RID: 6940 RVA: 0x000FA091 File Offset: 0x000F8291
		public bool IsStopped { get; set; }

		// Token: 0x06001B1D RID: 6941 RVA: 0x000FA09A File Offset: 0x000F829A
		public PukeParticleSystem(SubsystemTerrain terrain) : base(80)
		{
			this.m_subsystemTerrain = terrain;
			base.Texture = ContentManager.Get<Texture2D>("Textures/PukeParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x000FA0D0 File Offset: 0x000F82D0
		public override bool Simulate(float dt)
		{
			int num = Terrain.ToCell(this.Position.X);
			int num2 = Terrain.ToCell(this.Position.Y);
			int num3 = Terrain.ToCell(this.Position.Z);
			int x = 0;
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num + 1, num2, num3));
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num - 1, num2, num3));
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num, num2 + 1, num3));
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num, num2 - 1, num3));
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num, num2, num3 + 1));
			x = MathUtils.Max(x, this.m_subsystemTerrain.Terrain.GetCellLight(num, num2, num3 - 1));
			Color white = Color.White;
			float num4 = LightingManager.LightIntensityByLightValue[x];
			white *= num4;
			white.A = byte.MaxValue;
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num5 = MathUtils.Pow(0.03f, dt);
			this.m_duration += dt;
			if (this.m_duration > 3.5f)
			{
				this.IsStopped = true;
			}
			float num6 = MathUtils.Saturate(1.3f * SimplexNoise.Noise(3f * this.m_duration + (float)(this.GetHashCode() % 100)) - 0.3f);
			float num7 = 30f * num6;
			this.m_toGenerate += num7 * dt;
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				PukeParticleSystem.Particle particle = base.Particles[i];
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
								particle.Velocity *= new Vector3(-0.05f, 0.05f, 0.05f);
							}
							if (plane.Normal.Y != 0f)
							{
								particle.Velocity *= new Vector3(0.05f, -0.05f, 0.05f);
							}
							if (plane.Normal.Z != 0f)
							{
								particle.Velocity *= new Vector3(0.05f, 0.05f, -0.05f);
							}
						}
						particle.Position = vector;
						PukeParticleSystem.Particle particle2 = particle;
						particle2.Velocity.Y = particle2.Velocity.Y + -9.81f * dt;
						particle.Velocity *= num5;
						particle.Color *= MathUtils.Saturate(particle.TimeToLive);
						particle.TextureSlot = (int)(8.99f * MathUtils.Saturate(3f - particle.TimeToLive));
					}
					else
					{
						particle.IsActive = false;
					}
				}
				else if (!this.IsStopped && this.m_toGenerate >= 1f)
				{
					Vector3 v = this.m_random.Vector3(0f, 1f);
					particle.IsActive = true;
					particle.Position = this.Position + 0.05f * v;
					particle.Color = Color.MultiplyColorOnly(white, this.m_random.Float(0.7f, 1f));
					particle.Velocity = MathUtils.Lerp(1f, 2.5f, num6) * Vector3.Normalize(this.Direction + 0.25f * v);
					particle.TimeToLive = 3f;
					particle.Size = new Vector2(0.1f);
					particle.FlipX = this.m_random.Bool();
					particle.FlipY = this.m_random.Bool();
					this.m_toGenerate -= 1f;
				}
			}
			return this.IsStopped && !flag;
		}

		// Token: 0x040012F8 RID: 4856
		public Game.Random m_random = new Game.Random();

		// Token: 0x040012F9 RID: 4857
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040012FA RID: 4858
		public float m_duration;

		// Token: 0x040012FB RID: 4859
		public float m_toGenerate;

		// Token: 0x020006BF RID: 1727
		public class Particle : Game.Particle
		{
			// Token: 0x04002297 RID: 8855
			public Vector3 Velocity;

			// Token: 0x04002298 RID: 8856
			public float TimeToLive;
		}
	}
}
