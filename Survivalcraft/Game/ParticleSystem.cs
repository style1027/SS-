using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000318 RID: 792
	public class ParticleSystem<T> : ParticleSystemBase where T : Particle, new()
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001A61 RID: 6753 RVA: 0x000F4035 File Offset: 0x000F2235
		public T[] Particles
		{
			get
			{
				return this.m_particles;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001A62 RID: 6754 RVA: 0x000F403D File Offset: 0x000F223D
		// (set) Token: 0x06001A63 RID: 6755 RVA: 0x000F4045 File Offset: 0x000F2245
		public Texture2D Texture
		{
			get
			{
				return this.m_texture;
			}
			set
			{
				if (value != this.m_texture)
				{
					this.m_texture = value;
					this.AdditiveBatch = null;
					this.AlphaBlendedBatch = null;
				}
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001A64 RID: 6756 RVA: 0x000F4065 File Offset: 0x000F2265
		// (set) Token: 0x06001A65 RID: 6757 RVA: 0x000F406D File Offset: 0x000F226D
		public int TextureSlotsCount { get; set; }

		// Token: 0x06001A66 RID: 6758 RVA: 0x000F4078 File Offset: 0x000F2278
		public ParticleSystem(int particlesCount)
		{
			this.m_particles = new T[particlesCount];
			for (int i = 0; i < this.m_particles.Length; i++)
			{
				this.m_particles[i] = Activator.CreateInstance<T>();
			}
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x000F40E0 File Offset: 0x000F22E0
		public override void Draw(Camera camera)
		{
			if (this.AdditiveBatch == null || this.AlphaBlendedBatch == null)
			{
				this.AdditiveBatch = this.SubsystemParticles.PrimitivesRenderer.TexturedBatch(this.m_texture, true, 0, DepthStencilState.DepthRead, null, BlendState.Additive, SamplerState.PointClamp);
				this.AlphaBlendedBatch = this.SubsystemParticles.PrimitivesRenderer.TexturedBatch(this.m_texture, true, 0, DepthStencilState.Default, null, BlendState.AlphaBlend, SamplerState.PointClamp);
			}
			this.m_front[0] = camera.ViewDirection;
			this.m_right[0] = Vector3.Normalize(Vector3.Cross(this.m_front[0], Vector3.UnitY));
			this.m_up[0] = Vector3.Normalize(Vector3.Cross(this.m_right[0], this.m_front[0]));
			this.m_front[1] = camera.ViewDirection;
			this.m_right[1] = Vector3.Normalize(Vector3.Cross(this.m_front[1], Vector3.UnitY));
			this.m_up[1] = Vector3.UnitY;
			this.m_front[2] = Vector3.UnitY;
			this.m_right[2] = Vector3.UnitX;
			this.m_up[2] = Vector3.UnitZ;
			float s = 1f / (float)this.TextureSlotsCount;
			for (int i = 0; i < this.m_particles.Length; i++)
			{
				Particle particle = this.m_particles[i];
				if (particle.IsActive)
				{
					Vector3 position = particle.Position;
					Vector2 size = particle.Size;
					float rotation = particle.Rotation;
					int textureSlot = particle.TextureSlot;
					Vector3 p;
					Vector3 p2;
					Vector3 p3;
					Vector3 p4;
					if (particle.BillboardingMode == ParticleBillboardingMode.None)
					{
						p = position + (-particle.Right - particle.Up);
						p2 = position + (particle.Right - particle.Up);
						p3 = position + (particle.Right + particle.Up);
						p4 = position + (-particle.Right + particle.Up);
					}
					else if (particle.BillboardingMode == ParticleBillboardingMode.Horizontal && rotation != 0f)
					{
						Vector3 vector = new Vector3(MathUtils.Cos(rotation), 0f, MathUtils.Sin(rotation));
						Vector3 vector2 = new Vector3(vector.Z, 0f, 0f - vector.X);
						vector2 *= size.Y;
						vector *= size.X;
						p = position + (-vector2 - vector);
						p2 = position + (vector2 - vector);
						p3 = position + (vector2 + vector);
						p4 = position + (-vector2 + vector);
					}
					else if (rotation != 0f)
					{
						Vector3 v = this.m_front[(int)particle.BillboardingMode];
						Vector3 v2 = (v.X * v.X > v.Z * v.Z) ? new Vector3(0f, MathUtils.Cos(rotation), MathUtils.Sin(rotation)) : new Vector3(MathUtils.Sin(rotation), MathUtils.Cos(rotation), 0f);
						Vector3 vector3 = Vector3.Normalize(Vector3.Cross(v, v2));
						v2 = Vector3.Normalize(Vector3.Cross(v, vector3));
						vector3 *= size.Y;
						v2 *= size.X;
						p = position + (-vector3 - v2);
						p2 = position + (vector3 - v2);
						p3 = position + (vector3 + v2);
						p4 = position + (-vector3 + v2);
					}
					else
					{
						Vector3 vector4 = this.m_right[(int)particle.BillboardingMode];
						Vector3 vector5 = this.m_up[(int)particle.BillboardingMode];
						Vector3 vector6 = vector4 * size.X;
						Vector3 vector7 = vector5 * size.Y;
						p = position + (-vector6 - vector7);
						p2 = position + (vector6 - vector7);
						p3 = position + (vector6 + vector7);
						p4 = position + (-vector6 + vector7);
					}
					TexturedBatch3D obj = particle.UseAdditiveBlending ? this.AdditiveBatch : this.AlphaBlendedBatch;
					Vector2 v3 = new Vector2((float)(textureSlot % this.TextureSlotsCount), (float)(textureSlot / this.TextureSlotsCount));
					float num = 0f;
					float num2 = 1f;
					float num3 = 1f;
					float num4 = 0f;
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
					Vector2 texCoord = (v3 + new Vector2(num, num3)) * s;
					Vector2 texCoord2 = (v3 + new Vector2(num2, num3)) * s;
					Vector2 texCoord3 = (v3 + new Vector2(num2, num4)) * s;
					Vector2 texCoord4 = (v3 + new Vector2(num, num4)) * s;
					obj.QueueQuad(p, p2, p3, p4, texCoord, texCoord2, texCoord3, texCoord4, particle.Color);
				}
			}
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x000F467F File Offset: 0x000F287F
		public override bool Simulate(float dt)
		{
			return false;
		}

		// Token: 0x04001204 RID: 4612
		public T[] m_particles;

		// Token: 0x04001205 RID: 4613
		public Texture2D m_texture;

		// Token: 0x04001206 RID: 4614
		public Vector3[] m_front = new Vector3[3];

		// Token: 0x04001207 RID: 4615
		public Vector3[] m_right = new Vector3[3];

		// Token: 0x04001208 RID: 4616
		public Vector3[] m_up = new Vector3[3];

		// Token: 0x04001209 RID: 4617
		public TexturedBatch3D AdditiveBatch;

		// Token: 0x0400120A RID: 4618
		public TexturedBatch3D AlphaBlendedBatch;
	}
}
