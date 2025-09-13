using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200014D RID: 333
	public class LeavesParticleSystem : ParticleSystem<LeavesParticleSystem.Particle>
	{
		// Token: 0x06000678 RID: 1656 RVA: 0x00025E88 File Offset: 0x00024088
		public LeavesParticleSystem(SubsystemTerrain subsystemTerrain, Point3 point, int leavesCount, bool fadeIn, bool createFallenLeaves, int value) : base(leavesCount)
		{
			this.m_subsystemTerrain = subsystemTerrain;
			this.m_point = point;
			this.m_fadeIn = fadeIn;
			this.m_createFallenLeaves = createFallenLeaves;
			base.Texture = ContentManager.Get<Texture2D>("Textures/LeafParticle", null);
			base.TextureSlotsCount = 1;
			LeavesBlock24 leavesBlock = BlocksManager.Blocks[Terrain.ExtractContents(value)] as LeavesBlock24;
			Color color = (leavesBlock != null) ? leavesBlock.GetLeavesBlockColor(value, this.m_subsystemTerrain.Terrain, point.X, point.Y, point.Z) : Color.Transparent;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				float f = this.m_random.Float();
				Color color2 = Color.Lerp(new Color(180, 120, 120), new Color(200, 255, 255), this.m_random.Float(0f, 1f));
				LeavesParticleSystem.Particle particle = base.Particles[i];
				particle.IsActive = true;
				particle.EndTime = 12f;
				particle.Position = new Vector3(point) + new Vector3(0.5f) + 0.45f * new Vector3(this.m_random.Float(-1f, 1f), MathUtils.Lerp(1f, -1f, f), this.m_random.Float(-1f, 1f));
				particle.Light = 7;
				particle.BaseColor = color * color2;
				particle.Color = Color.Transparent;
				particle.BillboardingMode = ParticleBillboardingMode.None;
				particle.Size = new Vector2(0.18f) * this.m_random.Float(0.75f, 1f);
				particle.Speed = MathUtils.Lerp(1.5f, 3.5f, f);
				particle.Phase = this.m_random.Float(0f, 6.2831855f);
				particle.PhaseSpeed = 2f * particle.Speed * this.m_random.Float(0.75f, 1.25f);
				particle.Angle = this.m_random.Float(0f, 6.2831855f);
				particle.AngleSpeed = (float)this.m_random.Sign() * this.m_random.Float(1f, 3f);
				particle.FlipX = this.m_random.Bool();
				particle.FlipY = this.m_random.Bool();
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00026128 File Offset: 0x00024328
		public override bool Simulate(float dt)
		{
			Terrain terrain = this.m_subsystemTerrain.Terrain;
			bool flag = false;
			for (int i = 0; i < base.Particles.Length; i++)
			{
				LeavesParticleSystem.Particle particle = base.Particles[i];
				if (particle.IsActive)
				{
					if (particle.BillboardingMode == ParticleBillboardingMode.None)
					{
						particle.Phase += particle.PhaseSpeed * dt;
						particle.Rotation = -0.5f * MathUtils.Sin(particle.Phase) + 1.5707964f;
						particle.Angle += particle.AngleSpeed * dt;
						Vector2 v = Vector2.Rotate(Vector2.UnitX, particle.Rotation);
						Vector2 vector = Vector2.Perpendicular(v);
						Vector2 vector2 = Vector2.Rotate(Vector2.UnitY, particle.Angle);
						particle.Right = particle.Size.X * new Vector3(v.X * vector2.X, v.Y, v.X * vector2.Y);
						particle.Up = particle.Size.Y * new Vector3(vector.X * vector2.X, vector.Y, vector.X * vector2.Y);
						float num = MathUtils.Saturate(4f * particle.Time);
						particle.Position += 0.8f * particle.Speed * num * dt * new Vector3(0f, -1f, 0f);
						particle.Position += 0.4f * particle.Speed * num * dt * MathUtils.Cos(particle.Phase) * new Vector3(vector2.X, 0f, vector2.Y);
						particle.Position += 0.3f * particle.Speed * num * dt * MathUtils.Cos(2f * particle.Phase) * new Vector3(0f, -1f, 0f);
					}
					int num2 = Terrain.ToCell(particle.Position.X);
					int num3 = Terrain.ToCell(particle.Position.Y);
					int num4 = Terrain.ToCell(particle.Position.Z);
					TerrainChunk chunkAtCell = terrain.GetChunkAtCell(num2, num4);
					if (chunkAtCell != null && chunkAtCell.State >= TerrainChunkState.InvalidVertices1)
					{
						particle.Light = terrain.GetCellLight(num2, num3, num4);
					}
					particle.Color = Color.MultiplyColorOnlyNotSaturated(particle.BaseColor, LightingManager.LightIntensityByLightValue[particle.Light]);
					float num5 = MathUtils.Saturate(0.5f * (particle.EndTime - particle.Time));
					if (this.m_fadeIn)
					{
						num5 *= MathUtils.Saturate(1f * particle.Time);
					}
					particle.Color *= num5;
					if (particle.BillboardingMode == ParticleBillboardingMode.None)
					{
						int cellValue = terrain.GetCellValue(num2, num3, num4);
						int num6 = Terrain.ExtractContents(cellValue);
						Block block = BlocksManager.Blocks[num6];
						if (block is WaterBlock)
						{
							particle.EndTime = particle.Time;
						}
						else if (block.IsCollidable && !(block is LeavesBlock24))
						{
							float num7 = 0.5f;
							Ray3 ray = new Ray3(particle.Position - new Vector3((float)num2, (float)num3, (float)num4) + new Vector3(0f, num7, 0f), -Vector3.UnitY);
							int nearestBoxIndex;
							BoundingBox nearestBox;
							float? num8 = block.Raycast(ray, this.m_subsystemTerrain, cellValue, false, out nearestBoxIndex, out nearestBox);
							if (num8 != null)
							{
								float? num9 = num8;
								float num10 = num7 - 0f;
								if (num9.GetValueOrDefault() < num10 & num9 != null)
								{
									particle.BillboardingMode = ParticleBillboardingMode.Horizontal;
									particle.Position = ray.Sample(num8.Value) + new Vector3((float)num2, (float)num3 + 0.03f, (float)num4);
									particle.EndTime = particle.Time + 2f;
									if (this.m_createFallenLeaves)
									{
										this.m_createFallenLeaves = false;
										this.m_subsystemTerrain.Project.FindSubsystem<SubsystemDeciduousLeavesBlockBehavior>(true).CreateFallenLeaves(this.m_point, true);
									}
								}
							}
						}
					}
					particle.Time += dt;
					if (particle.Time >= particle.EndTime)
					{
						particle.IsActive = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			return !flag;
		}

		// Token: 0x04000310 RID: 784
		private SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000311 RID: 785
		private Game.Random m_random = new Game.Random();

		// Token: 0x04000312 RID: 786
		private Point3 m_point;

		// Token: 0x04000313 RID: 787
		private bool m_fadeIn;

		// Token: 0x04000314 RID: 788
		private bool m_createFallenLeaves;

		// Token: 0x02000518 RID: 1304
		public class Particle : Game.Particle
		{
			// Token: 0x04001D3C RID: 7484
			public float Time;

			// Token: 0x04001D3D RID: 7485
			public float EndTime;

			// Token: 0x04001D3E RID: 7486
			public float Speed;

			// Token: 0x04001D3F RID: 7487
			public float Phase;

			// Token: 0x04001D40 RID: 7488
			public float PhaseSpeed;

			// Token: 0x04001D41 RID: 7489
			public Color BaseColor;

			// Token: 0x04001D42 RID: 7490
			public int Light;

			// Token: 0x04001D43 RID: 7491
			public float Angle;

			// Token: 0x04001D44 RID: 7492
			public float AngleSpeed;
		}
	}
}
