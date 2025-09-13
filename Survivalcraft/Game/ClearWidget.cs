using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003CA RID: 970
	public class ClearWidget : Widget
	{
		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x0012470B File Offset: 0x0012290B
		// (set) Token: 0x0600205A RID: 8282 RVA: 0x00124713 File Offset: 0x00122913
		public Color Color { get; set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x0600205B RID: 8283 RVA: 0x0012471C File Offset: 0x0012291C
		// (set) Token: 0x0600205C RID: 8284 RVA: 0x00124724 File Offset: 0x00122924
		public float Depth { get; set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x0600205D RID: 8285 RVA: 0x0012472D File Offset: 0x0012292D
		// (set) Token: 0x0600205E RID: 8286 RVA: 0x00124735 File Offset: 0x00122935
		public int Stencil { get; set; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x0600205F RID: 8287 RVA: 0x0012473E File Offset: 0x0012293E
		// (set) Token: 0x06002060 RID: 8288 RVA: 0x00124746 File Offset: 0x00122946
		public bool ClearColor { get; set; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06002061 RID: 8289 RVA: 0x0012474F File Offset: 0x0012294F
		// (set) Token: 0x06002062 RID: 8290 RVA: 0x00124757 File Offset: 0x00122957
		public bool ClearDepth { get; set; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06002063 RID: 8291 RVA: 0x00124760 File Offset: 0x00122960
		// (set) Token: 0x06002064 RID: 8292 RVA: 0x00124768 File Offset: 0x00122968
		public bool ClearStencil { get; set; }

		// Token: 0x06002065 RID: 8293 RVA: 0x00124774 File Offset: 0x00122974
		public ClearWidget()
		{
			this.ClearColor = true;
			this.ClearDepth = true;
			this.ClearStencil = true;
			this.Color = Color.Black;
			this.Depth = 1f;
			this.Stencil = 0;
			this.IsHitTestVisible = false;
		}

		// Token: 0x06002066 RID: 8294 RVA: 0x001247C0 File Offset: 0x001229C0
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x001247CC File Offset: 0x001229CC
		public override void Draw(Widget.DrawContext dc)
		{
			Display.Clear(this.ClearColor ? new Vector4?(new Vector4(this.Color)) : null, this.ClearDepth ? new float?(this.Depth) : null, this.ClearStencil ? new int?(this.Stencil) : null);
		}
	}
}
