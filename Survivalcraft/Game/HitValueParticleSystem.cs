using System;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020002E3 RID: 739
	public class HitValueParticleSystem : ParticleSystem<HitValueParticleSystem.Particle>
	{
		// Token: 0x0600196A RID: 6506 RVA: 0x000EE5E4 File Offset: 0x000EC7E4
		public HitValueParticleSystem(Vector3 position, Vector3 velocity, Color color, string text) : base(1)
		{
			Game.Random random = new Game.Random();
			HitValueParticleSystem.Particle obj = base.Particles[0];
			obj.IsActive = true;
			obj.Position = position;
			obj.TimeToLive = 0.9f;
			obj.Velocity = velocity + random.Vector3(0.75f) * new Vector3(1f, 0f, 1f) + 0.5f * Vector3.UnitY;
			obj.BaseColor = color;
			obj.Text = text;
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x000EE674 File Offset: 0x000EC874
		public override bool Simulate(float dt)
		{
			dt = MathUtils.Clamp(dt, 0f, 0.1f);
			float num = MathUtils.Pow(0.1f, dt);
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				HitValueParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					flag = true;
					particle.TimeToLive -= dt;
					if (particle.TimeToLive > 0f)
					{
						particle.Velocity += new Vector3(0f, 0.5f, 0f) * dt;
						particle.Velocity *= num;
						particle.Position += particle.Velocity * dt;
						particle.Color = particle.BaseColor * MathUtils.Saturate(2f * particle.TimeToLive);
					}
					else
					{
						particle.IsActive = false;
					}
				}
			}
			return !flag;
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x000EE774 File Offset: 0x000EC974
		public override void Draw(Camera camera)
		{
			if (this.m_batch == null)
			{
				this.m_batch = this.SubsystemParticles.PrimitivesRenderer.FontBatch(ContentManager.Get<BitmapFont>("Fonts/Pericles", null), 0, DepthStencilState.None, null, null, null);
			}
			Vector3 viewDirection = camera.ViewDirection;
			Vector3 vector = Vector3.Normalize(Vector3.Cross(viewDirection, Vector3.UnitY));
			Vector3 v = -Vector3.Normalize(Vector3.Cross(vector, viewDirection));
			for (int i = 0; i < base.Particles.Length; i++)
			{
				HitValueParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					float num = Vector3.Distance(camera.ViewPosition, particle.Position);
					float num2 = MathUtils.Saturate(3f * (num - 0.2f));
					float num3 = MathUtils.Saturate(0.2f * (20f - num));
					float num4 = num2 * num3;
					if (num4 > 0f)
					{
						float s = 0.006f * MathUtils.Sqrt(num);
						Color color = particle.Color * num4;
						this.m_batch.QueueText(particle.Text, particle.Position, vector * s, v * s, color, TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, Vector2.Zero);
					}
				}
			}
		}

		// Token: 0x0400114C RID: 4428
		public FontBatch3D m_batch;

		// Token: 0x0200068A RID: 1674
		public class Particle : Game.Particle
		{
			// Token: 0x040021F5 RID: 8693
			public float TimeToLive;

			// Token: 0x040021F6 RID: 8694
			public Vector3 Velocity;

			// Token: 0x040021F7 RID: 8695
			public Color BaseColor;

			// Token: 0x040021F8 RID: 8696
			public string Text;
		}
	}
}
