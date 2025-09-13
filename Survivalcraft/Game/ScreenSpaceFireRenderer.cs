using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020001A1 RID: 417
	public class ScreenSpaceFireRenderer
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0006ED84 File Offset: 0x0006CF84
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0006ED8C File Offset: 0x0006CF8C
		public float ParticlesPerSecond { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x0006ED95 File Offset: 0x0006CF95
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x0006ED9D File Offset: 0x0006CF9D
		public float ParticleSpeed { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x0006EDA6 File Offset: 0x0006CFA6
		// (set) Token: 0x06000AD6 RID: 2774 RVA: 0x0006EDAE File Offset: 0x0006CFAE
		public float MinTimeToLive { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x0006EDB7 File Offset: 0x0006CFB7
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x0006EDBF File Offset: 0x0006CFBF
		public float MaxTimeToLive { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x0006EDC8 File Offset: 0x0006CFC8
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x0006EDD0 File Offset: 0x0006CFD0
		public float ParticleSize { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x0006EDD9 File Offset: 0x0006CFD9
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x0006EDE1 File Offset: 0x0006CFE1
		public float ParticleAnimationPeriod { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0006EDEA File Offset: 0x0006CFEA
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x0006EDF2 File Offset: 0x0006CFF2
		public float ParticleAnimationOffset { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0006EDFB File Offset: 0x0006CFFB
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x0006EE03 File Offset: 0x0006D003
		public Vector2 Origin { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0006EE0C File Offset: 0x0006D00C
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x0006EE14 File Offset: 0x0006D014
		public float Width { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0006EE1D File Offset: 0x0006D01D
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0006EE25 File Offset: 0x0006D025
		public float CutoffPosition { get; set; }

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0006EE30 File Offset: 0x0006D030
		public ScreenSpaceFireRenderer(int particlesCount)
		{
			this.m_texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			for (int i = 0; i < particlesCount; i++)
			{
				this.m_particles.Add(new ScreenSpaceFireRenderer.Particle());
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x0006EE88 File Offset: 0x0006D088
		public void Update(float dt)
		{
			this.m_toGenerate += this.ParticlesPerSecond * dt;
			foreach (ScreenSpaceFireRenderer.Particle particle in this.m_particles)
			{
				if (particle.Active)
				{
					ScreenSpaceFireRenderer.Particle particle2 = particle;
					particle2.Position.Y = particle2.Position.Y + particle.Speed * dt;
					particle.AnimationTime += dt;
					particle.TimeToLive -= dt;
					particle.TextureSlot = (int)MathUtils.Max(9f * particle.AnimationTime / this.ParticleAnimationPeriod, 0f);
					if (particle.TimeToLive <= 0f || particle.TextureSlot > 8 || particle.Position.Y < this.CutoffPosition)
					{
						particle.Active = false;
					}
				}
				else if (this.m_toGenerate >= 1f)
				{
					particle.Active = true;
					particle.Position = new Vector2(this.m_random.Float(this.Origin.X, this.Origin.X + this.Width), this.Origin.Y);
					particle.Size = new Vector2(this.ParticleSize);
					particle.Speed = (0f - this.m_random.Float(0.75f, 1.25f)) * this.ParticleSpeed;
					particle.AnimationTime = this.m_random.Float(0f, this.ParticleAnimationOffset);
					particle.TimeToLive = MathUtils.Lerp(this.MinTimeToLive, this.MaxTimeToLive, this.m_random.Float(0f, 1f));
					particle.FlipX = (this.m_random.Int(0, 1) == 0);
					particle.FlipY = (this.m_random.Int(0, 1) == 0);
					this.m_toGenerate -= 1f;
				}
			}
			this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x0006F0C0 File Offset: 0x0006D2C0
		public void Draw(PrimitivesRenderer2D primitivesRenderer, float depth, Matrix matrix, Color color)
		{
			TexturedBatch2D texturedBatch2D = primitivesRenderer.TexturedBatch(this.m_texture, false, 0, DepthStencilState.None, null, null, SamplerState.PointClamp);
			int count = texturedBatch2D.TriangleVertices.Count;
			foreach (ScreenSpaceFireRenderer.Particle particle in this.m_particles)
			{
				if (particle.Active)
				{
					this.DrawParticle(texturedBatch2D, particle, depth, color);
				}
			}
			texturedBatch2D.TransformTriangles(matrix, count, -1);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0006F150 File Offset: 0x0006D350
		public void DrawParticle(TexturedBatch2D batch, ScreenSpaceFireRenderer.Particle particle, float depth, Color color)
		{
			Vector2 corner = particle.Position - particle.Size / 2f;
			Vector2 corner2 = particle.Position + particle.Size / 2f;
			int textureSlot = particle.TextureSlot;
			Vector2 v = new Vector2((float)(textureSlot % 3), (float)(textureSlot / 3));
			float num = 0f;
			float num2 = 1f;
			float num3 = 0f;
			float num4 = 1f;
			if (particle.FlipX)
			{
				num = 1f - num;
				num2 = 1f - num2;
			}
			if (particle.FlipY)
			{
				num3 = 1f - num3;
				num4 = 1f - num4;
			}
			Vector2 texCoord = (v + new Vector2(num, num3)) * 0.33333334f;
			Vector2 texCoord2 = (v + new Vector2(num2, num4)) * 0.33333334f;
			batch.QueueQuad(corner, corner2, depth, texCoord, texCoord2, color);
		}

		// Token: 0x040006B3 RID: 1715
		public List<ScreenSpaceFireRenderer.Particle> m_particles = new List<ScreenSpaceFireRenderer.Particle>();

		// Token: 0x040006B4 RID: 1716
		public Game.Random m_random = new Game.Random();

		// Token: 0x040006B5 RID: 1717
		public float m_toGenerate;

		// Token: 0x040006B6 RID: 1718
		public Texture2D m_texture;

		// Token: 0x020005B4 RID: 1460
		public class Particle
		{
			// Token: 0x04001F1F RID: 7967
			public bool Active;

			// Token: 0x04001F20 RID: 7968
			public Vector2 Position;

			// Token: 0x04001F21 RID: 7969
			public Vector2 Size;

			// Token: 0x04001F22 RID: 7970
			public float Speed;

			// Token: 0x04001F23 RID: 7971
			public int TextureSlot;

			// Token: 0x04001F24 RID: 7972
			public bool FlipX;

			// Token: 0x04001F25 RID: 7973
			public bool FlipY;

			// Token: 0x04001F26 RID: 7974
			public float AnimationTime;

			// Token: 0x04001F27 RID: 7975
			public float TimeToLive;
		}
	}
}
