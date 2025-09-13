using System;

namespace Game
{
	// Token: 0x020003BD RID: 957
	public class MyTipDialog : Dialog
	{
		// Token: 0x06001FA9 RID: 8105 RVA: 0x001219FC File Offset: 0x0011FBFC
		public MyTipDialog(string text, string cancel)
		{
			this.Children.Add(this.canvasWidget);
			StackPanelWidget stackPanel = new StackPanelWidget
			{
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center,
				Direction = LayoutDirection.Vertical
			};
			this.bevelledButtonWidget.Text = cancel;
			this.labelWidget.Text = text;
			stackPanel.Children.Add(this.labelWidget);
			this.canvasWidget.Children.Add(stackPanel);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x00121A96 File Offset: 0x0011FC96
		public override void Update()
		{
			if (this.bevelledButtonWidget.IsClicked)
			{
				DialogsManager.HideDialog(this);
			}
		}

		// Token: 0x04001611 RID: 5649
		public BevelledButtonWidget bevelledButtonWidget = new BevelledButtonWidget();

		// Token: 0x04001612 RID: 5650
		public LabelWidget labelWidget = new LabelWidget();

		// Token: 0x04001613 RID: 5651
		public CanvasWidget canvasWidget = new CanvasWidget();
	}
}
