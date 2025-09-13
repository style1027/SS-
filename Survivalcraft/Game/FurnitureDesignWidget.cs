using System;
using Engine;
using Engine.Graphics;
using Engine.Media;

namespace Game
{
	// Token: 0x020003DC RID: 988
	public class FurnitureDesignWidget : Widget
	{
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060020EE RID: 8430 RVA: 0x00128AF4 File Offset: 0x00126CF4
		// (set) Token: 0x060020EF RID: 8431 RVA: 0x00128AFC File Offset: 0x00126CFC
		public Vector2 Size { get; set; }

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060020F0 RID: 8432 RVA: 0x00128B05 File Offset: 0x00126D05
		// (set) Token: 0x060020F1 RID: 8433 RVA: 0x00128B0D File Offset: 0x00126D0D
		public FurnitureDesignWidget.ViewMode Mode { get; set; }

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060020F2 RID: 8434 RVA: 0x00128B16 File Offset: 0x00126D16
		// (set) Token: 0x060020F3 RID: 8435 RVA: 0x00128B1E File Offset: 0x00126D1E
		public FurnitureDesign Design { get; set; }

		// Token: 0x060020F4 RID: 8436 RVA: 0x00128B28 File Offset: 0x00126D28
		public FurnitureDesignWidget()
		{
			base.ClampToBounds = true;
			this.Size = new Vector2(float.PositiveInfinity);
			this.Mode = FurnitureDesignWidget.ViewMode.Perspective;
			this.m_direction = Vector3.Normalize(new Vector3(1f, -0.5f, -1f));
			this.m_rotationSpeed = new Vector2(2f, 0.5f);
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x00128BA4 File Offset: 0x00126DA4
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.Design == null)
			{
				return;
			}
			Matrix matrix;
			if (this.Mode == FurnitureDesignWidget.ViewMode.Perspective)
			{
				Viewport viewport = Display.Viewport;
				Vector3 vector = new Vector3(0.5f, 0.5f, 0.5f);
				Matrix i = Matrix.CreateLookAt(2.65f * this.m_direction + vector, vector, Vector3.UnitY);
				Matrix m2 = Matrix.CreatePerspectiveFieldOfView(1.2f, base.ActualSize.X / base.ActualSize.Y, 0.4f, 4f);
				Matrix m3 = MatrixUtils.CreateScaleTranslation(base.ActualSize.X, 0f - base.ActualSize.Y, base.ActualSize.X / 2f, base.ActualSize.Y / 2f) * base.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)viewport.Width, -2f / (float)viewport.Height, -1f, 1f);
				matrix = i * m2 * m3;
				FlatBatch3D flatBatch3D = this.m_primitivesRenderer3d.FlatBatch(1, DepthStencilState.DepthRead, null, null);
				for (int j = 0; j <= this.Design.Resolution; j++)
				{
					float num = (float)j / (float)this.Design.Resolution;
					Color color = (j % 2 == 0) ? new Color(56, 56, 56, 56) : new Color(28, 28, 28, 28);
					color *= base.GlobalColorTransform;
					flatBatch3D.QueueLine(new Vector3(num, 0f, 0f), new Vector3(num, 0f, 1f), color);
					flatBatch3D.QueueLine(new Vector3(0f, 0f, num), new Vector3(1f, 0f, num), color);
					flatBatch3D.QueueLine(new Vector3(0f, num, 0f), new Vector3(0f, num, 1f), color);
					flatBatch3D.QueueLine(new Vector3(0f, 0f, num), new Vector3(0f, 1f, num), color);
					flatBatch3D.QueueLine(new Vector3(0f, num, 1f), new Vector3(1f, num, 1f), color);
					flatBatch3D.QueueLine(new Vector3(num, 0f, 1f), new Vector3(num, 1f, 1f), color);
				}
				Color color2 = new Color(64, 64, 64, 255) * base.GlobalColorTransform;
				FontBatch3D fontBatch3D = this.m_primitivesRenderer3d.FontBatch(ContentManager.Get<BitmapFont>("Fonts/Pericles", null), 1, null, null, null, null);
				fontBatch3D.QueueText("Front", new Vector3(0.5f, 0f, 0f), 0.004f * new Vector3(-1f, 0f, 0f), 0.004f * new Vector3(0f, 0f, -1f), color2, TextAnchor.HorizontalCenter);
				fontBatch3D.QueueText("Side", new Vector3(1f, 0f, 0.5f), 0.004f * new Vector3(0f, 0f, -1f), 0.004f * new Vector3(1f, 0f, 0f), color2, TextAnchor.HorizontalCenter);
				if (FurnitureDesignWidget.DrawDebugFurniture)
				{
					this.DebugDraw();
				}
			}
			else
			{
				Vector3 position;
				Vector3 up;
				if (this.Mode == FurnitureDesignWidget.ViewMode.Side)
				{
					position = new Vector3(1f, 0f, 0f);
					up = new Vector3(0f, 1f, 0f);
				}
				else if (this.Mode != FurnitureDesignWidget.ViewMode.Top)
				{
					position = new Vector3(0f, 0f, -10f);
					up = new Vector3(0f, 1f, 0f);
				}
				else
				{
					position = new Vector3(0f, 1f, 0f);
					up = new Vector3(0f, 0f, 1f);
				}
				Viewport viewport2 = Display.Viewport;
				float num2 = MathUtils.Min(base.ActualSize.X, base.ActualSize.Y);
				Matrix m4 = Matrix.CreateLookAt(position, new Vector3(0f, 0f, 0f), up);
				Matrix m5 = Matrix.CreateOrthographic(2f, 2f, -10f, 10f);
				Matrix m6 = MatrixUtils.CreateScaleTranslation(num2, 0f - num2, base.ActualSize.X / 2f, base.ActualSize.Y / 2f) * base.GlobalTransform * MatrixUtils.CreateScaleTranslation(2f / (float)viewport2.Width, -2f / (float)viewport2.Height, -1f, 1f);
				matrix = Matrix.CreateTranslation(-0.5f, -0.5f, -0.5f) * m4 * m5 * m6;
				FlatBatch2D flatBatch2D = this.m_primitivesRenderer2d.FlatBatch(0, null, null, null);
				Matrix m7 = base.GlobalTransform;
				for (int k = 1; k < this.Design.Resolution; k++)
				{
					float num3 = (float)k / (float)this.Design.Resolution;
					Vector2 v = new Vector2(base.ActualSize.X * num3, 0f);
					Vector2 v2 = new Vector2(base.ActualSize.X * num3, base.ActualSize.Y);
					Vector2 v3 = new Vector2(0f, base.ActualSize.Y * num3);
					Vector2 v4 = new Vector2(base.ActualSize.X, base.ActualSize.Y * num3);
					Vector2.Transform(ref v, ref m7, out v);
					Vector2.Transform(ref v2, ref m7, out v2);
					Vector2.Transform(ref v3, ref m7, out v3);
					Vector2.Transform(ref v4, ref m7, out v4);
					Color color3 = (k % 2 == 0) ? new Color(0, 0, 0, 56) : new Color(0, 0, 0, 28);
					Color color4 = (k % 2 == 0) ? new Color(56, 56, 56, 56) : new Color(28, 28, 28, 28);
					color3 *= base.GlobalColorTransform;
					color4 *= base.GlobalColorTransform;
					flatBatch2D.QueueLine(v, v2, 0f, (k % 2 == 0) ? color3 : (color3 * 0.75f));
					flatBatch2D.QueueLine(v + new Vector2(1f, 0f), v2 + new Vector2(1f, 0f), 0f, color4);
					flatBatch2D.QueueLine(v3, v4, 0f, color3);
					flatBatch2D.QueueLine(v3 + new Vector2(0f, 1f), v4 + new Vector2(0f, 1f), 0f, color4);
				}
			}
			Matrix matrix2 = Matrix.Identity;
			FurnitureGeometry geometry = this.Design.Geometry;
			for (int l = 0; l < 6; l++)
			{
				Color globalColorTransform = base.GlobalColorTransform;
				if (this.Mode == FurnitureDesignWidget.ViewMode.Perspective)
				{
					float num4 = LightingManager.LightIntensityByLightValueAndFace[15 + 16 * CellFace.OppositeFace(l)];
					globalColorTransform *= new Color(num4, num4, num4);
				}
				if (geometry.SubsetOpaqueByFace[l] != null)
				{
					BlocksManager.DrawMeshBlock(this.m_primitivesRenderer3d, geometry.SubsetOpaqueByFace[l], globalColorTransform, 1f, ref matrix2, null);
				}
				if (geometry.SubsetAlphaTestByFace[l] != null)
				{
					BlocksManager.DrawMeshBlock(this.m_primitivesRenderer3d, geometry.SubsetAlphaTestByFace[l], globalColorTransform, 1f, ref matrix2, null);
				}
			}
			this.m_primitivesRenderer3d.Flush(matrix, true, int.MaxValue);
			this.m_primitivesRenderer2d.Flush(true, int.MaxValue);
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x001293AC File Offset: 0x001275AC
		public override void Update()
		{
			if (this.Mode != FurnitureDesignWidget.ViewMode.Perspective)
			{
				return;
			}
			if (base.Input.Tap != null && base.HitTestGlobal(base.Input.Tap.Value, null) == this)
			{
				this.m_dragStartPoint = base.Input.Tap;
			}
			if (base.Input.Press != null)
			{
				if (this.m_dragStartPoint != null)
				{
					Vector2 vector = base.ScreenToWidget(base.Input.Press.Value) - base.ScreenToWidget(this.m_dragStartPoint.Value);
					Vector2 vector2 = default(Vector2);
					vector2.Y = -0.01f * vector.X;
					vector2.X = 0.01f * vector.Y;
					if (Time.FrameDuration > 0f)
					{
						this.m_rotationSpeed = vector2 / Time.FrameDuration;
					}
					this.Rotate(vector2);
					this.m_dragStartPoint = base.Input.Press;
					return;
				}
			}
			else
			{
				this.m_dragStartPoint = null;
				this.Rotate(this.m_rotationSpeed * Time.FrameDuration);
				this.m_rotationSpeed *= MathUtils.Pow(0.1f, Time.FrameDuration);
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x00129504 File Offset: 0x00127704
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = (this.Design != null);
			base.DesiredSize = this.Size;
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x00129524 File Offset: 0x00127724
		public void Rotate(Vector2 angles)
		{
			float num = MathUtils.DegToRad(1f);
			Vector3 axis = Vector3.Normalize(Vector3.Cross(this.m_direction, Vector3.UnitY));
			this.m_direction = Vector3.TransformNormal(this.m_direction, Matrix.CreateRotationY(angles.Y));
			float num2 = MathUtils.Acos(Vector3.Dot(this.m_direction, Vector3.UnitY));
			float num3 = MathUtils.Acos(Vector3.Dot(this.m_direction, -Vector3.UnitY));
			angles.X = MathUtils.Min(angles.X, num2 - num);
			angles.X = MathUtils.Max(angles.X, 0f - (num3 - num));
			this.m_direction = Vector3.TransformNormal(this.m_direction, Matrix.CreateFromAxisAngle(axis, angles.X));
			this.m_direction = Vector3.Normalize(this.m_direction);
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x001295FD File Offset: 0x001277FD
		public void DebugDraw()
		{
		}

		// Token: 0x040016E3 RID: 5859
		public static string fName = "FurnitureDesignWidget";

		// Token: 0x040016E4 RID: 5860
		public PrimitivesRenderer2D m_primitivesRenderer2d = new PrimitivesRenderer2D();

		// Token: 0x040016E5 RID: 5861
		public PrimitivesRenderer3D m_primitivesRenderer3d = new PrimitivesRenderer3D();

		// Token: 0x040016E6 RID: 5862
		public Vector2? m_dragStartPoint;

		// Token: 0x040016E7 RID: 5863
		public Vector3 m_direction;

		// Token: 0x040016E8 RID: 5864
		public Vector2 m_rotationSpeed;

		// Token: 0x040016E9 RID: 5865
		public static bool DrawDebugFurniture;

		// Token: 0x0200071D RID: 1821
		public enum ViewMode
		{
			// Token: 0x040023D2 RID: 9170
			Side,
			// Token: 0x040023D3 RID: 9171
			Top,
			// Token: 0x040023D4 RID: 9172
			Front,
			// Token: 0x040023D5 RID: 9173
			Perspective
		}
	}
}
