using System;
using Engine;

namespace Game
{
	// Token: 0x020003F9 RID: 1017
	public class StackPanelWidget : ContainerWidget
	{
		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x0600229E RID: 8862 RVA: 0x001369C4 File Offset: 0x00134BC4
		// (set) Token: 0x0600229F RID: 8863 RVA: 0x001369CC File Offset: 0x00134BCC
		public LayoutDirection Direction { get; set; }

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060022A0 RID: 8864 RVA: 0x001369D5 File Offset: 0x00134BD5
		// (set) Token: 0x060022A1 RID: 8865 RVA: 0x001369DD File Offset: 0x00134BDD
		public bool IsInverted { get; set; }

		// Token: 0x060022A2 RID: 8866 RVA: 0x001369E8 File Offset: 0x00134BE8
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			this.m_fixedSize = 0f;
			this.m_fillCount = 0;
			float num = 0f;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					child.Measure(Vector2.Max(parentAvailableSize - 2f * child.Margin, Vector2.Zero));
					if (this.Direction == LayoutDirection.Horizontal)
					{
						if (child.ParentDesiredSize.X != float.PositiveInfinity)
						{
							this.m_fixedSize += child.ParentDesiredSize.X + 2f * child.Margin.X;
							parentAvailableSize.X = MathUtils.Max(parentAvailableSize.X - (child.ParentDesiredSize.X + 2f * child.Margin.X), 0f);
						}
						else
						{
							this.m_fillCount++;
						}
						num = MathUtils.Max(num, child.ParentDesiredSize.Y + 2f * child.Margin.Y);
					}
					else
					{
						if (child.ParentDesiredSize.Y != float.PositiveInfinity)
						{
							this.m_fixedSize += child.ParentDesiredSize.Y + 2f * child.Margin.Y;
							parentAvailableSize.Y = MathUtils.Max(parentAvailableSize.Y - (child.ParentDesiredSize.Y + 2f * child.Margin.Y), 0f);
						}
						else
						{
							this.m_fillCount++;
						}
						num = MathUtils.Max(num, child.ParentDesiredSize.X + 2f * child.Margin.X);
					}
				}
			}
			if (this.Direction == LayoutDirection.Horizontal)
			{
				base.DesiredSize = ((this.m_fillCount == 0) ? new Vector2(this.m_fixedSize, num) : new Vector2(float.PositiveInfinity, num));
				return;
			}
			base.DesiredSize = ((this.m_fillCount == 0) ? new Vector2(num, this.m_fixedSize) : new Vector2(num, float.PositiveInfinity));
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x00136C40 File Offset: 0x00134E40
		public override void ArrangeOverride()
		{
			float num = 0f;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					if (this.Direction == LayoutDirection.Horizontal)
					{
						float num2 = (child.ParentDesiredSize.X == float.PositiveInfinity) ? ((this.m_fillCount > 0) ? (MathUtils.Max(base.ActualSize.X - this.m_fixedSize, 0f) / (float)this.m_fillCount) : 0f) : (child.ParentDesiredSize.X + 2f * child.Margin.X);
						Vector2 c;
						Vector2 c2;
						if (!this.IsInverted)
						{
							c = new Vector2(num, 0f);
							c2 = new Vector2(num + num2, base.ActualSize.Y);
						}
						else
						{
							c = new Vector2(base.ActualSize.X - (num + num2), 0f);
							c2 = new Vector2(base.ActualSize.X - num, base.ActualSize.Y);
						}
						ContainerWidget.ArrangeChildWidgetInCell(c, c2, child);
						num += num2;
					}
					else
					{
						float num3 = (child.ParentDesiredSize.Y == float.PositiveInfinity) ? ((this.m_fillCount > 0) ? (MathUtils.Max(base.ActualSize.Y - this.m_fixedSize, 0f) / (float)this.m_fillCount) : 0f) : (child.ParentDesiredSize.Y + 2f * child.Margin.Y);
						Vector2 c3;
						Vector2 c4;
						if (!this.IsInverted)
						{
							c3 = new Vector2(0f, num);
							c4 = new Vector2(base.ActualSize.X, num + num3);
						}
						else
						{
							c3 = new Vector2(0f, base.ActualSize.Y - (num + num3));
							c4 = new Vector2(base.ActualSize.X, base.ActualSize.Y - num);
						}
						ContainerWidget.ArrangeChildWidgetInCell(c3, c4, child);
						num += num3;
					}
				}
			}
		}

		// Token: 0x040017EF RID: 6127
		public float m_fixedSize;

		// Token: 0x040017F0 RID: 6128
		public int m_fillCount;
	}
}
