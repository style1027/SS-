using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200034D RID: 845
	public class SnowSplashParticleSystem : ParticleSystem<SnowSplashParticleSystem.Particle>
	{
		// Token: 0x06001C51 RID: 7249 RVA: 0x000FF0F2 File Offset: 0x000FD2F2
		public SnowSplashParticleSystem() : base(100)
		{
			base.Texture = ContentManager.Get<Texture2D>("Textures/SnowParticle", null);
			base.TextureSlotsCount = 4;
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000FF120 File Offset: 0x000FD320
		public void AddSplash(int value, Vector3 position, Vector2 size, Color color, int textureSlot)
		{
			int i = 0;
			while (i < base.Particles.Length)
			{
				SnowSplashParticleSystem.Particle particle = base.Particles[i];
				if (!particle.IsActive)
				{
					Block block = BlocksManager.Blocks[Terrain.ExtractContents(value)];
					particle.IsActive = true;
					particle.Position = position;
					particle.BaseColor = color;
					particle.BillboardingMode = ParticleBillboardingMode.Horizontal;
					particle.Size = size;
					particle.TextureSlot = textureSlot;
					if (block is WaterBlock)
					{
						((WaterBlock)block).GetLevelHeight(FluidBlock.GetLevel(Terrain.ExtractData(value)));
						particle.TimeToLive = this.m_random.Float(0.2f, 0.3f);
						particle.FadeFactor = 1f;
						break;
					}
					if (block.IsCollidable || block is SnowBlock)
					{
						particle.TimeToLive = this.m_random.Float(0.8f, 1.2f);
						particle.FadeFactor = 1f;
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			this.m_isActive = true;
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000FF21C File Offset: 0x000FD41C
		public override bool Simulate(float dt)
		{
			if (this.m_isActive)
			{
				dt = MathUtils.Clamp(dt, 0f, 0.1f);
				bool flag = false;
				for (int i = 0; i < base.Particles.Length; i++)
				{
					SnowSplashParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						particle.Color = particle.BaseColor * MathUtils.Saturate(particle.FadeFactor * particle.TimeToLive);
						particle.TimeToLive -= dt;
						if (particle.TimeToLive <= 0f)
						{
							particle.IsActive = false;
						}
						else
						{
							flag = true;
						}
					}
				}
				if (!flag)
				{
					this.m_isActive = false;
				}
			}
			return false;
		}

		// Token: 0x040013C3 RID: 5059
		public Game.Random m_random = new Game.Random();

		// Token: 0x040013C4 RID: 5060
		public bool m_isActive;

		// Token: 0x020006D2 RID: 1746
		public class Particle : Game.Particle
		{
			// Token: 0x040022C3 RID: 8899
			public float TimeToLive;

			// Token: 0x040022C4 RID: 8900
			public Color BaseColor;

			// Token: 0x040022C5 RID: 8901
			public float FadeFactor;
		}
	}
}
