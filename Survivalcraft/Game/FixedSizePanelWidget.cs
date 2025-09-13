using System;
using Engine;

namespace Game
{
	// Token: 0x020003D8 RID: 984
	public class FixedSizePanelWidget : ContainerWidget
	{
		// Token: 0x060020C9 RID: 8393 RVA: 0x001279E0 File Offset: 0x00125BE0
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			Vector2 zero = Vector2.Zero;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					child.Measure(Vector2.Max(parentAvailableSize - 2f * child.Margin, Vector2.Zero));
					if (child.ParentDesiredSize.X != float.PositiveInfinity)
					{
						zero.X = MathUtils.Max(zero.X, child.ParentDesiredSize.X + 2f * child.Margin.X);
					}
					if (child.ParentDesiredSize.Y != float.PositiveInfinity)
					{
						zero.Y = MathUtils.Max(zero.Y, child.ParentDesiredSize.Y + 2f * child.Margin.Y);
					}
				}
			}
			base.DesiredSize = zero;
		}

		// Token: 0x060020CA RID: 8394 RVA: 0x00127AF4 File Offset: 0x00125CF4
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				ContainerWidget.ArrangeChildWidgetInCell(Vector2.Zero, base.ActualSize, child);
			}
		}
	}
}
