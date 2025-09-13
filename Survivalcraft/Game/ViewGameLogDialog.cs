using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020003A3 RID: 931
	public class ViewGameLogDialog : Dialog
	{
		// Token: 0x06001EC4 RID: 7876 RVA: 0x0011890C File Offset: 0x00116B0C
		public ViewGameLogDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/ViewGameLogDialog", null);
			base.LoadContents(this, node);
			this.m_listPanel = this.Children.Find<ListPanelWidget>("ViewGameLogDialog.ListPanel", true);
			this.m_copyButton = this.Children.Find<ButtonWidget>("ViewGameLogDialog.CopyButton", true);
			this.m_filterButton = this.Children.Find<ButtonWidget>("ViewGameLogDialog.FilterButton", true);
			this.m_closeButton = this.Children.Find<ButtonWidget>("ViewGameLogDialog.CloseButton", true);
			ListPanelWidget listPanel = this.m_listPanel;
			listPanel.ItemClicked = (Action<object>)Delegate.Combine(listPanel.ItemClicked, new Action<object>(delegate(object item)
			{
				if (this.m_listPanel.SelectedItem == item)
				{
					DialogsManager.ShowDialog(base.ParentWidget, new MessageDialog("Log Item", item.ToString(), "OK", null, null));
				}
			}));
			this.PopulateList();
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x001189BC File Offset: 0x00116BBC
		public override void Update()
		{
			if (this.m_copyButton.IsClicked)
			{
				ClipboardManager.ClipboardString = GameLogSink.GetRecentLog(131072);
			}
			if (this.m_filterButton.IsClicked)
			{
				if (this.m_filter < LogType.Warning)
				{
					this.m_filter = LogType.Warning;
				}
				else
				{
					this.m_filter = ((this.m_filter < LogType.Error) ? LogType.Error : LogType.Debug);
				}
				this.PopulateList();
			}
			if (base.Input.Cancel || this.m_closeButton.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
			if (this.m_filter == LogType.Debug)
			{
				this.m_filterButton.Text = "All";
				return;
			}
			if (this.m_filter == LogType.Warning)
			{
				this.m_filterButton.Text = "Warnings";
				return;
			}
			if (this.m_filter == LogType.Error)
			{
				this.m_filterButton.Text = "Errors";
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00118A8C File Offset: 0x00116C8C
		public void PopulateList()
		{
			this.m_listPanel.ItemWidgetFactory = delegate(object item)
			{
				string text = (item != null) ? item.ToString() : string.Empty;
				Color color = Color.Gray;
				if (text.Contains("ERROR:"))
				{
					color = Color.Red;
				}
				else if (text.Contains("WARNING:"))
				{
					color = Color.DarkYellow;
				}
				else if (text.Contains("INFO:"))
				{
					color = Color.LightGray;
				}
				return new LabelWidget
				{
					Text = text,
					Font = BitmapFont.DebugFont,
					HorizontalAlignment = WidgetAlignment.Near,
					VerticalAlignment = WidgetAlignment.Center,
					Color = color
				};
			};
			List<string> recentLogLines = GameLogSink.GetRecentLogLines(131072);
			this.m_listPanel.ClearItems();
			if (recentLogLines.Count > 1000)
			{
				recentLogLines.RemoveRange(0, recentLogLines.Count - 1000);
			}
			foreach (string item2 in recentLogLines)
			{
				if (this.m_filter == LogType.Warning)
				{
					if (!item2.Contains("WARNING:") && !item2.Contains("ERROR:"))
					{
						continue;
					}
				}
				else if (this.m_filter == LogType.Error && !item2.Contains("ERROR:"))
				{
					continue;
				}
				this.m_listPanel.AddItem(item2);
			}
			this.m_listPanel.ScrollPosition = (float)this.m_listPanel.Items.Count * this.m_listPanel.ItemSize;
		}

		// Token: 0x04001569 RID: 5481
		public ListPanelWidget m_listPanel;

		// Token: 0x0400156A RID: 5482
		public ButtonWidget m_copyButton;

		// Token: 0x0400156B RID: 5483
		public ButtonWidget m_filterButton;

		// Token: 0x0400156C RID: 5484
		public ButtonWidget m_closeButton;

		// Token: 0x0400156D RID: 5485
		public LogType m_filter;
	}
}
