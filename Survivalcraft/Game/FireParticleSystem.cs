using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020002C6 RID: 710
	public class FireParticleSystem : ParticleSystem<FireParticleSystem.Particle>
	{
		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x000E5F0C File Offset: 0x000E410C
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x000E5F14 File Offset: 0x000E4114
		public bool IsStopped { get; set; }

		// Token: 0x060018B7 RID: 6327 RVA: 0x000E5F20 File Offset: 0x000E4120
		public FireParticleSystem(Vector3 position, float size, float maxVisibilityDistance) : base(10)
		{
			this.m_position = position;
			this.m_size = size;
			this.m_maxVisibilityDistance = maxVisibilityDistance;
			base.Texture = ContentManager.Get<Texture2D>("Textures/FireParticle", null);
			base.TextureSlotsCount = 3;
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x000E5F70 File Offset: 0x000E4170
		public override bool Simulate(float dt)
		{
			this.m_age += dt;
			bool flag = false;
			if (this.m_visible || this.m_age < 2f)
			{
				this.m_toGenerate += (this.IsStopped ? 0f : (5f * dt));
				for (int i = 0; i < base.Particles.Length; i++)
				{
					FireParticleSystem.Particle particle = base.Particles[i];
					if (particle.IsActive)
					{
						flag = true;
						particle.Time += dt;
						particle.TimeToLive -= dt;
						if (particle.TimeToLive > 0f)
						{
							FireParticleSystem.Particle particle2 = particle;
							particle2.Position.Y = particle2.Position.Y + particle.Speed * dt;
							particle.TextureSlot = (int)MathUtils.Min(9f * particle.Time / 1.25f, 8f);
						}
						else
						{
							particle.IsActive = false;
						}
					}
					else if (this.m_toGenerate >= 1f)
					{
						particle.IsActive = true;
						particle.Position = this.m_position + 0.25f * this.m_size * new Vector3(this.m_random.Float(-1f, 1f), 0f, this.m_random.Float(-1f, 1f));
						particle.Color = Color.White;
						particle.Size = new Vector2(this.m_size);
						particle.Speed = this.m_random.Float(0.45f, 0.55f) * this.m_size / 0.15f;
						particle.Time = 0f;
						particle.TimeToLive = this.m_random.Float(0.5f, 2f);
						particle.FlipX = (this.m_random.Int(0, 1) == 0);
						particle.FlipY = (this.m_random.Int(0, 1) == 0);
						this.m_toGenerate -= 1f;
					}
				}
				this.m_toGenerate = MathUtils.Remainder(this.m_toGenerate, 1f);
			}
			this.m_visible = false;
			return this.IsStopped && !flag;
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x000E61A8 File Offset: 0x000E43A8
		public override void Draw(Camera camera)
		{
			float num = Vector3.Dot(this.m_position - camera.ViewPosition, camera.ViewDirection);
			if (num > -0.5f && num <= this.m_maxVisibilityDistance && Vector3.DistanceSquared(this.m_position, camera.ViewPosition) <= this.m_maxVisibilityDistance * this.m_maxVisibilityDistance)
			{
				this.m_visible = true;
				base.Draw(camera);
			}
		}

		// Token: 0x040010BA RID: 4282
		public Game.Random m_random = new Game.Random();

		// Token: 0x040010BB RID: 4283
		public Vector3 m_position;

		// Token: 0x040010BC RID: 4284
		public float m_size;

		// Token: 0x040010BD RID: 4285
		public float m_toGenerate;

		// Token: 0x040010BE RID: 4286
		public bool m_visible;

		// Token: 0x040010BF RID: 4287
		public float m_maxVisibilityDistance;

		// Token: 0x040010C0 RID: 4288
		public float m_age;

		// Token: 0x0200067B RID: 1659
		public class Particle : Game.Particle
		{
			// Token: 0x040021B3 RID: 8627
			public float Time;

			// Token: 0x040021B4 RID: 8628
			public float TimeToLive;

			// Token: 0x040021B5 RID: 8629
			public float Speed;
		}
	}
}
