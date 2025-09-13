using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020003E0 RID: 992
	public class GridPanelWidget : ContainerWidget
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x0600211F RID: 8479 RVA: 0x0012BF21 File Offset: 0x0012A121
		// (set) Token: 0x06002120 RID: 8480 RVA: 0x0012BF30 File Offset: 0x0012A130
		public int ColumnsCount
		{
			get
			{
				return this.m_columns.Count;
			}
			set
			{
				this.m_columns = new List<GridPanelWidget.Column>(this.m_columns.GetRange(0, MathUtils.Min(this.m_columns.Count, value)));
				while (this.m_columns.Count < value)
				{
					this.m_columns.Add(new GridPanelWidget.Column());
				}
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06002121 RID: 8481 RVA: 0x0012BF85 File Offset: 0x0012A185
		// (set) Token: 0x06002122 RID: 8482 RVA: 0x0012BF94 File Offset: 0x0012A194
		public int RowsCount
		{
			get
			{
				return this.m_rows.Count;
			}
			set
			{
				this.m_rows = new List<GridPanelWidget.Row>(this.m_rows.GetRange(0, MathUtils.Min(this.m_rows.Count, value)));
				while (this.m_rows.Count < value)
				{
					this.m_rows.Add(new GridPanelWidget.Row());
				}
			}
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0012BFE9 File Offset: 0x0012A1E9
		public GridPanelWidget()
		{
			this.ColumnsCount = 1;
			this.RowsCount = 1;
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0012C020 File Offset: 0x0012A220
		public Point2 GetWidgetCell(Widget widget)
		{
			Point2 value;
			this.m_cells.TryGetValue(widget, out value);
			return value;
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x0012C03D File Offset: 0x0012A23D
		public void SetWidgetCell(Widget widget, Point2 cell)
		{
			this.m_cells[widget] = cell;
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x0012C04C File Offset: 0x0012A24C
		public static void SetCell(Widget widget, Point2 cell)
		{
			GridPanelWidget gridPanelWidget = widget.ParentWidget as GridPanelWidget;
			if (gridPanelWidget == null)
			{
				return;
			}
			gridPanelWidget.SetWidgetCell(widget, cell);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x0012C065 File Offset: 0x0012A265
		public override void WidgetRemoved(Widget widget)
		{
			this.m_cells.Remove(widget);
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0012C074 File Offset: 0x0012A274
		public override void MeasureOverride(Vector2 parentAvailableSize)
		{
			foreach (GridPanelWidget.Column column2 in this.m_columns)
			{
				column2.ActualWidth = 0f;
			}
			foreach (GridPanelWidget.Row row2 in this.m_rows)
			{
				row2.ActualHeight = 0f;
			}
			foreach (Widget child in this.Children)
			{
				child.Measure(Vector2.Max(parentAvailableSize - 2f * child.Margin, Vector2.Zero));
				Point2 widgetCell = this.GetWidgetCell(child);
				if (this.IsCellValid(widgetCell))
				{
					GridPanelWidget.Column column3 = this.m_columns[widgetCell.X];
					column3.ActualWidth = MathUtils.Max(column3.ActualWidth, child.ParentDesiredSize.X + 2f * child.Margin.X);
					GridPanelWidget.Row row3 = this.m_rows[widgetCell.Y];
					row3.ActualHeight = MathUtils.Max(row3.ActualHeight, child.ParentDesiredSize.Y + 2f * child.Margin.Y);
				}
			}
			Vector2 zero = Vector2.Zero;
			foreach (GridPanelWidget.Column column4 in this.m_columns)
			{
				column4.Position = zero.X;
				zero.X += column4.ActualWidth;
			}
			foreach (GridPanelWidget.Row row4 in this.m_rows)
			{
				row4.Position = zero.Y;
				zero.Y += row4.ActualHeight;
			}
			base.DesiredSize = zero;
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x0012C2E8 File Offset: 0x0012A4E8
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				Point2 widgetCell = this.GetWidgetCell(child);
				if (this.IsCellValid(widgetCell))
				{
					GridPanelWidget.Column column = this.m_columns[widgetCell.X];
					GridPanelWidget.Row row = this.m_rows[widgetCell.Y];
					ContainerWidget.ArrangeChildWidgetInCell(new Vector2(column.Position, row.Position), new Vector2(column.Position + column.ActualWidth, row.Position + row.ActualHeight), child);
				}
				else
				{
					ContainerWidget.ArrangeChildWidgetInCell(Vector2.Zero, base.ActualSize, child);
				}
			}
		}

		// Token: 0x0600212A RID: 8490 RVA: 0x0012C3BC File Offset: 0x0012A5BC
		public bool IsCellValid(Point2 cell)
		{
			return cell.X >= 0 && cell.X < this.m_columns.Count && cell.Y >= 0 && cell.Y < this.m_rows.Count;
		}

		// Token: 0x04001700 RID: 5888
		public List<GridPanelWidget.Column> m_columns = new List<GridPanelWidget.Column>();

		// Token: 0x04001701 RID: 5889
		public List<GridPanelWidget.Row> m_rows = new List<GridPanelWidget.Row>();

		// Token: 0x04001702 RID: 5890
		public Dictionary<Widget, Point2> m_cells = new Dictionary<Widget, Point2>();

		// Token: 0x0200071F RID: 1823
		public class Column
		{
			// Token: 0x040023D8 RID: 9176
			public float Position;

			// Token: 0x040023D9 RID: 9177
			public float ActualWidth;
		}

		// Token: 0x02000720 RID: 1824
		public class Row
		{
			// Token: 0x040023DA RID: 9178
			public float Position;

			// Token: 0x040023DB RID: 9179
			public float ActualHeight;
		}
	}
}
