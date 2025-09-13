using System;
using Engine;

namespace Game
{
	// Token: 0x020003BE RID: 958
	public class AddServerDialog : Dialog
	{
		// Token: 0x06001FAB RID: 8107 RVA: 0x00121AAC File Offset: 0x0011FCAC
		public AddServerDialog(Action<string, string> succd)
		{
			this.succ = succd;
			this.canvasWidget.Size = new Vector2(600f, 240f);
			this.autoCanvas.Size = new Vector2(this.canvasWidget.Size.X, 60f);
			this.canvasWidget.Children.Add(this.rectangleWidget);
			this.canvasWidget.Children.Add(this.panelWidget);
			this.Children.Add(this.canvasWidget);
			this.autoCanvas.Children.Add(this.add);
			this.autoCanvas.Children.Add(this.cancel);
			this.panelWidget.Children.Add(this.EditText(new Vector2(550f, 60f), "服务器名称:", "name", new Vector2(0f, 10f)));
			this.panelWidget.Children.Add(this.EditText(new Vector2(550f, 60f), "服务器IP:", "ip", new Vector2(0f, 10f)));
			this.panelWidget.Children.Add(this.autoCanvas);
			this.name1 = this.Children.Find<TextBoxWidget>("name", true);
			this.ip1 = this.Children.Find<TextBoxWidget>("ip", true);
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00121D3C File Offset: 0x0011FF3C
		public Widget EditText(Vector2 size, string title, string name, Vector2 margin)
		{
			CanvasWidget canvasWidget = new CanvasWidget
			{
				Size = size,
				HorizontalAlignment = WidgetAlignment.Center,
				Margin = margin
			};
			CanvasWidget canvasWidget2 = new CanvasWidget
			{
				Size = size - new Vector2(160f, 0f),
				HorizontalAlignment = WidgetAlignment.Far
			};
			RectangleWidget rectangle = new RectangleWidget
			{
				OutlineColor = Color.White
			};
			LabelWidget label = new LabelWidget
			{
				Text = title
			};
			TextBoxWidget textBoxWidget = new TextBoxWidget
			{
				Name = name,
				Size = size,
				HorizontalAlignment = WidgetAlignment.Center,
				Margin = new Vector2(3f, 0f)
			};
			canvasWidget2.Children.Add(rectangle);
			canvasWidget2.Children.Add(textBoxWidget);
			canvasWidget.Children.Add(label);
			canvasWidget.Children.Add(canvasWidget2);
			return canvasWidget;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x00121E10 File Offset: 0x00120010
		public override void Update()
		{
			if (this.cancel.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
			if (this.add.IsClicked)
			{
				if (string.IsNullOrEmpty(this.ip1.Text) || string.IsNullOrEmpty(this.name1.Text))
				{
					DialogsManager.HideAllDialogs();
					DialogsManager.Alert("请输入IP或名称", null);
					return;
				}
				DialogsManager.HideDialog(this);
				Action<string, string> action = this.succ;
				if (action == null)
				{
					return;
				}
				action(this.name1.Text, this.ip1.Text);
			}
		}

		// Token: 0x04001614 RID: 5652
		public CanvasWidget canvasWidget = new CanvasWidget
		{
			ClampToBounds = true,
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Center
		};

		// Token: 0x04001615 RID: 5653
		public RectangleWidget rectangleWidget = new RectangleWidget
		{
			FillColor = Color.Black,
			OutlineColor = Color.White,
			OutlineThickness = 2f
		};

		// Token: 0x04001616 RID: 5654
		public StackPanelWidget panelWidget = new StackPanelWidget
		{
			Direction = LayoutDirection.Vertical
		};

		// Token: 0x04001617 RID: 5655
		public BevelledButtonWidget add = new BevelledButtonWidget
		{
			Text = "添加",
			Margin = new Vector2(180f, 0f),
			Size = new Vector2(120f, 66f),
			HorizontalAlignment = WidgetAlignment.Near
		};

		// Token: 0x04001618 RID: 5656
		public BevelledButtonWidget cancel = new BevelledButtonWidget
		{
			Text = "取消",
			Margin = new Vector2(140f, 0f),
			Size = new Vector2(120f, 66f),
			HorizontalAlignment = WidgetAlignment.Far
		};

		// Token: 0x04001619 RID: 5657
		public CanvasWidget autoCanvas = new CanvasWidget
		{
			Margin = new Vector2(0f, 10f)
		};

		// Token: 0x0400161A RID: 5658
		public TextBoxWidget name1;

		// Token: 0x0400161B RID: 5659
		public TextBoxWidget ip1;

		// Token: 0x0400161C RID: 5660
		public Action<string, string> succ;
	}
}
