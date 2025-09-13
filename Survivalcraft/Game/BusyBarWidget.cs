using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003C5 RID: 965
	public class BusyBarWidget : Widget
	{
		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06002025 RID: 8229 RVA: 0x00123D88 File Offset: 0x00121F88
		// (set) Token: 0x06002026 RID: 8230 RVA: 0x00123D90 File Offset: 0x00121F90
		public Color LitBarColor { get; set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06002027 RID: 8231 RVA: 0x00123D99 File Offset: 0x00121F99
		// (set) Token: 0x06002028 RID: 8232 RVA: 0x00123DA1 File Offset: 0x00121FA1
		public Color UnlitBarColor { get; set; }

		// Token: 0x06002029 RID: 8233 RVA: 0x00123DAA File Offset: 0x00121FAA
		public BusyBarWidget()
		{
			this.IsHitTestVisible = false;
			this.LitBarColor = new Color(16, 140, 0);
			this.UnlitBarColor = new Color(48, 48, 48);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x00123DDD File Offset: 0x00121FDD
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.DesiredSize = new Vector2(120f, 12f);
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x00123DFC File Offset: 0x00121FFC
		public override void Draw(Widget.DrawContext dc)
		{
			if (Time.RealTime - this.m_lastBoxesStepTime > 0.25)
			{
				this.m_boxIndex++;
				this.m_lastBoxesStepTime = Time.RealTime;
			}
			FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(0, null, null, null);
			int count = flatBatch2D.TriangleVertices.Count;
			for (int i = 0; i < 5; i++)
			{
				Vector2 v = new Vector2(((float)i + 0.5f) * 24f, 6f);
				Color c = (i == this.m_boxIndex % 5) ? this.LitBarColor : this.UnlitBarColor;
				float v2 = (i == this.m_boxIndex % 5) ? 12f : 8f;
				flatBatch2D.QueueQuad(v - new Vector2(v2) / 2f, v + new Vector2(v2) / 2f, 0f, c * base.GlobalColorTransform);
			}
			flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
		}

		// Token: 0x04001656 RID: 5718
		public const int m_barsCount = 5;

		// Token: 0x04001657 RID: 5719
		public const float m_barSize = 8f;

		// Token: 0x04001658 RID: 5720
		public const float m_barsSpacing = 24f;

		// Token: 0x04001659 RID: 5721
		public int m_boxIndex;

		// Token: 0x0400165A RID: 5722
		public double m_lastBoxesStepTime;
	}
}
