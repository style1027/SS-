using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003F5 RID: 1013
	public class ScrollPanelWidget : ContainerWidget
	{
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06002268 RID: 8808 RVA: 0x0013565D File Offset: 0x0013385D
		// (set) Token: 0x06002269 RID: 8809 RVA: 0x00135665 File Offset: 0x00133865
		public virtual LayoutDirection Direction { get; set; }

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x0013566E File Offset: 0x0013386E
		// (set) Token: 0x0600226B RID: 8811 RVA: 0x00135676 File Offset: 0x00133876
		public virtual float ScrollPosition { get; set; }

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x0013567F File Offset: 0x0013387F
		// (set) Token: 0x0600226D RID: 8813 RVA: 0x00135687 File Offset: 0x00133887
		public virtual float ScrollSpeed { get; set; }

		// Token: 0x0600226E RID: 8814 RVA: 0x00135690 File Offset: 0x00133890
		public ScrollPanelWidget()
		{
			base.ClampToBounds = true;
			this.StartInitialScroll();
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x001356A5 File Offset: 0x001338A5
		public void StartInitialScroll()
		{
			this.ScrollPosition = 12f;
			this.ScrollSpeed = -70f;
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x001356C0 File Offset: 0x001338C0
		public virtual float CalculateScrollAreaLength()
		{
			float num = 0f;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					num = ((this.Direction != LayoutDirection.Horizontal) ? MathUtils.Max(num, child.ParentDesiredSize.Y + 2f * child.Margin.Y) : MathUtils.Max(num, child.ParentDesiredSize.X + 2f * child.Margin.X));
				}
			}
			return num;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0013576C File Offset: 0x0013396C
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					if (this.Direction == LayoutDirection.Horizontal)
					{
						child.Measure(new Vector2(float.MaxValue, MathUtils.Max(parentAvailableSize.Y - 2f * child.Margin.Y, 0f)));
					}
					else
					{
						child.Measure(new Vector2(MathUtils.Max(parentAvailableSize.X - 2f * child.Margin.X, 0f), float.MaxValue));
					}
				}
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x00135838 File Offset: 0x00133A38
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				Vector2 zero = Vector2.Zero;
				Vector2 actualSize = base.ActualSize;
				if (this.Direction == LayoutDirection.Horizontal)
				{
					zero.X -= this.ScrollPosition;
					actualSize.X = zero.X + child.ParentDesiredSize.X;
				}
				else
				{
					zero.Y -= this.ScrollPosition;
					actualSize.Y = zero.Y + child.ParentDesiredSize.Y;
				}
				ContainerWidget.ArrangeChildWidgetInCell(zero, actualSize, child);
			}
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x001358FC File Offset: 0x00133AFC
		public override void Update()
		{
			float num = 50f;
			this.m_scrollAreaLength = this.CalculateScrollAreaLength();
			this.m_scrollBarAlpha = MathUtils.Max(this.m_scrollBarAlpha - 2f * Time.FrameDuration, 0f);
			if (base.Input.Tap != null && this.HitTestPanel(base.Input.Tap.Value))
			{
				this.m_lastDragPosition = new Vector2?(base.ScreenToWidget(base.Input.Tap.Value));
			}
			if (this.m_lastDragPosition != null)
			{
				if (base.Input.Press != null)
				{
					Vector2 vector = base.ScreenToWidget(base.Input.Press.Value);
					Vector2 vector2 = vector - this.m_lastDragPosition.Value;
					float num2;
					if (this.Direction == LayoutDirection.Horizontal)
					{
						this.ScrollPosition += 0f - vector2.X;
						num2 = vector2.X / Time.FrameDuration;
					}
					else
					{
						this.ScrollPosition += 0f - vector2.Y;
						num2 = vector2.Y / Time.FrameDuration;
					}
					float num3 = (MathUtils.Abs(num2) < MathUtils.Abs(this.m_dragSpeed)) ? 20f : 16f;
					this.m_dragSpeed += MathUtils.Saturate(num3 * Time.FrameDuration) * (num2 - this.m_dragSpeed);
					this.m_scrollBarAlpha = 4f;
					this.m_lastDragPosition = new Vector2?(vector);
					this.ScrollSpeed = 0f;
				}
				else
				{
					this.ScrollSpeed = 0f - this.m_dragSpeed;
					this.m_dragSpeed = 0f;
					this.m_lastDragPosition = null;
				}
			}
			if (this.ScrollSpeed != 0f)
			{
				this.ScrollSpeed *= MathUtils.Pow(0.33f, Time.FrameDuration);
				if (MathUtils.Abs(this.ScrollSpeed) < 40f)
				{
					this.ScrollSpeed = 0f;
				}
				this.ScrollPosition += this.ScrollSpeed * Time.FrameDuration;
				this.m_scrollBarAlpha = 3f;
			}
			if (base.Input.Scroll != null && this.HitTestPanel(base.Input.Scroll.Value.XY))
			{
				this.ScrollPosition -= 40f * base.Input.Scroll.Value.Z;
				this.ScrollSpeed = 0f;
				num = 0f;
				this.m_scrollBarAlpha = 3f;
			}
			float num4 = MathUtils.Max(this.m_scrollAreaLength - base.ActualSize.Y, 0f);
			if (this.ScrollPosition < 0f)
			{
				if (this.m_lastDragPosition == null)
				{
					this.ScrollPosition = MathUtils.Min(this.ScrollPosition + 6f * Time.FrameDuration * (0f - this.ScrollPosition + 5f), 0f);
				}
				this.ScrollPosition = MathUtils.Max(this.ScrollPosition, 0f - num);
				this.ScrollSpeed = 0f;
			}
			if (this.ScrollPosition > num4)
			{
				if (this.m_lastDragPosition == null && !float.IsPositiveInfinity(this.ScrollPosition))
				{
					this.ScrollPosition = MathUtils.Max(this.ScrollPosition + 6f * Time.FrameDuration * (num4 - this.ScrollPosition - 5f), num4);
				}
				this.ScrollPosition = MathUtils.Min(this.ScrollPosition, num4 + num);
				this.ScrollSpeed = 0f;
			}
			if (this.m_lastDragPosition != null && (base.Input.Drag != null || base.Input.Hold != null))
			{
				base.Input.Clear();
			}
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x00135D04 File Offset: 0x00133F04
		public override void Draw(Widget.DrawContext dc)
		{
			Color color = new Color(128, 128, 128) * base.GlobalColorTransform * MathUtils.Saturate(this.m_scrollBarAlpha);
			if (color.A > 0 && this.m_scrollAreaLength > 0f)
			{
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
				int count = flatBatch2D.TriangleVertices.Count;
				if (this.Direction == LayoutDirection.Horizontal)
				{
					float scrollPosition = this.ScrollPosition;
					float x = base.ActualSize.X;
					Vector2 corner = new Vector2(scrollPosition / this.m_scrollAreaLength * x, base.ActualSize.Y - 5f);
					Vector2 corner2 = new Vector2((scrollPosition + x) / this.m_scrollAreaLength * x, base.ActualSize.Y - 1f);
					flatBatch2D.QueueQuad(corner, corner2, 0f, color);
				}
				else
				{
					float scrollPosition2 = this.ScrollPosition;
					float y = base.ActualSize.Y;
					Vector2 corner3 = new Vector2(base.ActualSize.X - 5f, scrollPosition2 / this.m_scrollAreaLength * y);
					Vector2 corner4 = new Vector2(base.ActualSize.X - 1f, (scrollPosition2 + y) / this.m_scrollAreaLength * y);
					flatBatch2D.QueueQuad(corner3, corner4, 0f, color);
				}
				flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x00135E74 File Offset: 0x00134074
		public bool HitTestPanel(Vector2 position)
		{
			bool found = false;
			base.HitTestGlobal(position, delegate(Widget widget)
			{
				found = (widget.IsChildWidgetOf(this) || widget == this);
				return true;
			});
			return found;
		}

		// Token: 0x040017D1 RID: 6097
		public Vector2? m_lastDragPosition;

		// Token: 0x040017D2 RID: 6098
		public float m_dragSpeed;

		// Token: 0x040017D3 RID: 6099
		public float m_scrollBarAlpha;

		// Token: 0x040017D4 RID: 6100
		public float m_scrollAreaLength;
	}
}
