using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x020001D6 RID: 470
	public class SubsystemGlow : Subsystem, IDrawable
	{
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x0008B03C File Offset: 0x0008923C
		public int[] DrawOrders
		{
			get
			{
				return SubsystemGlow.m_drawOrders;
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x0008B044 File Offset: 0x00089244
		public GlowPoint AddGlowPoint()
		{
			GlowPoint glowPoint = new GlowPoint();
			this.m_glowPoints.Add(glowPoint, true);
			return glowPoint;
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0008B065 File Offset: 0x00089265
		public void RemoveGlowPoint(GlowPoint glowPoint)
		{
			this.m_glowPoints.Remove(glowPoint);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0008B074 File Offset: 0x00089274
		public void Draw(Camera camera, int drawOrder)
		{
			foreach (GlowPoint key in this.m_glowPoints.Keys)
			{
				if (key.Color.A > 0)
				{
					Vector3 vector = key.Position - camera.ViewPosition;
					float num = Vector3.Dot(vector, camera.ViewDirection);
					if (num > 0.01f)
					{
						float num2 = vector.Length();
						if (num2 < this.m_subsystemSky.VisibilityRange)
						{
							float num3 = key.Size;
							if (key.FarDistance > 0f)
							{
								num3 += (key.FarSize - key.Size) * MathUtils.Saturate(num2 / key.FarDistance);
							}
							Vector3 v = (0f - (0.01f + 0.02f * num)) / num2 * vector;
							Color color = Color.LerpNotSaturated(key.Color, this.m_subsystemSky.ViewFogColor, this.m_subsystemSky.CalculateFog(camera.ViewPosition, key.Position));
							Vector3 p = key.Position + num3 * (-key.Right - key.Up) + v;
							Vector3 p2 = key.Position + num3 * (key.Right - key.Up) + v;
							Vector3 p3 = key.Position + num3 * (key.Right + key.Up) + v;
							Vector3 p4 = key.Position + num3 * (-key.Right + key.Up) + v;
							this.m_batchesByType[(int)key.Type].QueueQuad(p, p2, p3, p4, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(0f, 1f), color);
						}
					}
				}
			}
			this.m_primitivesRenderer.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0008B2DC File Offset: 0x000894DC
		public override void Load(ValuesDictionary valuesDictionary)
		{
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_batchesByType[0] = this.m_primitivesRenderer.TexturedBatch(ContentManager.Get<Texture2D>("Textures/RoundGlow", null), false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.LinearClamp);
			this.m_batchesByType[1] = this.m_primitivesRenderer.TexturedBatch(ContentManager.Get<Texture2D>("Textures/SquareGlow", null), false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.LinearClamp);
			this.m_batchesByType[2] = this.m_primitivesRenderer.TexturedBatch(ContentManager.Get<Texture2D>("Textures/HorizontalRectGlow", null), false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.LinearClamp);
			this.m_batchesByType[3] = this.m_primitivesRenderer.TexturedBatch(ContentManager.Get<Texture2D>("Textures/VerticalRectGlow", null), false, 0, DepthStencilState.DepthRead, RasterizerState.CullCounterClockwiseScissor, BlendState.AlphaBlend, SamplerState.LinearClamp);
		}

		// Token: 0x0400083C RID: 2108
		public SubsystemSky m_subsystemSky;

		// Token: 0x0400083D RID: 2109
		public Dictionary<GlowPoint, bool> m_glowPoints = new Dictionary<GlowPoint, bool>();

		// Token: 0x0400083E RID: 2110
		public PrimitivesRenderer3D m_primitivesRenderer = new PrimitivesRenderer3D();

		// Token: 0x0400083F RID: 2111
		public TexturedBatch3D[] m_batchesByType = new TexturedBatch3D[4];

		// Token: 0x04000840 RID: 2112
		public static int[] m_drawOrders = new int[]
		{
			110
		};
	}
}
