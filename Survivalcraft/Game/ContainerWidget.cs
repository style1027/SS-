using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020003CE RID: 974
	public abstract class ContainerWidget : Widget
	{
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600207E RID: 8318 RVA: 0x00125020 File Offset: 0x00123220
		public IEnumerable<Widget> AllChildren
		{
			get
			{
				ContainerWidget.<get_AllChildren>d__2 <get_AllChildren>d__ = new ContainerWidget.<get_AllChildren>d__2(-2);
				<get_AllChildren>d__.<>4__this = this;
				return <get_AllChildren>d__;
			}
		}

		// Token: 0x0600207F RID: 8319 RVA: 0x0012503D File Offset: 0x0012323D
		public ContainerWidget()
		{
			this.Children = new WidgetsList(this);
		}

		// Token: 0x06002080 RID: 8320 RVA: 0x00125054 File Offset: 0x00123254
		public override void UpdateCeases()
		{
			foreach (Widget child in this.Children)
			{
				child.UpdateCeases();
			}
		}

		// Token: 0x06002081 RID: 8321 RVA: 0x001250A8 File Offset: 0x001232A8
		public void AddChildren(Widget widget)
		{
			if (this.Children.IndexOf(widget) < 0)
			{
				this.Children.Add(widget);
			}
		}

		// Token: 0x06002082 RID: 8322 RVA: 0x001250C5 File Offset: 0x001232C5
		public void RemoveChildren(Widget widget)
		{
			if (this.Children.IndexOf(widget) >= 0)
			{
				this.Children.Remove(widget);
			}
		}

		// Token: 0x06002083 RID: 8323 RVA: 0x001250E2 File Offset: 0x001232E2
		public void ClearChildren()
		{
			this.Children.Clear();
		}

		// Token: 0x06002084 RID: 8324 RVA: 0x001250EF File Offset: 0x001232EF
		public virtual void WidgetAdded(Widget widget)
		{
		}

		// Token: 0x06002085 RID: 8325 RVA: 0x001250F1 File Offset: 0x001232F1
		public virtual void WidgetRemoved(Widget widget)
		{
		}

		// Token: 0x06002086 RID: 8326 RVA: 0x001250F4 File Offset: 0x001232F4
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			foreach (Widget child in this.Children)
			{
				child.Measure(Vector2.Max(parentAvailableSize - 2f * child.Margin, Vector2.Zero));
			}
		}

		// Token: 0x06002087 RID: 8327 RVA: 0x00125168 File Offset: 0x00123368
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				ContainerWidget.ArrangeChildWidgetInCell(Vector2.Zero, base.ActualSize, child);
			}
		}

		// Token: 0x06002088 RID: 8328 RVA: 0x001251C8 File Offset: 0x001233C8
		public static void ArrangeChildWidgetInCell(Vector2 c1, Vector2 c2, Widget widget)
		{
			Vector2 zero = Vector2.Zero;
			Vector2 zero2 = Vector2.Zero;
			Vector2 vector = c2 - c1;
			Vector2 margin = widget.Margin;
			Vector2 parentDesiredSize = widget.ParentDesiredSize;
			if (float.IsPositiveInfinity(parentDesiredSize.X) || parentDesiredSize.X > vector.X - 2f * margin.X)
			{
				parentDesiredSize.X = MathUtils.Max(vector.X - 2f * margin.X, 0f);
			}
			if (float.IsPositiveInfinity(parentDesiredSize.Y) || parentDesiredSize.Y > vector.Y - 2f * margin.Y)
			{
				parentDesiredSize.Y = MathUtils.Max(vector.Y - 2f * margin.Y, 0f);
			}
			if (widget.HorizontalAlignment == WidgetAlignment.Near)
			{
				zero.X = c1.X + margin.X;
				zero2.X = parentDesiredSize.X;
			}
			else if (widget.HorizontalAlignment == WidgetAlignment.Center)
			{
				zero.X = c1.X + (vector.X - parentDesiredSize.X) / 2f;
				zero2.X = parentDesiredSize.X;
			}
			else if (widget.HorizontalAlignment == WidgetAlignment.Far)
			{
				zero.X = c2.X - parentDesiredSize.X - margin.X;
				zero2.X = parentDesiredSize.X;
			}
			else if (widget.HorizontalAlignment == WidgetAlignment.Stretch)
			{
				zero.X = c1.X + margin.X;
				zero2.X = MathUtils.Max(vector.X - 2f * margin.X, 0f);
			}
			if (widget.VerticalAlignment == WidgetAlignment.Near)
			{
				zero.Y = c1.Y + margin.Y;
				zero2.Y = parentDesiredSize.Y;
			}
			else if (widget.VerticalAlignment == WidgetAlignment.Center)
			{
				zero.Y = c1.Y + (vector.Y - parentDesiredSize.Y) / 2f;
				zero2.Y = parentDesiredSize.Y;
			}
			else if (widget.VerticalAlignment == WidgetAlignment.Far)
			{
				zero.Y = c2.Y - parentDesiredSize.Y - margin.Y;
				zero2.Y = parentDesiredSize.Y;
			}
			else if (widget.VerticalAlignment == WidgetAlignment.Stretch)
			{
				zero.Y = c1.Y + margin.Y;
				zero2.Y = MathUtils.Max(vector.Y - 2f * margin.Y, 0f);
			}
			widget.Arrange(zero, zero2);
		}

		// Token: 0x06002089 RID: 8329 RVA: 0x0012545C File Offset: 0x0012365C
		public override void Dispose()
		{
			foreach (Widget child in this.Children)
			{
				child.Dispose();
			}
		}

		// Token: 0x04001685 RID: 5765
		public readonly WidgetsList Children;
	}
}
