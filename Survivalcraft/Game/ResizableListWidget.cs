using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020003F4 RID: 1012
	public class ResizableListWidget : ScrollPanelWidget
	{
		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06002246 RID: 8774 RVA: 0x001348EE File Offset: 0x00132AEE
		// (set) Token: 0x06002247 RID: 8775 RVA: 0x001348F6 File Offset: 0x00132AF6
		public Func<object, Widget> ItemWidgetFactory { get; set; }

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x001348FF File Offset: 0x00132AFF
		// (set) Token: 0x06002249 RID: 8777 RVA: 0x00134907 File Offset: 0x00132B07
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

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x0600224A RID: 8778 RVA: 0x00134920 File Offset: 0x00132B20
		// (set) Token: 0x0600224B RID: 8779 RVA: 0x00134928 File Offset: 0x00132B28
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

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x00134941 File Offset: 0x00132B41
		// (set) Token: 0x0600224D RID: 8781 RVA: 0x0013494C File Offset: 0x00132B4C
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

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x0600224E RID: 8782 RVA: 0x001349CB File Offset: 0x00132BCB
		// (set) Token: 0x0600224F RID: 8783 RVA: 0x001349F4 File Offset: 0x00132BF4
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

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06002250 RID: 8784 RVA: 0x00134A29 File Offset: 0x00132C29
		public ReadOnlyList<object> Items
		{
			get
			{
				return new ReadOnlyList<object>(this.m_items);
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x00134A36 File Offset: 0x00132C36
		// (set) Token: 0x06002252 RID: 8786 RVA: 0x00134A3E File Offset: 0x00132C3E
		public Color SelectionColor { get; set; }

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06002253 RID: 8787 RVA: 0x00134A48 File Offset: 0x00132C48
		// (remove) Token: 0x06002254 RID: 8788 RVA: 0x00134A80 File Offset: 0x00132C80
		public event Action<object> ItemClicked;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06002255 RID: 8789 RVA: 0x00134AB8 File Offset: 0x00132CB8
		// (remove) Token: 0x06002256 RID: 8790 RVA: 0x00134AF0 File Offset: 0x00132CF0
		public event Action SelectionChanged;

		// Token: 0x06002257 RID: 8791 RVA: 0x00134B28 File Offset: 0x00132D28
		public ResizableListWidget()
		{
			this.SelectionColor = Color.Gray;
			this.ItemWidgetFactory = ((object item) => new LabelWidget
			{
				Text = ((item != null) ? item.ToString() : string.Empty),
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center
			});
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x00134B9C File Offset: 0x00132D9C
		public void AddItem(object item)
		{
			this.m_items.Add(item);
			Widget w = this.ItemWidgetFactory(item);
			if (this.Direction == LayoutDirection.Horizontal)
			{
				w.Measure(new Vector2(0f, base.ActualSize.Y));
			}
			else
			{
				w.Measure(new Vector2(base.ActualSize.X, 0f));
			}
			float previous = (this.m_itemWidgetSize.Count == 0) ? 0f : this.m_itemWidgetSize[this.m_itemWidgetSize.Count - 1];
			this.m_itemWidgetSize.Add(previous + ((this.Direction == LayoutDirection.Horizontal) ? w.ParentDesiredSize.X : w.ParentDesiredSize.Y));
			this.m_widgetsDirty = true;
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x00134C64 File Offset: 0x00132E64
		public void RemoveItem(object item)
		{
			int num = this.m_items.IndexOf(item);
			if (num >= 0)
			{
				this.RemoveItemAt(num);
			}
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x00134C8C File Offset: 0x00132E8C
		public void RemoveItemAt(int index)
		{
			object item = this.m_items[index];
			this.m_items.RemoveAt(index);
			Widget w;
			if (this.m_widgetsByIndex.ContainsKey(index))
			{
				w = this.m_widgetsByIndex[index];
			}
			else
			{
				w = this.ItemWidgetFactory(item);
				w.Measure(Vector2.Zero);
			}
			this.m_itemWidgetSize.RemoveAt(index);
			for (int i = index; i < this.m_itemWidgetSize.Count; i++)
			{
				List<float> itemWidgetSize = this.m_itemWidgetSize;
				int index2 = i;
				itemWidgetSize[index2] -= ((this.Direction == LayoutDirection.Horizontal) ? w.DesiredSize.X : w.DesiredSize.Y);
			}
			this.m_widgetsByIndex.Clear();
			this.m_widgetsDirty = true;
			int? selectedIndex = this.SelectedIndex;
			if (index == selectedIndex.GetValueOrDefault() & selectedIndex != null)
			{
				this.SelectedIndex = null;
			}
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x00134D84 File Offset: 0x00132F84
		public void ClearItems()
		{
			this.m_items.Clear();
			this.m_itemWidgetSize.Clear();
			this.m_widgetsByIndex.Clear();
			this.m_widgetsDirty = true;
			this.SelectedIndex = null;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x00134DC8 File Offset: 0x00132FC8
		public override float CalculateScrollAreaLength()
		{
			if (this.m_itemWidgetSize.Count != 0)
			{
				return this.m_itemWidgetSize[this.m_itemWidgetSize.Count - 1];
			}
			return 0f;
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x00134DF5 File Offset: 0x00132FF5
		private float GetItemPosition(int num)
		{
			if (num != 0)
			{
				return this.m_itemWidgetSize[num - 1];
			}
			return 0f;
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x00134E0E File Offset: 0x0013300E
		private float GetItemSize(int num)
		{
			return this.m_itemWidgetSize[num] - ((num == 0) ? 0f : this.m_itemWidgetSize[num - 1]);
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x00134E38 File Offset: 0x00133038
		public void ScrollToPosition(int num)
		{
			if (num >= 0 && num < this.m_items.Count)
			{
				float num2 = this.GetItemPosition(num);
				float num3 = (this.Direction == LayoutDirection.Horizontal) ? base.ActualSize.X : base.ActualSize.Y;
				if (num2 < this.ScrollPosition)
				{
					this.ScrollPosition = num2;
					return;
				}
				float itemSize = this.GetItemSize(num);
				if (num2 > this.ScrollPosition + num3 - itemSize)
				{
					this.ScrollPosition = num2 - num3 + itemSize;
				}
			}
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x00134EB4 File Offset: 0x001330B4
		public void ScrollToItem(object item)
		{
			int num = this.m_items.IndexOf(item);
			this.ScrollToPosition(num);
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x00134ED8 File Offset: 0x001330D8
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			base.IsDrawRequired = true;
			foreach (Widget child in this.Children)
			{
				if (child.IsVisible)
				{
					if (this.Direction == LayoutDirection.Horizontal)
					{
						child.Measure(new Vector2(0f, MathUtils.Max(parentAvailableSize.Y - 2f * child.Margin.Y, 0f)));
					}
					else
					{
						child.Measure(new Vector2(MathUtils.Max(parentAvailableSize.X - 2f * child.Margin.X, 0f), 0f));
					}
				}
			}
			if (this.m_widgetsDirty)
			{
				this.m_widgetsDirty = false;
				this.m_itemWidgetSize.Clear();
				for (int i = 0; i < this.m_items.Count; i++)
				{
					Widget w;
					if (this.m_widgetsByIndex.ContainsKey(i))
					{
						w = this.m_widgetsByIndex[i];
					}
					else
					{
						w = this.ItemWidgetFactory(this.m_items[i]);
						w.Measure(Vector2.Zero);
					}
					if (this.Direction == LayoutDirection.Horizontal)
					{
						w.Measure(new Vector2(0f, base.ActualSize.Y));
					}
					else
					{
						w.Measure(new Vector2(base.ActualSize.X, 0f));
					}
					float previous = (this.m_itemWidgetSize.Count == 0) ? 0f : this.m_itemWidgetSize[this.m_itemWidgetSize.Count - 1];
					this.m_itemWidgetSize.Add(previous + ((this.Direction == LayoutDirection.Horizontal) ? w.ParentDesiredSize.X : w.ParentDesiredSize.Y));
				}
				this.CreateListWidgets((this.Direction == LayoutDirection.Horizontal) ? base.ActualSize.X : base.ActualSize.Y);
			}
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x001350E0 File Offset: 0x001332E0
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
				float itemSize = this.GetItemSize(num);
				float itemPos = this.GetItemPosition(num);
				if (this.Direction == LayoutDirection.Horizontal)
				{
					Vector2 vector = new Vector2(itemPos - this.ScrollPosition, 0f);
					ContainerWidget.ArrangeChildWidgetInCell(vector, vector + new Vector2(itemSize, base.ActualSize.Y), child);
				}
				else
				{
					Vector2 vector2 = new Vector2(0f, itemPos - this.ScrollPosition);
					ContainerWidget.ArrangeChildWidgetInCell(vector2, vector2 + new Vector2(base.ActualSize.X, itemSize), child);
				}
				num++;
			}
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x001351E8 File Offset: 0x001333E8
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
				if (this.SelectedIndex != null)
				{
					AudioManager.PlaySound("Audio/UI/ButtonClick", 1f, 0f, 0f);
				}
			}
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x0013533C File Offset: 0x0013353C
		public override void Draw(Widget.DrawContext dc)
		{
			if (this.SelectedIndex != null && this.SelectedIndex.Value >= this.m_firstVisibleIndex && this.SelectedIndex.Value <= this.m_lastVisibleIndex)
			{
				float itemSize = this.GetItemSize(this.SelectedIndex.Value);
				Vector2 vector = (this.Direction == LayoutDirection.Horizontal) ? new Vector2(this.GetItemPosition(this.SelectedIndex.Value) - this.ScrollPosition, 0f) : new Vector2(0f, this.GetItemPosition(this.SelectedIndex.Value) - this.ScrollPosition);
				FlatBatch2D flatBatch2D = dc.PrimitivesRenderer2D.FlatBatch(0, DepthStencilState.None, null, null);
				int count = flatBatch2D.TriangleVertices.Count;
				Vector2 v = (this.Direction == LayoutDirection.Horizontal) ? new Vector2(itemSize, base.ActualSize.Y) : new Vector2(base.ActualSize.X, itemSize);
				flatBatch2D.QueueQuad(vector, vector + v, 0f, this.SelectionColor * base.GlobalColorTransform);
				flatBatch2D.TransformTriangles(base.GlobalTransform, count, -1);
			}
			base.Draw(dc);
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x00135484 File Offset: 0x00133684
		public int PositionToItemIndexInternal(float value)
		{
			int low = 0;
			int high = this.m_itemWidgetSize.Count - 1;
			int middle = (low + high + 1) / 2;
			int location = -1;
			if (value < 0f || low >= this.m_itemWidgetSize.Count || high >= this.m_itemWidgetSize.Count)
			{
				return -1;
			}
			if (value < this.m_itemWidgetSize[low])
			{
				return 0;
			}
			if (value > this.m_itemWidgetSize[high])
			{
				return this.m_itemWidgetSize.Count;
			}
			do
			{
				if (value < ((middle == 0) ? 0f : this.m_itemWidgetSize[middle - 1]))
				{
					high = MathUtils.Max(middle - 1, 0);
				}
				else if (value > this.m_itemWidgetSize[middle])
				{
					low = middle;
				}
				else
				{
					location = middle;
				}
				middle = (low + high + 1) / 2;
			}
			while (low <= high && location == -1);
			return location;
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0013554C File Offset: 0x0013374C
		public int PositionToItemIndex(Vector2 position)
		{
			Vector2 vector = base.ScreenToWidget(position);
			if (this.Direction == LayoutDirection.Horizontal)
			{
				return this.PositionToItemIndexInternal(vector.X + this.ScrollPosition);
			}
			return this.PositionToItemIndexInternal(vector.Y + this.ScrollPosition);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x00135590 File Offset: 0x00133790
		public void CreateListWidgets(float size)
		{
			this.Children.Clear();
			if (this.m_items.Count <= 0)
			{
				return;
			}
			int x = this.PositionToItemIndexInternal(this.ScrollPosition);
			int x2 = this.PositionToItemIndexInternal(this.ScrollPosition + size);
			this.m_firstVisibleIndex = MathUtils.Max(x, 0);
			this.m_lastVisibleIndex = MathUtils.Min(x2, this.m_items.Count - 1);
			for (int i = this.m_firstVisibleIndex; i <= this.m_lastVisibleIndex; i++)
			{
				object obj = this.m_items[i];
				Widget value;
				if (!this.m_widgetsByIndex.TryGetValue(i, out value))
				{
					value = this.ItemWidgetFactory(obj);
					value.Tag = obj;
					this.m_widgetsByIndex.Add(i, value);
				}
				this.Children.Add(value);
			}
		}

		// Token: 0x040017C3 RID: 6083
		public List<object> m_items = new List<object>();

		// Token: 0x040017C4 RID: 6084
		private List<float> m_itemWidgetSize = new List<float>();

		// Token: 0x040017C5 RID: 6085
		public int? m_selectedItemIndex;

		// Token: 0x040017C6 RID: 6086
		public Dictionary<int, Widget> m_widgetsByIndex = new Dictionary<int, Widget>();

		// Token: 0x040017C7 RID: 6087
		public int m_firstVisibleIndex;

		// Token: 0x040017C8 RID: 6088
		public int m_lastVisibleIndex;

		// Token: 0x040017C9 RID: 6089
		public float m_itemSize;

		// Token: 0x040017CA RID: 6090
		public bool m_widgetsDirty;

		// Token: 0x040017CB RID: 6091
		public bool m_clickAllowed;

		// Token: 0x040017CC RID: 6092
		public Vector2 lastActualSize = new Vector2(-1f);
	}
}
