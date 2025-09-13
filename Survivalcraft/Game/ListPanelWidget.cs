using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003E6 RID: 998
	public class ListPanelWidget : ScrollPanelWidget
	{
		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x0012E927 File Offset: 0x0012CB27
		// (set) Token: 0x06002191 RID: 8593 RVA: 0x0012E92F File Offset: 0x0012CB2F
		public Func<object, Widget> ItemWidgetFactory { get; set; }

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06002192 RID: 8594 RVA: 0x0012E938 File Offset: 0x0012CB38
		// (set) Token: 0x06002193 RID: 8595 RVA: 0x0012E940 File Offset: 0x0012CB40
		public override LayoutDirection Direction
		{
			get
			{
				return base.Direction;
			}
			set
			{
				if (value != this.Direction)
				{
					base.Direction = value;
					this.m_widgetsDirty = true;
				}
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x0012E959 File Offset: 0x0012CB59
		// (set) Token: 0x06002195 RID: 8597 RVA: 0x0012E961 File Offset: 0x0012CB61
		public override float ScrollPosition
		{
			get
			{
				return base.ScrollPosition;
			}
			set
			{
				if (value != this.ScrollPosition)
				{
					base.ScrollPosition = value;
					this.m_widgetsDirty = true;
				}
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06002196 RID: 8598 RVA: 0x0012E97A File Offset: 0x0012CB7A
		// (set) Token: 0x06002197 RID: 8599 RVA: 0x0012E982 File Offset: 0x0012CB82
		public float ItemSize
		{
			get
			{
				return this.m_itemSize;
			}
			set
			{
				if (value != this.m_itemSize)
				{
					this.m_itemSize = value;
					this.m_widgetsDirty = true;
				}
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x0012E99B File Offset: 0x0012CB9B
		// (set) Token: 0x06002199 RID: 8601 RVA: 0x0012E9A4 File Offset: 0x0012CBA4
		public int? SelectedIndex
		{
			get
			{
				return this.m_selectedItemIndex;
			}
			set
			{
				if (value != null && (value.Value < 0 || value.Value >= this.m_items.Count))
				{
					value = null;
				}
				int? num = value;
				int? selectedItemIndex = this.m_selectedItemIndex;
				if (!(num.GetValueOrDefault() == selectedItemIndex.GetValueOrDefault() & num != null == (selectedItemIndex != null)))
				{
					this.m_selectedItemIndex = value;
					Action selectionChanged = this.SelectionChanged;
					if (selectionChanged == null)
					{
						return;
					}
					selectionChanged();
				}
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x0012EA23 File Offset: 0x0012CC23
		// (set) Token: 0x0600219B RID: 8603 RVA: 0x0012EA4C File Offset: 0x0012CC4C
		public object SelectedItem
		{
			get
			{
				if (this.m_selectedItemIndex == null)
				{
					return null;
				}
				return this.m_items[this.m_selectedItemIndex.Value];
			}
			set
			{
				int num = this.m_items.IndexOf(value);
				this.SelectedIndex = ((num >= 0) ? new int?(num) : null);
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0012EA81 File Offset: 0x0012CC81
		public ReadOnlyList<object> Items
		{
			get
			{
				return new ReadOnlyList<object>(this.m_items);
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x0012EA8E File Offset: 0x0012CC8E
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x0012EA96 File Offset: 0x0012CC96
		public Color SelectionColor { get; set; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x0012EA9F File Offset: 0x0012CC9F
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x0012EAA7 File Offset: 0x0012CCA7
		public virtual Action<object> ItemClicked { get; set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x0012EAB0 File Offset: 0x0012CCB0
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x0012EAB8 File Offset: 0x0012CCB8
		public virtual Action SelectionChanged { get; set; }

		// Token: 0x060021A3 RID: 8611 RVA: 0x0012EAC4 File Offset: 0x0012CCC4
		public ListPanelWidget()
		{
			this.SelectionColor = Color.Gray;
			this.ItemWidgetFactory = ((object item) => new LabelWidget
			{
				Text = ((item != null) ? item.ToString() : string.Empty),
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center
			});
			this.ItemSize = 48f;
		}

		// Token: 0x060021A4 RID: 8612 RVA: 0x0012EB3F File Offset: 0x0012CD3F
		public void AddItem(object item)
		{
			this.m_items.Add(item);
			this.m_widgetsDirty = true;
		}

		// Token: 0x060021A5 RID: 8613 RVA: 0x0012EB54 File Offset: 0x0012CD54
		public void RemoveItem(object item)
		{
			int num = this.m_items.IndexOf(item);
			if (num >= 0)
			{
				this.RemoveItemAt(num);
			}
		}

		// Token: 0x060021A6 RID: 8614 RVA: 0x0012EB7C File Offset: 0x0012CD7C
		public void RemoveItemAt(int index)
		{
			object obj = this.m_items[index];
			this.m_items.RemoveAt(index);
			this.m_widgetsByIndex.Clear();
			this.m_widgetsDirty = true;
			int? selectedIndex = this.SelectedIndex;
			if (index == selectedIndex.GetValueOrDefault() & selectedIndex != null)
			{
				this.SelectedIndex = null;
			}
		}

		// Token: 0x060021A7 RID: 8615 RVA: 0x0012EBE0 File Offset: 0x0012CDE0
		public void ClearItems()
		{
			if (this.m_items != null)
			{
				this.m_items.Clear();
			}
			if (this.m_widgetsByIndex != null)
			{
				this.m_widgetsByIndex.Clear();
			}
			this.m_widgetsDirty = true;
			this.SelectedIndex = null;
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x0012EC2C File Offset: 0x0012CE2C
		public override float CalculateScrollAreaLength()
		{
			return (float)this.Items.Count * this.ItemSize;
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x0012EC50 File Offset: 0x0012CE50
		public void ScrollToItem(object item)
		{
			int num = this.m_items.IndexOf(item);
			if (num >= 0)
			{
				float num2 = (float)num * this.ItemSize;
				float num3 = (this.Direction == LayoutDirection.Horizontal) ? base.ActualSize.X : base.ActualSize.Y;
				if (num2 < this.ScrollPosition)
				{
					this.ScrollPosition = num2;
					return;
				}
				if (num2 > this.ScrollPosition + num3 - this.ItemSize)
				{
					this.ScrollPosition = num2 - num3 + this.ItemSize;
				}
			}
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x0012ECCC File Offset: 0x0012CECC
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					if (this.Direction == LayoutDirection.Horizontal)
					{
						child.Measure(new Vector2(this.ItemSize, MathUtils.Max(parentAvailableSize.Y - 2f * child.Margin.Y, 0f)));
					}
					else
					{
						child.Measure(new Vector2(MathUtils.Max(parentAvailableSize.X - 2f * child.Margin.X, 0f), this.ItemSize));
					}
				}
			}
			if (this.m_widgetsDirty)
			{
				this.m_widgetsDirty = false;
				this.CreateListWidgets((this.Direction == LayoutDirection.Horizontal) ? base.ActualSize.X : base.ActualSize.Y);
			}
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x0012EDD4 File Offset: 0x0012CFD4
		public override void ArrangeOverride()
		{
			if (base.ActualSize != this.lastActualSize)
			{
				this.m_widgetsDirty = true;
			}
			this.lastActualSize = base.ActualSize;
			int num = this.m_firstVisibleIndex;
			foreach (Widget child in this.Children)
			{
				if (this.Direction == LayoutDirection.Horizontal)
				{
					Vector2 vector = new Vector2((float)num * this.ItemSize - this.ScrollPosition, 0f);
					ContainerWidget.ArrangeChildWidgetInCell(vector, vector + new Vector2(this.ItemSize, base.ActualSize.Y), child);
				}
				else
				{
					Vector2 vector2 = new Vector2(0f, (float)num * this.ItemSize - this.ScrollPosition);
					ContainerWidget.ArrangeChildWidgetInCell(vector2, vector2 + new Vector2(base.ActualSize.X, this.ItemSize), child);
				}
				num++;
			}
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x0012EEE4 File Offset: 0x0012D0E4
		public override void Update()
		{
			bool flag = this.ScrollSpeed != 0f;
			base.Update();
			if (base.Input.Tap != null && base.HitTestPanel(base.Input.Tap.Value))
			{
				this.m_clickAllowed = !flag;
			}
			if (base.Input.Click != null && this.m_clickAllowed && base.HitTestPanel(base.Input.Click.Value.Start) && base.HitTestPanel(base.Input.Click.Value.End))
			{
				int num = this.PositionToItemIndex(base.Input.Click.Value.End);
				if (this.ItemClicked != null && num >= 0 && num < this.m_items.Count)
				{
					this.ItemClicked(this.Items[num]);
				}
				this.SelectedIndex = new int?(num);
				if (this.SelectedIndex != null && this.PlayClickSound)
				{
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x0012F040 File Offset: 0x0012D240
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.SelectedIndex != null && this.SelectedIndex.Value >= this.m_firstVisibleIndex && this.SelectedIndex.Value <= this.m_lastVisibleIndex)
			{
				Vector2 vector = (this.Direction == LayoutDirection.Horizontal) ? new Vector2((float)this.SelectedIndex.Value * this.ItemSize - this.ScrollPosition, 0f) : new Vector2(0f, (float)this.SelectedIndex.Value * this.ItemSize - this.ScrollPosition);
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
				int count = flatBatch2D.TriangleVertices.Count;
				Vector2 v = (this.Direction == LayoutDirection.Horizontal) ? new Vector2(this.ItemSize, base.ActualSize.Y) : new Vector2(base.ActualSize.X, this.ItemSize);
				flatBatch2D.QueueQuad(vector, vector + v, 0f, this.SelectionColor * base.GlobalColorTransform);
				flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
			base.Draw(dc);
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x0012F180 File Offset: 0x0012D380
		public int PositionToItemIndex(Vector2 position)
		{
			Vector2 vector = base.ScreenToWidget(position);
			if (this.Direction == LayoutDirection.Horizontal)
			{
				return (int)((vector.X + this.ScrollPosition) / this.ItemSize);
			}
			return (int)((vector.Y + this.ScrollPosition) / this.ItemSize);
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x0012F1C8 File Offset: 0x0012D3C8
		public void CreateListWidgets(float size)
		{
			this.Children.Clear();
			if (this.m_items.Count <= 0)
			{
				return;
			}
			for (int i = 0; i < this.m_items.Count; i++)
			{
				object obj = this.m_items[i];
				Widget widget;
				if (!this.m_widgetsByIndex.TryGetValue(i, out widget))
				{
					widget = this.ItemWidgetFactory(obj);
					widget.Tag = obj;
					this.m_widgetsByIndex.Add(i, widget);
				}
			}
			int x = (int)MathUtils.Floor(this.ScrollPosition / this.ItemSize);
			int x2 = (int)MathUtils.Floor((this.ScrollPosition + size) / this.ItemSize);
			this.m_firstVisibleIndex = MathUtils.Max(x, 0);
			this.m_lastVisibleIndex = MathUtils.Min(x2, this.m_items.Count - 1);
			for (int j = this.m_firstVisibleIndex; j <= this.m_lastVisibleIndex; j++)
			{
				object obj2 = this.m_items[j];
				Widget value;
				if (!this.m_widgetsByIndex.TryGetValue(j, out value))
				{
					value = this.ItemWidgetFactory(obj2);
					value.Tag = obj2;
					this.m_widgetsByIndex.Add(j, value);
				}
				this.Children.Add(value);
			}
			for (int k = 0; k < Math.Min(this.m_items.Count, 30); k++)
			{
				if (!this.Children.Contains(this.m_widgetsByIndex[k]))
				{
					this.Children.Add(this.m_widgetsByIndex[k]);
				}
			}
		}

		// Token: 0x04001739 RID: 5945
		public List<object> m_items = new List<object>();

		// Token: 0x0400173A RID: 5946
		public int? m_selectedItemIndex;

		// Token: 0x0400173B RID: 5947
		public Dictionary<int, Widget> m_widgetsByIndex = new Dictionary<int, Widget>();

		// Token: 0x0400173C RID: 5948
		public int m_firstVisibleIndex;

		// Token: 0x0400173D RID: 5949
		public int m_lastVisibleIndex;

		// Token: 0x0400173E RID: 5950
		public bool PlayClickSound = true;

		// Token: 0x0400173F RID: 5951
		public float m_itemSize;

		// Token: 0x04001740 RID: 5952
		public bool m_widgetsDirty;

		// Token: 0x04001741 RID: 5953
		public bool m_clickAllowed;

		// Token: 0x04001742 RID: 5954
		public Vector2 lastActualSize = new Vector2(-1f);
	}
}
