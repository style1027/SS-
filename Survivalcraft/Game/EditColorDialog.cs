using System;
using Engine;
using Engine.Media;
using Engine.Serialization;

namespace Game
{
	// Token: 0x020002B0 RID: 688
	public class EditColorDialog : Dialog
	{
		// Token: 0x06001854 RID: 6228 RVA: 0x000E2EE8 File Offset: 0x000E10E8
		public EditColorDialog(Color color, Action<Color?> handler)
		{
			WidgetsList children = this.Children;
			CanvasWidget obj = new CanvasWidget
			{
				Size = new Vector2(660f, 420f),
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center,
				Children = 
				{
					new RectangleWidget
					{
						FillColor = new Color(0, 0, 0, 255),
						OutlineColor = new Color(128, 128, 128, 128),
						OutlineThickness = 2f
					}
				}
			};
			WidgetsList children2 = obj.Children;
			StackPanelWidget obj2 = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical,
				Margin = new Vector2(15f),
				HorizontalAlignment = WidgetAlignment.Center,
				Children = 
				{
					new LabelWidget
					{
						Text = "Edit Color",
						HorizontalAlignment = WidgetAlignment.Center
					},
					new CanvasWidget
					{
						Size = new Vector2(0f, float.PositiveInfinity)
					}
				}
			};
			WidgetsList children3 = obj2.Children;
			StackPanelWidget obj3 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal
			};
			WidgetsList children4 = obj3.Children;
			StackPanelWidget obj4 = new StackPanelWidget
			{
				Direction = LayoutDirection.Vertical,
				VerticalAlignment = WidgetAlignment.Center
			};
			WidgetsList children5 = obj4.Children;
			StackPanelWidget obj5 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(0f, 10f),
				Children = 
				{
					new LabelWidget
					{
						Text = "Red:",
						Color = Color.Gray,
						VerticalAlignment = WidgetAlignment.Center,
						Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
					},
					new CanvasWidget
					{
						Size = new Vector2(10f, 0f)
					}
				}
			};
			WidgetsList children6 = obj5.Children;
			SliderWidget obj6 = new SliderWidget
			{
				Size = new Vector2(300f, 50f),
				IsLabelVisible = false,
				MinValue = 0f,
				MaxValue = 255f,
				Granularity = 1f,
				SoundName = ""
			};
			SliderWidget widget = obj6;
			this.m_sliderR = obj6;
			children6.Add(widget);
			children5.Add(obj5);
			WidgetsList children7 = obj4.Children;
			StackPanelWidget obj7 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(0f, 10f),
				Children = 
				{
					new LabelWidget
					{
						Text = "Green:",
						Color = Color.Gray,
						VerticalAlignment = WidgetAlignment.Center,
						Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
					},
					new CanvasWidget
					{
						Size = new Vector2(10f, 0f)
					}
				}
			};
			WidgetsList children8 = obj7.Children;
			SliderWidget obj8 = new SliderWidget
			{
				Size = new Vector2(300f, 50f),
				IsLabelVisible = false,
				MinValue = 0f,
				MaxValue = 255f,
				Granularity = 1f,
				SoundName = ""
			};
			widget = obj8;
			this.m_sliderG = obj8;
			children8.Add(widget);
			children7.Add(obj7);
			WidgetsList children9 = obj4.Children;
			StackPanelWidget obj9 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Far,
				Margin = new Vector2(0f, 10f),
				Children = 
				{
					new LabelWidget
					{
						Text = "Blue:",
						Color = Color.Gray,
						VerticalAlignment = WidgetAlignment.Center,
						Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
					},
					new CanvasWidget
					{
						Size = new Vector2(10f, 0f)
					}
				}
			};
			WidgetsList children10 = obj9.Children;
			SliderWidget obj10 = new SliderWidget
			{
				Size = new Vector2(300f, 50f),
				IsLabelVisible = false,
				MinValue = 0f,
				MaxValue = 255f,
				Granularity = 1f,
				SoundName = ""
			};
			widget = obj10;
			this.m_sliderB = obj10;
			children10.Add(widget);
			children9.Add(obj9);
			children4.Add(obj4);
			obj3.Children.Add(new CanvasWidget
			{
				Size = new Vector2(20f, 0f)
			});
			WidgetsList children11 = obj3.Children;
			CanvasWidget canvasWidget = new CanvasWidget();
			WidgetsList children12 = canvasWidget.Children;
			BevelledButtonWidget obj11 = new BevelledButtonWidget
			{
				Size = new Vector2(200f, 240f),
				AmbientLight = 1f,
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center
			};
			BevelledButtonWidget widget2 = obj11;
			this.m_rectangle = obj11;
			children12.Add(widget2);
			WidgetsList children13 = canvasWidget.Children;
			LabelWidget obj12 = new LabelWidget
			{
				HorizontalAlignment = WidgetAlignment.Center,
				VerticalAlignment = WidgetAlignment.Center,
				Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null)
			};
			LabelWidget widget3 = obj12;
			this.m_label = obj12;
			children13.Add(widget3);
			children11.Add(canvasWidget);
			children3.Add(obj3);
			obj2.Children.Add(new CanvasWidget
			{
				Size = new Vector2(0f, float.PositiveInfinity)
			});
			WidgetsList children14 = obj2.Children;
			StackPanelWidget obj13 = new StackPanelWidget
			{
				Direction = LayoutDirection.Horizontal,
				HorizontalAlignment = WidgetAlignment.Center
			};
			WidgetsList children15 = obj13.Children;
			BevelledButtonWidget obj14 = new BevelledButtonWidget
			{
				Size = new Vector2(160f, 60f),
				Text = "OK"
			};
			ButtonWidget widget4 = obj14;
			this.m_okButton = obj14;
			children15.Add(widget4);
			obj13.Children.Add(new CanvasWidget
			{
				Size = new Vector2(50f, 0f)
			});
			WidgetsList children16 = obj13.Children;
			BevelledButtonWidget obj15 = new BevelledButtonWidget
			{
				Size = new Vector2(160f, 60f),
				Text = "Cancel"
			};
			widget4 = obj15;
			this.m_cancelButton = obj15;
			children16.Add(widget4);
			children14.Add(obj13);
			children2.Add(obj2);
			children.Add(obj);
			this.m_handler = handler;
			this.m_color = color;
			this.UpdateControls();
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000E3548 File Offset: 0x000E1748
		public override void Update()
		{
			if (this.m_rectangle.IsClicked)
			{
				DialogsManager.ShowDialog(this, new TextBoxDialog("Enter Color", this.GetColorString(), 20, delegate(string s)
				{
					if (s != null)
					{
						try
						{
							this.m_color.RGB = HumanReadableConverter.ConvertFromString<Color>(s);
						}
						catch
						{
							DialogsManager.ShowDialog(this, new MessageDialog("Invalid Color", "Use R,G,B or #HEX notation, e.g. 255,92,13 or #FF5C0D", "OK", null, null));
						}
					}
				}));
			}
			if (this.m_sliderR.IsSliding)
			{
				this.m_color.R = (byte)this.m_sliderR.Value;
			}
			if (this.m_sliderG.IsSliding)
			{
				this.m_color.G = (byte)this.m_sliderG.Value;
			}
			if (this.m_sliderB.IsSliding)
			{
				this.m_color.B = (byte)this.m_sliderB.Value;
			}
			if (this.m_okButton.IsClicked)
			{
				this.Dismiss(new Color?(this.m_color));
			}
			if (base.Input.Cancel || this.m_cancelButton.IsClicked)
			{
				this.Dismiss(null);
			}
			this.UpdateControls();
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x000E3640 File Offset: 0x000E1840
		public void UpdateControls()
		{
			this.m_rectangle.CenterColor = this.m_color;
			this.m_sliderR.Value = (float)this.m_color.R;
			this.m_sliderG.Value = (float)this.m_color.G;
			this.m_sliderB.Value = (float)this.m_color.B;
			this.m_label.Text = this.GetColorString();
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x000E36B4 File Offset: 0x000E18B4
		public string GetColorString()
		{
			return string.Format("#{0:X2}{1:X2}{2:X2}", this.m_color.R, this.m_color.G, this.m_color.B);
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x000E36F0 File Offset: 0x000E18F0
		public void Dismiss(Color? result)
		{
			DialogsManager.HideDialog(this);
			Action<Color?> handler = this.m_handler;
			if (handler == null)
			{
				return;
			}
			handler(result);
		}

		// Token: 0x04001038 RID: 4152
		public BevelledButtonWidget m_rectangle;

		// Token: 0x04001039 RID: 4153
		public SliderWidget m_sliderR;

		// Token: 0x0400103A RID: 4154
		public SliderWidget m_sliderG;

		// Token: 0x0400103B RID: 4155
		public SliderWidget m_sliderB;

		// Token: 0x0400103C RID: 4156
		public LabelWidget m_label;

		// Token: 0x0400103D RID: 4157
		public ButtonWidget m_okButton;

		// Token: 0x0400103E RID: 4158
		public ButtonWidget m_cancelButton;

		// Token: 0x0400103F RID: 4159
		public Action<Color?> m_handler;

		// Token: 0x04001040 RID: 4160
		public Color m_color;
	}
}
