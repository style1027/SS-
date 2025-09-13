using System;
using Engine;
using Engine.Graphics;
using Engine.Media;
using GameEntitySystem;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000255 RID: 597
	public class ComponentScreenOverlays : Component, IDrawable, IUpdateable
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x000CB6FB File Offset: 0x000C98FB
		// (set) Token: 0x0600154D RID: 5453 RVA: 0x000CB703 File Offset: 0x000C9903
		public float BlackoutFactor { get; set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x000CB70C File Offset: 0x000C990C
		// (set) Token: 0x0600154F RID: 5455 RVA: 0x000CB714 File Offset: 0x000C9914
		public float RedoutFactor { get; set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x000CB71D File Offset: 0x000C991D
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x000CB725 File Offset: 0x000C9925
		public float GreenoutFactor { get; set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x000CB72E File Offset: 0x000C992E
		// (set) Token: 0x06001553 RID: 5459 RVA: 0x000CB736 File Offset: 0x000C9936
		public string FloatingMessage { get; set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x000CB73F File Offset: 0x000C993F
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x000CB747 File Offset: 0x000C9947
		public float FloatingMessageFactor { get; set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x000CB750 File Offset: 0x000C9950
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x000CB758 File Offset: 0x000C9958
		public string Message { get; set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x000CB761 File Offset: 0x000C9961
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x000CB769 File Offset: 0x000C9969
		public float MessageFactor { get; set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x000CB772 File Offset: 0x000C9972
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x000CB77A File Offset: 0x000C997A
		public float IceFactor { get; set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x000CB783 File Offset: 0x000C9983
		public UpdateOrder UpdateOrder
		{
			get
			{
				return UpdateOrder.Reset;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x000CB787 File Offset: 0x000C9987
		public int[] DrawOrders
		{
			get
			{
				return ComponentScreenOverlays.m_drawOrders;
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x000CB790 File Offset: 0x000C9990
		public void Update(float dt)
		{
			bool flag = this.m_subsystemSky.ViewUnderWaterDepth > 0f;
			if (flag != this.m_isUnderWater)
			{
				this.m_isUnderWater = flag;
				this.m_waterSurfaceCrossTime = new double?(this.m_subsystemTime.GameTime);
			}
			this.BlackoutFactor = 0f;
			this.RedoutFactor = 0f;
			this.GreenoutFactor = 0f;
			this.IceFactor = 0f;
			this.FloatingMessage = null;
			this.FloatingMessageFactor = 0f;
			this.Message = null;
			this.MessageFactor = 0f;
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x000CB828 File Offset: 0x000C9A28
		public void Draw(Camera camera, int drawOrder)
		{
			if (this.m_componentPlayer.GameWidget != camera.GameWidget)
			{
				return;
			}
			if (this.m_waterSurfaceCrossTime != null)
			{
				float num = (float)(this.m_subsystemTime.GameTime - this.m_waterSurfaceCrossTime.Value);
				float num2 = 0.66f * MathUtils.Sqr(MathUtils.Saturate(1f - 0.75f * num));
				if (num2 > 0.01f)
				{
					Matrix matrix = default(Matrix);
					matrix.Translation = Vector3.Zero;
					matrix.Forward = camera.ViewDirection;
					matrix.Right = Vector3.Normalize(Vector3.Cross(camera.ViewUp, matrix.Forward));
					matrix.Up = Vector3.Normalize(Vector3.Cross(matrix.Right, matrix.Forward));
					Vector3 vector = matrix.ToYawPitchRoll();
					Vector2 zero = Vector2.Zero;
					zero.X -= 2f * vector.X / 3.1415927f + 0.05f * MathUtils.Sin(5f * num);
					zero.Y += 2f * vector.Y / 3.1415927f + (this.m_isUnderWater ? (0.75f * num) : (-0.75f * num));
					Texture2D texture = ContentManager.Get<Texture2D>("Textures/SplashOverlay", null);
					this.DrawTexturedOverlay(camera, texture, new Color(156, 206, 210), num2, num2, zero);
				}
			}
			if (this.IceFactor > 0f)
			{
				this.DrawIceOverlay(camera, this.IceFactor);
			}
			if (this.RedoutFactor > 0.01f)
			{
				this.DrawOverlay(camera, new Color(255, 64, 0), MathUtils.Saturate(2f * (this.RedoutFactor - 0.5f)), this.RedoutFactor);
			}
			if (this.BlackoutFactor > 0.01f)
			{
				this.DrawOverlay(camera, Color.Black, MathUtils.Saturate(2f * (this.BlackoutFactor - 0.5f)), this.BlackoutFactor);
			}
			if (this.GreenoutFactor > 0.01f)
			{
				this.DrawOverlay(camera, new Color(166, 175, 103), this.GreenoutFactor, MathUtils.Saturate(2f * this.GreenoutFactor));
			}
			if (!string.IsNullOrEmpty(this.FloatingMessage) && this.FloatingMessageFactor > 0.01f)
			{
				this.DrawFloatingMessage(camera, this.FloatingMessage, this.FloatingMessageFactor);
			}
			if (!string.IsNullOrEmpty(this.Message) && this.MessageFactor > 0.01f)
			{
				this.DrawMessage(camera, this.Message, this.MessageFactor);
			}
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x000CBAC0 File Offset: 0x000C9CC0
		public override void Load(ValuesDictionary valuesDictionary, IdToEntityMap idToEntityMap)
		{
			this.m_subsystemTime = base.Project.FindSubsystem<SubsystemTime>(true);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>(true);
			this.m_subsystemSky = base.Project.FindSubsystem<SubsystemSky>(true);
			this.m_componentGui = base.Entity.FindComponent<ComponentGui>(true);
			this.m_componentPlayer = base.Entity.FindComponent<ComponentPlayer>(true);
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000CBB28 File Offset: 0x000C9D28
		public void DrawOverlay(Camera camera, Color color, float innerFactor, float outerFactor)
		{
			Vector2 viewportSize = camera.ViewportSize;
			Vector2 vector = new Vector2(0f, 0f);
			Vector2 vector2 = new Vector2(viewportSize.X, 0f);
			Vector2 vector3 = new Vector2(viewportSize.X, viewportSize.Y);
			Vector2 vector4 = new Vector2(0f, viewportSize.Y);
			Vector2 p = new Vector2(viewportSize.X / 2f, viewportSize.Y / 2f);
			Color color2 = color * outerFactor;
			Color color3 = color * innerFactor;
			FlatBatch2D flatBatch2D = this.m_primitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, BlendState.AlphaBlend);
			int count = flatBatch2D.TriangleVertices.Count;
			flatBatch2D.QueueTriangle(vector, vector2, p, 0f, color2, color2, color3);
			flatBatch2D.QueueTriangle(vector2, vector3, p, 0f, color2, color2, color3);
			flatBatch2D.QueueTriangle(vector3, vector4, p, 0f, color2, color2, color3);
			flatBatch2D.QueueTriangle(vector4, vector, p, 0f, color2, color2, color3);
			flatBatch2D.TransformTriangles(camera.ViewportMatrix, count, -1);
			flatBatch2D.Flush(true);
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000CBC50 File Offset: 0x000C9E50
		public void DrawTexturedOverlay(Camera camera, Texture2D texture, Color color, float innerFactor, float outerFactor, Vector2 offset)
		{
			Vector2 viewportSize = camera.ViewportSize;
			float num = viewportSize.X / viewportSize.Y;
			Vector2 vector = new Vector2(0f, 0f);
			Vector2 vector2 = new Vector2(viewportSize.X, 0f);
			Vector2 vector3 = new Vector2(viewportSize.X, viewportSize.Y);
			Vector2 vector4 = new Vector2(0f, viewportSize.Y);
			Vector2 p = new Vector2(viewportSize.X / 2f, viewportSize.Y / 2f);
			offset.X = MathUtils.Remainder(offset.X, 1f);
			offset.Y = MathUtils.Remainder(offset.Y, 1f);
			Vector2 vector5 = new Vector2(0f, 0f) + offset;
			Vector2 vector6 = new Vector2(num, 0f) + offset;
			Vector2 vector7 = new Vector2(num, 1f) + offset;
			Vector2 vector8 = new Vector2(0f, 1f) + offset;
			Vector2 texCoord = new Vector2(num / 2f, 0.5f) + offset;
			Color color2 = color * outerFactor;
			Color color3 = color * innerFactor;
			TexturedBatch2D texturedBatch2D = this.m_primitivesRenderer2D.TexturedBatch(texture, false, 0, DepthStencilState.None, null, BlendState.Additive, SamplerState.PointWrap);
			int count = texturedBatch2D.TriangleVertices.Count;
			texturedBatch2D.QueueTriangle(vector, vector2, p, 0f, vector5, vector6, texCoord, color2, color2, color3);
			texturedBatch2D.QueueTriangle(vector2, vector3, p, 0f, vector6, vector7, texCoord, color2, color2, color3);
			texturedBatch2D.QueueTriangle(vector3, vector4, p, 0f, vector7, vector8, texCoord, color2, color2, color3);
			texturedBatch2D.QueueTriangle(vector4, vector, p, 0f, vector8, vector5, texCoord, color2, color2, color3);
			texturedBatch2D.TransformTriangles(camera.ViewportMatrix, count, -1);
			texturedBatch2D.Flush(true);
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x000CBE4C File Offset: 0x000CA04C
		public void DrawIceOverlay(Camera camera, float factor)
		{
			Vector2 viewportSize = camera.ViewportSize;
			float s = (camera.Eye != null) ? 1.3f : 1f;
			float num = (camera.Eye != null) ? MathUtils.Pow(factor, 0.4f) : factor;
			Vector2 v = (camera.Eye != null) ? viewportSize : new Vector2(1f);
			float num2 = v.Length();
			Point2 point = new Point2((int)MathUtils.Round(12f * viewportSize.X / viewportSize.Y), (int)MathUtils.Round(12f));
			if (this.m_iceVertices == null || this.m_cellsCount != point)
			{
				this.m_cellsCount = point;
				this.m_random.Seed(0);
				this.m_iceVertices = new Vector2[(point.X + 1) * (point.Y + 1)];
				for (int i = 0; i <= point.X; i++)
				{
					for (int j = 0; j <= point.Y; j++)
					{
						float num3 = (float)i;
						float num4 = (float)j;
						if (i != 0 && i != point.X)
						{
							num3 += this.m_random.Float(-0.4f, 0.4f);
						}
						if (j != 0 && j != point.Y)
						{
							num4 += this.m_random.Float(-0.4f, 0.4f);
						}
						float x = num3 / (float)point.X;
						float y = num4 / (float)point.Y;
						this.m_iceVertices[i + j * (point.X + 1)] = new Vector2(x, y);
					}
				}
			}
			Vector3 vector = Vector3.UnitX / camera.ProjectionMatrix.M11 * 2f * 0.2f * s;
			Vector3 vector2 = Vector3.UnitY / camera.ProjectionMatrix.M22 * 2f * 0.2f * s;
			Vector3 v2 = -0.2f * Vector3.UnitZ - 0.5f * (vector + vector2);
			if (this.m_light == null || Time.PeriodicEvent(0.05000000074505806, 0.0))
			{
				this.m_light = new float?(LightingManager.CalculateSmoothLight(this.m_subsystemTerrain, camera.ViewPosition) ?? this.m_light.GetValueOrDefault(1f));
			}
			Color color = Color.MultiplyColorOnly(Color.White, this.m_light.Value);
			this.m_random.Seed(0);
			Texture2D texture = ContentManager.Get<Texture2D>("Textures/IceOverlay", null);
			TexturedBatch3D texturedBatch3D = this.m_primitivesRenderer3D.TexturedBatch(texture, false, 0, DepthStencilState.None, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, SamplerState.PointWrap);
			Vector2 v3 = new Vector2(viewportSize.X / viewportSize.Y, 1f);
			Vector2 vector3 = new Vector2((float)(point.X - 1), (float)(point.Y - 1));
			for (int k = 0; k < point.X; k++)
			{
				for (int l = 0; l < point.Y; l++)
				{
					float num5 = (new Vector2((float)(2 * k) / vector3.X - 1f, (float)(2 * l) / vector3.Y - 1f) * v).Length() / num2;
					if (1f - num5 + this.m_random.Float(0f, 0.05f) < num)
					{
						Vector2 v4 = this.m_iceVertices[k + l * (point.X + 1)];
						Vector2 v5 = this.m_iceVertices[k + 1 + l * (point.X + 1)];
						Vector2 v6 = this.m_iceVertices[k + 1 + (l + 1) * (point.X + 1)];
						Vector2 v7 = this.m_iceVertices[k + (l + 1) * (point.X + 1)];
						Vector3 vector4 = v2 + v4.X * vector + v4.Y * vector2;
						Vector3 p = v2 + v5.X * vector + v5.Y * vector2;
						Vector3 vector5 = v2 + v6.X * vector + v6.Y * vector2;
						Vector3 p2 = v2 + v7.X * vector + v7.Y * vector2;
						Vector2 vector6 = v4 * v3;
						Vector2 texCoord = v5 * v3;
						Vector2 vector7 = v6 * v3;
						Vector2 texCoord2 = v7 * v3;
						texturedBatch3D.QueueTriangle(vector4, p, vector5, vector6, texCoord, vector7, color);
						texturedBatch3D.QueueTriangle(vector5, p2, vector4, vector7, texCoord2, vector6, color);
					}
				}
			}
			texturedBatch3D.Flush(camera.ProjectionMatrix, true);
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x000CC3A8 File Offset: 0x000CA5A8
		public void DrawFloatingMessage(Camera camera, string message, float factor)
		{
			BitmapFont font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
			if (camera.Eye == null)
			{
				Vector2 position = camera.ViewportSize / 2f;
				position.X += 0.07f * camera.ViewportSize.X * (float)MathUtils.Sin(1.7300000190734863 * Time.FrameStartTime);
				position.Y += 0.07f * camera.ViewportSize.Y * (float)MathUtils.Cos(1.1200000047683716 * Time.FrameStartTime);
				FontBatch2D fontBatch2D = this.m_primitivesRenderer2D.FontBatch(font, 1, DepthStencilState.None, null, BlendState.AlphaBlend, null);
				int count = fontBatch2D.TriangleVertices.Count;
				fontBatch2D.QueueText(message, position, 0f, Color.White * factor, TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, Vector2.One * camera.GameWidget.GlobalScale, Vector2.Zero, 0f);
				fontBatch2D.TransformTriangles(camera.ViewportMatrix, count, -1);
				fontBatch2D.Flush(true);
				return;
			}
			Vector3 position2 = -4f * Vector3.UnitZ;
			position2.X += 0.28f * (float)MathUtils.Sin(1.7300000190734863 * Time.FrameStartTime);
			position2.Y += 0.28f * (float)MathUtils.Cos(1.1200000047683716 * Time.FrameStartTime);
			FontBatch3D fontBatch3D = this.m_primitivesRenderer3D.FontBatch(font, 1, DepthStencilState.None, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, null);
			fontBatch3D.QueueText(message, position2, 0.008f * Vector3.UnitX, -0.008f * Vector3.UnitY, Color.White * factor, TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, Vector2.Zero);
			fontBatch3D.Flush(camera.ProjectionMatrix, true);
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000CC584 File Offset: 0x000CA784
		public void DrawMessage(Camera camera, string message, float factor)
		{
			BitmapFont font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
			if (camera.Eye == null)
			{
				Vector2 position = new Vector2(camera.ViewportSize.X / 2f, camera.ViewportSize.Y - 25f);
				FontBatch2D fontBatch2D = this.m_primitivesRenderer2D.FontBatch(font, 0, DepthStencilState.None, null, BlendState.AlphaBlend, null);
				int count = fontBatch2D.TriangleVertices.Count;
				fontBatch2D.QueueText(message, position, 0f, Color.Gray * factor, TextAnchor.HorizontalCenter | TextAnchor.Bottom, Vector2.One * camera.GameWidget.GlobalScale, Vector2.Zero, 0f);
				fontBatch2D.TransformTriangles(camera.ViewportMatrix, count, -1);
				fontBatch2D.Flush(true);
				return;
			}
			Vector3 position2 = -4f * Vector3.UnitZ + -0.24f / camera.ProjectionMatrix.M22 * 2f * Vector3.UnitY;
			FontBatch3D fontBatch3D = this.m_primitivesRenderer3D.FontBatch(font, 0, DepthStencilState.None, RasterizerState.CullNoneScissor, BlendState.AlphaBlend, null);
			fontBatch3D.QueueText(message, position2, 0.0104f * Vector3.UnitX, -0.0104f * Vector3.UnitY, Color.White * factor, TextAnchor.HorizontalCenter | TextAnchor.VerticalCenter, Vector2.Zero);
			fontBatch3D.Flush(camera.ProjectionMatrix, true);
		}

		// Token: 0x04000DE5 RID: 3557
		public SubsystemTime m_subsystemTime;

		// Token: 0x04000DE6 RID: 3558
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x04000DE7 RID: 3559
		public SubsystemSky m_subsystemSky;

		// Token: 0x04000DE8 RID: 3560
		public ComponentGui m_componentGui;

		// Token: 0x04000DE9 RID: 3561
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04000DEA RID: 3562
		public PrimitivesRenderer2D m_primitivesRenderer2D = new PrimitivesRenderer2D();

		// Token: 0x04000DEB RID: 3563
		public PrimitivesRenderer3D m_primitivesRenderer3D = new PrimitivesRenderer3D();

		// Token: 0x04000DEC RID: 3564
		public Game.Random m_random = new Game.Random(0);

		// Token: 0x04000DED RID: 3565
		public Vector2[] m_iceVertices;

		// Token: 0x04000DEE RID: 3566
		public Point2 m_cellsCount;

		// Token: 0x04000DEF RID: 3567
		public float? m_light;

		// Token: 0x04000DF0 RID: 3568
		public double? m_waterSurfaceCrossTime;

		// Token: 0x04000DF1 RID: 3569
		public bool m_isUnderWater;

		// Token: 0x04000DF2 RID: 3570
		public static int[] m_drawOrders = new int[]
		{
			1101
		};
	}
}
