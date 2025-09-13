using System;
using Engine;

namespace Game
{
	// Token: 0x020003D7 RID: 983
	public class FireWidget : CanvasWidget
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x001278AF File Offset: 0x00125AAF
		// (set) Token: 0x060020C4 RID: 8388 RVA: 0x001278BC File Offset: 0x00125ABC
		public float ParticlesPerSecond
		{
			get
			{
				return this.m_fireRenderer.ParticlesPerSecond;
			}
			set
			{
				this.m_fireRenderer.ParticlesPerSecond = value;
			}
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x001278CA File Offset: 0x00125ACA
		public FireWidget()
		{
			base.ClampToBounds = true;
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x001278E6 File Offset: 0x00125AE6
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			base.MeasureOverride(parentAvailableSize);
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x001278F6 File Offset: 0x00125AF6
		public override void Draw(Widget.DrawContext dc)
		{
			this.m_fireRenderer.Draw(dc.PrimitivesRenderer2D, 0f, base.GlobalTransform, base.GlobalColorTransform);
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x0012791C File Offset: 0x00125B1C
		public override void Update()
		{
			float dt = MathUtils.Clamp(Time.FrameDuration, 0f, 0.1f);
			this.m_fireRenderer.Origin = new Vector2(0f, base.ActualSize.Y);
			this.m_fireRenderer.CutoffPosition = float.NegativeInfinity;
			this.m_fireRenderer.ParticleSize = 32f;
			this.m_fireRenderer.ParticleSpeed = 32f;
			this.m_fireRenderer.Width = base.ActualSize.X;
			this.m_fireRenderer.MinTimeToLive = 0.5f;
			this.m_fireRenderer.MaxTimeToLive = 2f;
			this.m_fireRenderer.ParticleAnimationPeriod = 1.25f;
			this.m_fireRenderer.Update(dt);
		}

		// Token: 0x040016C4 RID: 5828
		public ScreenSpaceFireRenderer m_fireRenderer = new ScreenSpaceFireRenderer(100);
	}
}
