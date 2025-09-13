using System;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x020002B2 RID: 690
	public class EditPaletteDialog : Dialog
	{
		// Token: 0x0600185E RID: 6238 RVA: 0x000E3AC4 File Offset: 0x000E1CC4
		public EditPaletteDialog(WorldPalette palette)
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/EditPaletteDialog", null);
			base.LoadContents(this, node);
			this.m_listPanel = this.Children.Find<ContainerWidget>("EditPaletteDialog.ListPanel", true);
			this.m_okButton = this.Children.Find<ButtonWidget>("EditPaletteDialog.OK", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("EditPaletteDialog.Cancel", true);
			for (int i = 0; i < 16; i++)
			{
				StackPanelWidget obj = new StackPanelWidget
				{
					Direction = LayoutDirection.Horizontal,
					Children = 
					{
						new CanvasWidget
						{
							Size = new Vector2(32f, 60f),
							Children = 
							{
								new LabelWidget
								{
									Text = (i + 1).ToString() + ".",
									Color = Color.Gray,
									HorizontalAlignment = WidgetAlignment.Far,
									VerticalAlignment = WidgetAlignment.Center,
									Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
								}
							}
						},
						new CanvasWidget
						{
							Size = new Vector2(10f, 0f)
						}
					}
				};
				WidgetsList children = obj.Children;
				LinkWidget[] labels = this.m_labels;
				int num = i;
				LinkWidget linkWidget = new LinkWidget();
				linkWidget.Size = new Vector2(300f, -1f);
				linkWidget.VerticalAlignment = WidgetAlignment.Center;
				linkWidget.Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null);
				LinkWidget widget2 = linkWidget;
				labels[num] = linkWidget;
				children.Add(widget2);
				obj.Children.Add(new CanvasWidget
				{
					Size = new Vector2(10f, 0f)
				});
				WidgetsList children2 = obj.Children;
				BevelledButtonWidget[] rectangles = this.m_rectangles;
				int num2 = i;
				BevelledButtonWidget bevelledButtonWidget = new BevelledButtonWidget();
				bevelledButtonWidget.Size = new Vector2(float.PositiveInfinity, 60f);
				bevelledButtonWidget.BevelSize = 1f;
				bevelledButtonWidget.AmbientLight = 1f;
				bevelledButtonWidget.DirectionalLight = 0.4f;
				bevelledButtonWidget.VerticalAlignment = WidgetAlignment.Center;
				BevelledButtonWidget widget3 = bevelledButtonWidget;
				rectangles[num2] = bevelledButtonWidget;
				children2.Add(widget3);
				obj.Children.Add(new CanvasWidget
				{
					Size = new Vector2(10f, 0f)
				});
				WidgetsList children3 = obj.Children;
				ButtonWidget[] resetButtons = this.m_resetButtons;
				int num3 = i;
				BevelledButtonWidget bevelledButtonWidget2 = new BevelledButtonWidget();
				bevelledButtonWidget2.Size = new Vector2(160f, 60f);
				bevelledButtonWidget2.VerticalAlignment = WidgetAlignment.Center;
				bevelledButtonWidget2.Text = "Reset";
				ButtonWidget widget4 = bevelledButtonWidget2;
				resetButtons[num3] = bevelledButtonWidget2;
				children3.Add(widget4);
				obj.Children.Add(new CanvasWidget
				{
					Size = new Vector2(10f, 0f)
				});
				StackPanelWidget widget = obj;
				this.m_listPanel.Children.Add(widget);
			}
			this.m_palette = palette;
			this.m_tmpPalette = new WorldPalette();
			this.m_palette.CopyTo(this.m_tmpPalette);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x000E3DA4 File Offset: 0x000E1FA4
		public override void Update()
		{
			for (int k = 0; k < 16; k++)
			{
				this.m_labels[k].Text = this.m_tmpPalette.Names[k];
				this.m_rectangles[k].CenterColor = this.m_tmpPalette.Colors[k];
				this.m_resetButtons[k].IsEnabled = (this.m_tmpPalette.Colors[k] != WorldPalette.DefaultColors[k] || this.m_tmpPalette.Names[k] != LanguageControl.Get("WorldPalette", k));
			}
			for (int j = 0; j < 16; j++)
			{
				int i = j;
				if (this.m_labels[j].IsClicked)
				{
					DialogsManager.ShowDialog(this, new TextBoxDialog("Edit Color Name", this.m_labels[j].Text, 16, delegate(string s)
					{
						if (s != null)
						{
							if (WorldPalette.VerifyColorName(s))
							{
								this.m_tmpPalette.Names[i] = s;
								return;
							}
							DialogsManager.ShowDialog(this, new MessageDialog("Invalid name", null, "OK", null, null));
						}
					}));
				}
				if (this.m_rectangles[j].IsClicked)
				{
					DialogsManager.ShowDialog(this, new EditColorDialog(this.m_tmpPalette.Colors[j], delegate(Color? color)
					{
						if (color != null)
						{
							this.m_tmpPalette.Colors[i] = color.Value;
						}
					}));
				}
				if (this.m_resetButtons[j].IsClicked)
				{
					this.m_tmpPalette.Colors[j] = WorldPalette.DefaultColors[j];
					this.m_tmpPalette.Names[j] = LanguageControl.Get("WorldPalette", j);
				}
			}
			if (this.m_okButton.IsClicked)
			{
				this.m_tmpPalette.CopyTo(this.m_palette);
				this.Dismiss();
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss();
			}
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x000E3F6B File Offset: 0x000E216B
		public void Dismiss()
		{
			DialogsManager.HideDialog(this);
		}

		// Token: 0x0400104C RID: 4172
		public ContainerWidget m_listPanel;

		// Token: 0x0400104D RID: 4173
		public ButtonWidget m_okButton;

		// Token: 0x0400104E RID: 4174
		public ButtonWidget m_cancelButton;

		// Token: 0x0400104F RID: 4175
		public LinkWidget[] m_labels = new LinkWidget[16];

		// Token: 0x04001050 RID: 4176
		public BevelledButtonWidget[] m_rectangles = new BevelledButtonWidget[16];

		// Token: 0x04001051 RID: 4177
		public ButtonWidget[] m_resetButtons = new ButtonWidget[16];

		// Token: 0x04001052 RID: 4178
		public WorldPalette m_palette;

		// Token: 0x04001053 RID: 4179
		public WorldPalette m_tmpPalette;
	}
}
