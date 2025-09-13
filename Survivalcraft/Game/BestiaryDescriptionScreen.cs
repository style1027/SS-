using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using Engine.Media;

namespace Game
{
	// Token: 0x02000187 RID: 391
	public class BestiaryDescriptionScreen : Screen
	{
		// Token: 0x060009CC RID: 2508 RVA: 0x00063D40 File Offset: 0x00061F40
		public BestiaryDescriptionScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/BestiaryDescriptionScreen", null);
			base.LoadContents(this, node);
			this.m_modelWidget = this.Children.Find<ModelWidget>("Model", true);
			this.m_nameWidget = this.Children.Find<LabelWidget>("Name", true);
			this.m_leftButtonWidget = this.Children.Find<ButtonWidget>("Left", true);
			this.m_rightButtonWidget = this.Children.Find<ButtonWidget>("Right", true);
			this.m_descriptionWidget = this.Children.Find<LabelWidget>("Description", true);
			this.m_propertyNames1Widget = this.Children.Find<LabelWidget>("PropertyNames1", true);
			this.m_propertyValues1Widget = this.Children.Find<LabelWidget>("PropertyValues1", true);
			this.m_propertyNames2Widget = this.Children.Find<LabelWidget>("PropertyNames2", true);
			this.m_propertyValues2Widget = this.Children.Find<LabelWidget>("PropertyValues2", true);
			this.m_dropsPanel = this.Children.Find<ContainerWidget>("Drops", true);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00063E50 File Offset: 0x00062050
		public override void Enter(object[] parameters)
		{
			BestiaryCreatureInfo item = (BestiaryCreatureInfo)parameters[0];
			this.m_infoList = (IList<BestiaryCreatureInfo>)parameters[1];
			this.m_index = this.m_infoList.IndexOf(item);
			this.UpdateCreatureProperties();
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00063E8C File Offset: 0x0006208C
		public override void Update()
		{
			this.m_leftButtonWidget.IsEnabled = (this.m_index > 0);
			this.m_rightButtonWidget.IsEnabled = (this.m_index < this.m_infoList.Count - 1);
			if (this.m_leftButtonWidget.IsClicked || base.Input.Left)
			{
				this.m_index = MathUtils.Max(this.m_index - 1, 0);
				this.UpdateCreatureProperties();
			}
			if (this.m_rightButtonWidget.IsClicked || base.Input.Right)
			{
				this.m_index = MathUtils.Min(this.m_index + 1, this.m_infoList.Count - 1);
				this.UpdateCreatureProperties();
			}
			if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
			}
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00063F84 File Offset: 0x00062184
		public void UpdateCreatureProperties()
		{
			if (this.m_index >= 0 && this.m_index < this.m_infoList.Count)
			{
				BestiaryCreatureInfo bestiaryCreatureInfo = this.m_infoList[this.m_index];
				this.m_modelWidget.AutoRotationVector = new Vector3(0f, 1f, 0f);
				BestiaryScreen.SetupBestiaryModelWidget(bestiaryCreatureInfo, this.m_modelWidget, new Vector3(-1f, 0f, -1f), true, true);
				this.m_nameWidget.Text = bestiaryCreatureInfo.DisplayName;
				this.m_descriptionWidget.Text = bestiaryCreatureInfo.Description;
				this.m_propertyNames1Widget.Text = string.Empty;
				this.m_propertyValues1Widget.Text = string.Empty;
				LabelWidget propertyNames1Widget = this.m_propertyNames1Widget;
				propertyNames1Widget.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"resilience"
				});
				LabelWidget propertyValues1Widget = this.m_propertyValues1Widget;
				propertyValues1Widget.Text = propertyValues1Widget.Text + bestiaryCreatureInfo.AttackResilience.ToString() + "\n";
				LabelWidget propertyNames1Widget2 = this.m_propertyNames1Widget;
				propertyNames1Widget2.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"attack"
				});
				LabelWidget propertyValues1Widget2 = this.m_propertyValues1Widget;
				propertyValues1Widget2.Text = propertyValues1Widget2.Text + ((bestiaryCreatureInfo.AttackPower > 0f) ? bestiaryCreatureInfo.AttackPower.ToString("0.0") : LanguageControl.Get(new string[]
				{
					"Usual",
					"none"
				})) + "\n";
				LabelWidget propertyNames1Widget3 = this.m_propertyNames1Widget;
				propertyNames1Widget3.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"herding"
				});
				LabelWidget propertyValues1Widget3 = this.m_propertyValues1Widget;
				propertyValues1Widget3.Text = propertyValues1Widget3.Text + (bestiaryCreatureInfo.IsHerding ? LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}) : LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				})) + "\n";
				LabelWidget propertyNames1Widget4 = this.m_propertyNames1Widget;
				propertyNames1Widget4.Text += LanguageControl.Get(BestiaryDescriptionScreen.fName, 1);
				LabelWidget propertyValues1Widget4 = this.m_propertyValues1Widget;
				propertyValues1Widget4.Text = propertyValues1Widget4.Text + (bestiaryCreatureInfo.CanBeRidden ? LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}) : LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				})) + "\n";
				this.m_propertyNames1Widget.Text = this.m_propertyNames1Widget.Text.TrimEnd(Array.Empty<char>());
				this.m_propertyValues1Widget.Text = this.m_propertyValues1Widget.Text.TrimEnd(Array.Empty<char>());
				this.m_propertyNames2Widget.Text = string.Empty;
				this.m_propertyValues2Widget.Text = string.Empty;
				LabelWidget propertyNames2Widget = this.m_propertyNames2Widget;
				propertyNames2Widget.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"speed"
				});
				LabelWidget propertyValues2Widget = this.m_propertyValues2Widget;
				propertyValues2Widget.Text = propertyValues2Widget.Text + ((double)bestiaryCreatureInfo.MovementSpeed * 3.6).ToString("0") + LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"speed unit"
				});
				LabelWidget propertyNames2Widget2 = this.m_propertyNames2Widget;
				propertyNames2Widget2.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"jump height"
				});
				LabelWidget propertyValues2Widget2 = this.m_propertyValues2Widget;
				propertyValues2Widget2.Text = propertyValues2Widget2.Text + bestiaryCreatureInfo.JumpHeight.ToString("0.0") + LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"length unit"
				});
				LabelWidget propertyNames2Widget3 = this.m_propertyNames2Widget;
				propertyNames2Widget3.Text += LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"weight"
				});
				LabelWidget propertyValues2Widget3 = this.m_propertyValues2Widget;
				propertyValues2Widget3.Text = propertyValues2Widget3.Text + bestiaryCreatureInfo.Mass.ToString() + LanguageControl.Get(new string[]
				{
					BestiaryDescriptionScreen.fName,
					"weight unit"
				});
				LabelWidget propertyNames2Widget4 = this.m_propertyNames2Widget;
				propertyNames2Widget4.Text += LanguageControl.Get(new string[]
				{
					"BlocksManager",
					"Spawner Eggs"
				});
				LabelWidget propertyValues2Widget4 = this.m_propertyValues2Widget;
				propertyValues2Widget4.Text = propertyValues2Widget4.Text + (bestiaryCreatureInfo.HasSpawnerEgg ? LanguageControl.Get(new string[]
				{
					"Usual",
					"yes"
				}) : LanguageControl.Get(new string[]
				{
					"Usual",
					"no"
				})) + "\n";
				this.m_propertyNames2Widget.Text = this.m_propertyNames2Widget.Text.TrimEnd(Array.Empty<char>());
				this.m_propertyValues2Widget.Text = this.m_propertyValues2Widget.Text.TrimEnd(Array.Empty<char>());
				this.m_dropsPanel.Children.Clear();
				if (bestiaryCreatureInfo.Loot.Count > 0)
				{
					using (List<ComponentLoot.Loot>.Enumerator enumerator = bestiaryCreatureInfo.Loot.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							ComponentLoot.Loot item = enumerator.Current;
							string text = (item.MinCount >= item.MaxCount) ? string.Format("{0}", item.MinCount) : string.Format(LanguageControl.Get(new string[]
							{
								BestiaryDescriptionScreen.fName,
								"range"
							}), item.MinCount, item.MaxCount);
							if (item.Probability < 1f)
							{
								text += string.Format(LanguageControl.Get(BestiaryDescriptionScreen.fName, 2), string.Format("{0:0}", item.Probability * 100f));
							}
							this.m_dropsPanel.Children.Add(new StackPanelWidget
							{
								Margin = new Vector2(20f, 0f),
								Children = 
								{
									new BlockIconWidget
									{
										Size = new Vector2(32f),
										Scale = 1.2f,
										VerticalAlignment = WidgetAlignment.Center,
										Value = item.Value
									},
									new CanvasWidget
									{
										Size = new Vector2(10f, 0f)
									},
									new LabelWidget
									{
										VerticalAlignment = WidgetAlignment.Center,
										Text = text
									}
								}
							});
						}
						return;
					}
				}
				this.m_dropsPanel.Children.Add(new LabelWidget
				{
					Margin = new Vector2(20f, 0f),
					Font = ContentManager.Get<BitmapFont>("Fonts/Pericles", null),
					Text = LanguageControl.Get(new string[]
					{
						"Usual",
						"nothing"
					})
				});
			}
		}

		// Token: 0x040005CB RID: 1483
		public ModelWidget m_modelWidget;

		// Token: 0x040005CC RID: 1484
		public LabelWidget m_nameWidget;

		// Token: 0x040005CD RID: 1485
		public ButtonWidget m_leftButtonWidget;

		// Token: 0x040005CE RID: 1486
		public ButtonWidget m_rightButtonWidget;

		// Token: 0x040005CF RID: 1487
		public LabelWidget m_descriptionWidget;

		// Token: 0x040005D0 RID: 1488
		public LabelWidget m_propertyNames1Widget;

		// Token: 0x040005D1 RID: 1489
		public LabelWidget m_propertyValues1Widget;

		// Token: 0x040005D2 RID: 1490
		public LabelWidget m_propertyNames2Widget;

		// Token: 0x040005D3 RID: 1491
		public LabelWidget m_propertyValues2Widget;

		// Token: 0x040005D4 RID: 1492
		public ContainerWidget m_dropsPanel;

		// Token: 0x040005D5 RID: 1493
		public static string fName = "BestiaryDescriptionScreen";

		// Token: 0x040005D6 RID: 1494
		public int m_index;

		// Token: 0x040005D7 RID: 1495
		public IList<BestiaryCreatureInfo> m_infoList;
	}
}
