using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020003C7 RID: 967
	public class CanvasWidget : ContainerWidget
	{
		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06002038 RID: 8248 RVA: 0x00123F11 File Offset: 0x00122111
		// (set) Token: 0x06002039 RID: 8249 RVA: 0x00123F19 File Offset: 0x00122119
		public Vector2 Size { get; set; } = new Vector2(-1f);

		// Token: 0x0600203A RID: 8250 RVA: 0x00123F22 File Offset: 0x00122122
		public static void SetPosition(Widget widget, Vector2 position)
		{
			CanvasWidget canvasWidget = widget.ParentWidget as CanvasWidget;
			if (canvasWidget == null)
			{
				return;
			}
			canvasWidget.SetWidgetPosition(widget, new Vector2?(position));
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00123F40 File Offset: 0x00122140
		public Vector2? GetWidgetPosition(Widget widget)
		{
			Vector2 value;
			if (this.m_positions.TryGetValue(widget, out value))
			{
				return new Vector2?(value);
			}
			return null;
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x00123F6D File Offset: 0x0012216D
		public void SetWidgetPosition(Widget widget, Vector2? position)
		{
			if (position != null)
			{
				this.m_positions[widget] = position.Value;
				return;
			}
			this.m_positions.Remove(widget);
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x00123F99 File Offset: 0x00122199
		public override void WidgetRemoved(Widget widget)
		{
			this.m_positions.Remove(widget);
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x00123FA8 File Offset: 0x001221A8
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			Vector2 desiredSize = Vector2.Zero;
			if (this.Size.X >= 0f)
			{
				parentAvailableSize.X = MathUtils.Min(parentAvailableSize.X, this.Size.X);
			}
			if (this.Size.Y >= 0f)
			{
				parentAvailableSize.Y = MathUtils.Min(parentAvailableSize.Y, this.Size.Y);
			}
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					Vector2? widgetPosition = this.GetWidgetPosition(child);
					Vector2 v = (widgetPosition != null) ? widgetPosition.Value : Vector2.Zero;
					child.Measure(Vector2.Max(parentAvailableSize - v - 2f * child.Margin, Vector2.Zero));
					desiredSize = new Vector2
					{
						X = MathUtils.Max(desiredSize.X, v.X + child.ParentDesiredSize.X + 2f * child.Margin.X),
						Y = MathUtils.Max(desiredSize.Y, v.Y + child.ParentDesiredSize.Y + 2f * child.Margin.Y)
					};
				}
			}
			if (this.Size.X >= 0f)
			{
				desiredSize.X = this.Size.X;
			}
			if (this.Size.Y >= 0f)
			{
				desiredSize.Y = this.Size.Y;
			}
			base.DesiredSize = desiredSize;
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x00124180 File Offset: 0x00122380
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					Vector2? widgetPosition = this.GetWidgetPosition(child);
					if (widgetPosition != null)
					{
						Vector2 zero = Vector2.Zero;
						zero.X = ((!float.IsPositiveInfinity(child.ParentDesiredSize.X)) ? child.ParentDesiredSize.X : MathUtils.Max(base.ActualSize.X - widgetPosition.Value.X, 0f));
						zero.Y = ((!float.IsPositiveInfinity(child.ParentDesiredSize.Y)) ? child.ParentDesiredSize.Y : MathUtils.Max(base.ActualSize.Y - widgetPosition.Value.Y, 0f));
						child.Arrange(widgetPosition.Value, zero);
					}
					else
					{
						ContainerWidget.ArrangeChildWidgetInCell(Vector2.Zero, base.ActualSize, child);
					}
				}
			}
		}

		// Token: 0x0400165D RID: 5725
		public Dictionary<Widget, Vector2> m_positions = new Dictionary<Widget, Vector2>();
	}
}
