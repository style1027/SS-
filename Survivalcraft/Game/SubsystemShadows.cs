using System;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001F9 RID: 505
	public class SubsystemShadows : Subsystem, IDrawable
	{
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x00098F46 File Offset: 0x00097146
		public int[] DrawOrders
		{
			get
			{
				return SubsystemShadows.m_drawOrders;
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00098F50 File Offset: 0x00097150
		public void QueueShadow(Camera camera, Vector3 shadowPosition, float shadowDiameter, float alpha)
		{
			if (!SettingsManager.ObjectsShadowsEnabled)
			{
				return;
			}
			float num = Vector3.DistanceSquared(camera.ViewPosition, shadowPosition);
			if (num > 1024f)
			{
				return;
			}
			float num2 = MathUtils.Sqrt(num);
			float num3 = MathUtils.Saturate(4f * (1f - num2 / 32f));
			float num4 = shadowDiameter / 2f;
			int num5 = Terrain.ToCell(shadowPosition.X - num4);
			int num6 = Terrain.ToCell(shadowPosition.Z - num4);
			int num7 = Terrain.ToCell(shadowPosition.X + num4);
			int num8 = Terrain.ToCell(shadowPosition.Z + num4);
			for (int i = num5; i <= num7; i++)
			{
				for (int j = num6; j <= num8; j++)
				{
					int num9 = MathUtils.Min(Terrain.ToCell(shadowPosition.Y), 255);
					int num10 = MathUtils.Max(num9 - 2, 0);
					for (int num11 = num9; num11 >= num10; num11--)
					{
						int cellValueFast = this.m_subsystemTerrain.Terrain.GetCellValueFast(i, num11, j);
						int num12 = Terrain.ExtractContents(cellValueFast);
						Block block = BlocksManager.Blocks[num12];
						if (block.ObjectShadowStrength > 0f)
						{
							foreach (BoundingBox boundingBox in block.GetCustomCollisionBoxes(this.m_subsystemTerrain, cellValueFast))
							{
								float num13 = boundingBox.Max.Y + (float)num11;
								if (shadowPosition.Y - num13 > -0.5f)
								{
									float num14 = camera.ViewPosition.Y - num13;
									if (num14 > 0f)
									{
										float num15 = MathUtils.Max(num14 * 0.01f, 0.005f);
										float num16 = MathUtils.Saturate(1f - (shadowPosition.Y - num13) / 2f);
										Vector3 p = new Vector3(boundingBox.Min.X + (float)i, num13 + num15, boundingBox.Min.Z + (float)j);
										Vector3 p2 = new Vector3(boundingBox.Max.X + (float)i, num13 + num15, boundingBox.Min.Z + (float)j);
										Vector3 p3 = new Vector3(boundingBox.Max.X + (float)i, num13 + num15, boundingBox.Max.Z + (float)j);
										Vector3 p4 = new Vector3(boundingBox.Min.X + (float)i, num13 + num15, boundingBox.Max.Z + (float)j);
										this.DrawShadowOverQuad(p, p2, p3, p4, shadowPosition, shadowDiameter, 0.45f * block.ObjectShadowStrength * alpha * num3 * num16);
									}
								}
							}
							break;
						}
						if (num12 == 18)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x00099209 File Offset: 0x00097409
		public void Draw(Camera camera, int drawOrder)
		{
			this.m_primitivesRenderer.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00099224 File Offset: 0x00097424
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_batch = this.m_primitivesRenderer.TexturedBatch(ContentManager.Get<Texture2D>("Textures/Shadow", null), false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.LinearClamp);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00099278 File Offset: 0x00097478
		public void DrawShadowOverQuad(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, Vector3 shadowPosition, float shadowDiameter, float alpha)
		{
			if (alpha > 0.02f)
			{
				Vector2 texCoord = SubsystemShadows.CalculateShadowTextureCoordinate(p1, shadowPosition, shadowDiameter);
				Vector2 texCoord2 = SubsystemShadows.CalculateShadowTextureCoordinate(p2, shadowPosition, shadowDiameter);
				Vector2 texCoord3 = SubsystemShadows.CalculateShadowTextureCoordinate(p3, shadowPosition, shadowDiameter);
				Vector2 texCoord4 = SubsystemShadows.CalculateShadowTextureCoordinate(p4, shadowPosition, shadowDiameter);
				this.m_batch.QueueQuad(p1, p2, p3, p4, texCoord, texCoord2, texCoord3, texCoord4, new Color(0f, 0f, 0f, alpha));
			}
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x000992E5 File Offset: 0x000974E5
		public static Vector2 CalculateShadowTextureCoordinate(Vector3 p, Vector3 shadowPosition, float shadowDiameter)
		{
			return new Vector2(0.5f + (p.X - shadowPosition.X) / shadowDiameter, 0.5f + (p.Z - shadowPosition.Z) / shadowDiameter);
		}

		// Token: 0x04000907 RID: 2311
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000908 RID: 2312
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x04000909 RID: 2313
		public TexturedBatch3D m_batch;

		// Token: 0x0400090A RID: 2314
		public static int[] m_drawOrders = new int[]
		{
			200
		};
	}
}
