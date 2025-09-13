using System;
using System.Collections;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x020002FB RID: 763
	public class ListSelectionDialog : Dialog
	{
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x000F0112 File Offset: 0x000EE312
		// (set) Token: 0x060019DE RID: 6622 RVA: 0x000F011F File Offset: 0x000EE31F
		public Vector2 ContentSize
		{
			get
			{
				return this.m_contentWidget.Size;
			}
			set
			{
				this.m_contentWidget.Size = value;
			}
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000F0130 File Offset: 0x000EE330
		public ListSelectionDialog(string title, IEnumerable items, float itemSize, Func<object, Widget> itemWidgetFactory, Action<object> selectionHandler)
		{
			this.m_selectionHandler = selectionHandler;
			XElement node = ContentManager.Get<XElement>("Dialogs/ListSelectionDialog", null);
			base.LoadContents(this, node);
			this.m_titleLabelWidget = this.Children.Find<LabelWidget>("ListSelectionDialog.Title", true);
			this.m_listWidget = this.Children.Find<ListPanelWidget>("ListSelectionDialog.List", true);
			this.m_contentWidget = this.Children.Find<CanvasWidget>("ListSelectionDialog.Content", true);
			this.m_titleLabelWidget.Text = title;
			this.m_titleLabelWidget.IsVisible = !string.IsNullOrEmpty(title);
			this.m_listWidget.ItemSize = itemSize;
			if (itemWidgetFactory != null)
			{
				this.m_listWidget.ItemWidgetFactory = itemWidgetFactory;
			}
			foreach (object item in items)
			{
				this.m_listWidget.AddItem(item);
			}
			for (int num = this.m_listWidget.Items.Count; num >= 0; num--)
			{
				float num2 = MathUtils.Min((float)num + 0.5f, (float)this.m_listWidget.Items.Count);
				if (num2 * itemSize <= this.m_contentWidget.Size.Y)
				{
					this.m_contentWidget.Size = new Vector2(this.m_contentWidget.Size.X, num2 * itemSize);
					return;
				}
			}
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x000F02A8 File Offset: 0x000EE4A8
		public ListSelectionDialog(string title, IEnumerable items, float itemSize, Func<object, string> itemToStringConverter, Action<object> selectionHandler) : this(title, items, itemSize, (object item) => new LabelWidget
		{
			Text = itemToStringConverter(item),
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center
		}, selectionHandler)
		{
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x000F02DC File Offset: 0x000EE4DC
		public override void Update()
		{
			if (base.Input.Back || base.Input.Cancel)
			{
				this.m_dismissTime = new double?(0.0);
			}
			else if (base.Input.Tap != null && !this.m_listWidget.HitTest(base.Input.Tap.Value))
			{
				this.m_dismissTime = new double?(0.0);
			}
			else if (this.m_dismissTime == null && this.m_listWidget.SelectedItem != null)
			{
				this.m_dismissTime = new double?(Time.FrameStartTime + 0.05000000074505806);
			}
			if (this.m_dismissTime != null && Time.FrameStartTime >= this.m_dismissTime.Value)
			{
				this.Dismiss(this.m_listWidget.SelectedItem);
			}
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x000F03C8 File Offset: 0x000EE5C8
		public void Dismiss(object result)
		{
			if (!this.m_isDismissed)
			{
				this.m_isDismissed = true;
				DialogsManager.HideDialog(this);
				if (this.m_selectionHandler != null && result != null)
				{
					this.m_selectionHandler(result);
				}
			}
		}

		// Token: 0x0400117C RID: 4476
		public Action<object> m_selectionHandler;

		// Token: 0x0400117D RID: 4477
		public LabelWidget m_titleLabelWidget;

		// Token: 0x0400117E RID: 4478
		public ListPanelWidget m_listWidget;

		// Token: 0x0400117F RID: 4479
		public CanvasWidget m_contentWidget;

		// Token: 0x04001180 RID: 4480
		public double? m_dismissTime;

		// Token: 0x04001181 RID: 4481
		public bool m_isDismissed;
	}
}
