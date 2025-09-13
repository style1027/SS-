using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003E2 RID: 994
	public class ImageWidget : CanvasWidget
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x0012C401 File Offset: 0x0012A601
		// (set) Token: 0x0600212F RID: 8495 RVA: 0x0012C3F8 File Offset: 0x0012A5F8
		public Texture2D Texture { get; set; }

		// Token: 0x170004DE RID: 1246
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x0012C409 File Offset: 0x0012A609
		public Subtexture SubTexture
		{
			set
			{
				this.Texture = value.Texture;
				this.startPoint = value.TopLeft;
				this.endPoint = value.BottomRight;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x0012C42F File Offset: 0x0012A62F
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x0012C437 File Offset: 0x0012A637
		public float RotateAngle { get; set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06002134 RID: 8500 RVA: 0x0012C440 File Offset: 0x0012A640
		// (set) Token: 0x06002135 RID: 8501 RVA: 0x0012C448 File Offset: 0x0012A648
		public Color ColorTransForm { get; set; }

		// Token: 0x06002136 RID: 8502 RVA: 0x0012C451 File Offset: 0x0012A651
		public ImageWidget()
		{
			base.IsDrawRequired = true;
			this.ColorTransForm = Color.White;
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x0012C484 File Offset: 0x0012A684
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.Texture != null)
			{
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(0, null, null, null);
				TexturedBatch2D texturedBatch2D = dc.PrimitivesRenderer2D.TexturedBatch(this.Texture, true, 0, null, null, null, null);
				int startF = flatBatch2D.TriangleVertices.Count;
				int startT = texturedBatch2D.TriangleVertices.Count;
				texturedBatch2D.QueueQuad(Vector2.Zero + this.Padding, base.Size, 1f, this.startPoint, this.endPoint, this.ColorTransForm);
				texturedBatch2D.TransformTriangles(Matrix.CreateTranslation(-base.Size.X / 2f, -base.Size.Y / 2f, 0f) * Matrix.CreateRotationZ(this.RotateAngle) * Matrix.CreateTranslation(base.Size.X / 2f, base.Size.Y / 2f, 0f) * base.GlobalTransform, startT, -1);
				if (this.Background != null)
				{
					flatBatch2D.QueueQuad(Vector2.Zero, base.Size, 0f, this.Background.Value);
					flatBatch2D.TransformTriangles(base.GlobalTransform, startF, -1);
				}
			}
		}

		// Token: 0x04001704 RID: 5892
		public Vector2 Padding;

		// Token: 0x04001705 RID: 5893
		public Color? Background;

		// Token: 0x04001706 RID: 5894
		public Vector2 startPoint = Vector2.Zero;

		// Token: 0x04001707 RID: 5895
		public Vector2 endPoint = Vector2.One;
	}
}
