using System;
using Engine;

namespace Game
{
	// Token: 0x020003FE RID: 1022
	public class UniformSpacingPanelWidget : ContainerWidget
	{
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060022F8 RID: 8952 RVA: 0x0013864B File Offset: 0x0013684B
		// (set) Token: 0x060022F9 RID: 8953 RVA: 0x00138653 File Offset: 0x00136853
		public LayoutDirection Direction
		{
			get
			{
				return this.m_direction;
			}
			set
			{
				this.m_direction = value;
			}
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x0013865C File Offset: 0x0013685C
		public override void ArrangeOverride()
		{
			Vector2 zero = Vector2.Zero;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					if (this.m_direction == LayoutDirection.Horizontal)
					{
						float num = (this.m_count > 0) ? (base.ActualSize.X / (float)this.m_count) : 0f;
						ContainerWidget.ArrangeChildWidgetInCell(zero, new Vector2(zero.X + num, zero.Y + base.ActualSize.Y), child);
						zero.X += num;
					}
					else
					{
						float num2 = (this.m_count > 0) ? (base.ActualSize.Y / (float)this.m_count) : 0f;
						ContainerWidget.ArrangeChildWidgetInCell(zero, new Vector2(zero.X + base.ActualSize.X, zero.Y + num2), child);
						zero.Y += num2;
					}
				}
			}
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x00138778 File Offset: 0x00136978
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			this.m_count = 0;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					this.m_count++;
				}
			}
			parentAvailableSize = ((this.m_direction != LayoutDirection.Horizontal) ? Vector2.Min(parentAvailableSize, new Vector2(parentAvailableSize.X, parentAvailableSize.Y / (float)this.m_count)) : Vector2.Min(parentAvailableSize, new Vector2(parentAvailableSize.X / (float)this.m_count, parentAvailableSize.Y)));
			float num = 0f;
			foreach (Widget child2 in this.Children)
			{
				if (child2.IsVisible)
				{
					child2.Measure(Vector2.Max(parentAvailableSize - 2f * child2.Margin, Vector2.Zero));
					num = ((this.m_direction != LayoutDirection.Horizontal) ? MathUtils.Max(num, child2.ParentDesiredSize.X + 2f * child2.Margin.X) : MathUtils.Max(num, child2.ParentDesiredSize.Y + 2f * child2.Margin.Y));
				}
			}
			base.DesiredSize = ((this.m_direction == LayoutDirection.Horizontal) ? new Vector2(float.PositiveInfinity, num) : new Vector2(num, float.PositiveInfinity));
		}

		// Token: 0x04001823 RID: 6179
		public LayoutDirection m_direction;

		// Token: 0x04001824 RID: 6180
		public int m_count;
	}
}
