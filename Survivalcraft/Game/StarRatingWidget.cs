using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003FA RID: 1018
	public class StarRatingWidget : Widget
	{
		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x00136E80 File Offset: 0x00135080
		// (set) Token: 0x060022A6 RID: 8870 RVA: 0x00136E88 File Offset: 0x00135088
		public float StarSize { get; set; }

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x00136E91 File Offset: 0x00135091
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x00136E99 File Offset: 0x00135099
		public Color ForeColor { get; set; }

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060022A9 RID: 8873 RVA: 0x00136EA2 File Offset: 0x001350A2
		// (set) Token: 0x060022AA RID: 8874 RVA: 0x00136EAA File Offset: 0x001350AA
		public Color BackColor { get; set; }

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060022AB RID: 8875 RVA: 0x00136EB3 File Offset: 0x001350B3
		// (set) Token: 0x060022AC RID: 8876 RVA: 0x00136EBB File Offset: 0x001350BB
		public float Rating
		{
			get
			{
				return this.m_rating;
			}
			set
			{
				this.m_rating = MathUtils.Clamp(value, 0f, 5f);
			}
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x00136ED4 File Offset: 0x001350D4
		public StarRatingWidget()
		{
			this.m_texture = ContentManager.Get<Texture2D>("Textures/Gui/RatingStar", null);
			this.ForeColor = new Color(255, 192, 0);
			this.BackColor = new Color(96, 96, 96);
			this.StarSize = 64f;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x00136F2C File Offset: 0x0013512C
		public override void Update()
		{
			if (base.Input.Press != null && base.HitTestGlobal(base.Input.Press.Value, null) == this)
			{
				Vector2 vector = base.ScreenToWidget(base.Input.Press.Value);
				this.Rating = (float)((int)MathUtils.Floor(5f * vector.X / base.ActualSize.X + 1f));
			}
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x00136FB0 File Offset: 0x001351B0
		public override void Draw(Widget.DrawContext dc)
		{
			TexturedBatch2D texturedBatch2D = dc.PrimitivesRenderer2D.TexturedBatch(this.m_texture, false, 0, DepthStencilState.None, null, null, SamplerState.LinearWrap);
			float x = 0f;
			float x2 = base.ActualSize.X * this.Rating / 5f;
			float x3 = base.ActualSize.X;
			float y = 0f;
			float y2 = base.ActualSize.Y;
			int count = texturedBatch2D.TriangleVertices.Count;
			texturedBatch2D.QueueQuad(new Vector2(x, y), new Vector2(x2, y2), 0f, new Vector2(0f, 0f), new Vector2(this.Rating, 1f), this.ForeColor * base.GlobalColorTransform);
			texturedBatch2D.QueueQuad(new Vector2(x2, y), new Vector2(x3, y2), 0f, new Vector2(this.Rating, 0f), new Vector2(5f, 1f), this.BackColor * base.GlobalColorTransform);
			texturedBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x001370CE File Offset: 0x001352CE
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.DesiredSize = new Vector2(5f * this.StarSize, this.StarSize);
		}

		// Token: 0x040017F3 RID: 6131
		public Texture2D m_texture;

		// Token: 0x040017F4 RID: 6132
		public float m_rating;
	}
}
