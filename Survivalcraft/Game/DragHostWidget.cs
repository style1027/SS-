using System;
using Engine;

namespace Game
{
	// Token: 0x020003D5 RID: 981
	public class DragHostWidget : ContainerWidget
	{
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x001268DF File Offset: 0x00124ADF
		public bool IsDragInProgress
		{
			get
			{
				return this.m_dragWidget != null;
			}
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x001268EA File Offset: 0x00124AEA
		public DragHostWidget()
		{
			this.IsHitTestVisible = false;
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x001268F9 File Offset: 0x00124AF9
		public void BeginDrag(Widget dragWidget, object dragData, Action dragEndedHandler)
		{
			if (this.m_dragWidget == null)
			{
				this.m_dragWidget = dragWidget;
				this.m_dragData = dragData;
				this.m_dragEndedHandler = dragEndedHandler;
				this.Children.Add(this.m_dragWidget);
				this.UpdateDragPosition();
			}
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x00126930 File Offset: 0x00124B30
		public void EndDrag()
		{
			if (this.m_dragWidget != null)
			{
				this.Children.Remove(this.m_dragWidget);
				this.m_dragWidget = null;
				this.m_dragData = null;
				if (this.m_dragEndedHandler != null)
				{
					this.m_dragEndedHandler();
					this.m_dragEndedHandler = null;
				}
			}
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x00126980 File Offset: 0x00124B80
		public override void Update()
		{
			if (this.m_dragWidget != null)
			{
				this.UpdateDragPosition();
				IDragTargetWidget dragTargetWidget = base.HitTestGlobal(this.m_dragPosition, (Widget w) => w is IDragTargetWidget) as IDragTargetWidget;
				if (this.LastDragHitWidget != dragTargetWidget)
				{
					IDragTargetWidget lastDragHitWidget = this.LastDragHitWidget;
					if (lastDragHitWidget != null)
					{
						lastDragHitWidget.DragOut(this.m_dragWidget, this.m_dragData);
					}
					this.LastDragHitWidget = dragTargetWidget;
					if (dragTargetWidget != null)
					{
						dragTargetWidget.DragIn(this.m_dragWidget, this.m_dragData);
					}
				}
				if (base.Input.Drag != null)
				{
					if (dragTargetWidget != null)
					{
						dragTargetWidget.DragOver(this.m_dragWidget, this.m_dragData);
						return;
					}
				}
				else
				{
					try
					{
						if (dragTargetWidget != null)
						{
							dragTargetWidget.DragDrop(this.m_dragWidget, this.m_dragData);
						}
					}
					finally
					{
						this.EndDrag();
					}
				}
			}
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x00126A70 File Offset: 0x00124C70
		public override void ArrangeOverride()
		{
			foreach (Widget child in this.Children)
			{
				Vector2 parentDesiredSize = child.ParentDesiredSize;
				parentDesiredSize.X = MathUtils.Min(parentDesiredSize.X, base.ActualSize.X);
				parentDesiredSize.Y = MathUtils.Min(parentDesiredSize.Y, base.ActualSize.Y);
				child.Arrange(base.ScreenToWidget(this.m_dragPosition) - 0.5f * parentDesiredSize, parentDesiredSize);
			}
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x00126B20 File Offset: 0x00124D20
		public void UpdateDragPosition()
		{
			if (base.Input.Drag != null)
			{
				this.m_dragPosition = base.Input.Drag.Value;
				this.m_dragPosition.X = MathUtils.Clamp(this.m_dragPosition.X, base.GlobalBounds.Min.X, base.GlobalBounds.Max.X - 1f);
				this.m_dragPosition.Y = MathUtils.Clamp(this.m_dragPosition.Y, base.GlobalBounds.Min.Y, base.GlobalBounds.Max.Y - 1f);
			}
		}

		// Token: 0x040016B4 RID: 5812
		public Widget m_dragWidget;

		// Token: 0x040016B5 RID: 5813
		public object m_dragData;

		// Token: 0x040016B6 RID: 5814
		public Action m_dragEndedHandler;

		// Token: 0x040016B7 RID: 5815
		public Vector2 m_dragPosition;

		// Token: 0x040016B8 RID: 5816
		private IDragTargetWidget LastDragHitWidget;
	}
}
