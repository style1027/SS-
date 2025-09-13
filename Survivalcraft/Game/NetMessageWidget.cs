using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Engine.Input;

namespace Game
{
	// Token: 0x020003ED RID: 1005
	public class NetMessageWidget : CanvasWidget, IDragTargetWidget
	{
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x001312A6 File Offset: 0x0012F4A6
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x001312AE File Offset: 0x0012F4AE
		private PlayerData PlayerData { get; set; }

		// Token: 0x060021EA RID: 8682 RVA: 0x001312B8 File Offset: 0x0012F4B8
		public NetMessageWidget(PlayerData playerData, NetPanelWidget NetPanelWidget)
		{
			this.PlayerData = playerData;
			this.m_gameInfo = this.PlayerData.Project.FindSubsystem<SubsystemGameInfo>();
			this.m_netPanelWidget = NetPanelWidget;
			base.Size = new Vector2(660f, 240f);
			this.canvas_msglist.Size = new Vector2(base.Size.X, 188f);
			this.MoreCanvas.Size = this.canvas_msglist.Size;
			this.canvas_msglist.Margin = new Vector2(5f, 0f);
			this.canvas_inputerea.Size = new Vector2(base.Size.X - 144f, 48f);
			this.Bevelled.Size = new Vector2(base.Size.X, 48f);
			this.EditText.Size = this.Bevelled.Size;
			this.SendMessageButton.Size = new Vector2(60f, 60f);
			this.SendMessageButton.Margin = new Vector2(-6f);
			this.AddEmojiButton.Size = new Vector2(60f, 60f);
			this.AddEmojiButton.Margin = new Vector2(-6f);
			this.MessageTypeButton.Size = new Vector2(60f, 60f);
			this.MessageTypeButton.Margin = new Vector2(-6f);
			this.HorizontalAlignment = WidgetAlignment.Center;
			this.VerticalAlignment = WidgetAlignment.Near;
			this.MoreCanvas.Children.Add(this.VLine);
			this.Children.Add(this.rectangleWidget);
			this.canvas_inputerea.AddChildren(this.Bevelled);
			this.canvas_inputerea.AddChildren(this.autoWidget);
			this.canvas_inputerea.AddChildren(this.EditText);
			this.canvas_inputerea.AddChildren(this.Hint);
			StackPanelWidget stackP = new StackPanelWidget();
			stackP.Margin = Vector2.Zero;
			stackP.VerticalAlignment = WidgetAlignment.Far;
			stackP.Direction = LayoutDirection.Horizontal;
			stackP.Children.Add(this.canvas_inputerea);
			stackP.Children.Add(this.MessageTypeButton);
			stackP.Children.Add(this.AddEmojiButton);
			stackP.Children.Add(this.SendMessageButton);
			this.Children.Add(this.canvas_msglist);
			this.Children.Add(stackP);
			this.Children.Add(this.MoreCanvas);
			this.canvas_msglist.Children.Add(this.MessageList);
			this.MessageList.ItemWidgetFactory = delegate(object obj)
			{
				AutoCanvasWidget autoCanvasWidget = new AutoCanvasWidget
				{
					Size = new Vector2(float.PositiveInfinity)
				};
				autoCanvasWidget.ContentText = obj.ToString();
				return autoCanvasWidget;
			};
			this.VLine.ItemWidgetFactory = ((object obj) => obj as Widget);
			this.EditText.TextChanged += delegate(TextBoxWidget widget)
			{
				this.autoWidget.ContentText = widget.Text;
			};
			this.EditText.CalculateCharacterPosition = delegate(string text, int position, float scale, Vector2 spacing)
			{
				int characterIndex = MathUtils.Clamp(position, 0, text.Length);
				float offset = (position > 0) ? 5f : 0f;
				return this.EditText.Font.MeasureText(text, 0, characterIndex, new Vector2(scale), spacing).X - offset;
			};
			StackPanelWidget funcLine = new StackPanelWidget();
			this.positionBtn.IsVisible = (this.m_gameInfo.WorldSettings.GameMode == GameMode.Creative);
			funcLine.AddChildren(this.positionBtn);
			this.VLine.AddItem(funcLine);
			for (int i = 1; i < 9; i++)
			{
				StackPanelWidget HLine = new StackPanelWidget
				{
					Direction = LayoutDirection.Horizontal
				};
				for (int j = 0; j < 11; j++)
				{
					int id = j + i * 10;
					if (id > 90)
					{
						break;
					}
					BitmapButtonWidget bitmap = new BitmapButtonWidget();
					bitmap.Size = new Vector2(54f);
					bitmap.NormalSubtexture = new Subtexture(ContentManager.Get<Texture2D>("Textures/emojis/" + id.ToString(), null), Vector2.Zero, Vector2.One);
					bitmap.ClickedSubtexture = bitmap.NormalSubtexture;
					bitmap.m_clickableWidget.OnClick = delegate()
					{
						TextBoxWidget editText = this.EditText;
						editText.Text = editText.Text + "<em>" + id.ToString() + "</em>";
						this.EditText.HasFocus = false;
						this.MoreCanvas.IsVisible = false;
					};
					HLine.Children.Add(bitmap);
				}
				this.VLine.AddItem(HLine);
			}
			this.m_subsystemGameWidgets = playerData.SubsystemGameWidgets;
			this.m_subsystemGameWidgets.OnMessageRecieved += this.AddNetMsg;
		}

		// Token: 0x060021EB RID: 8683 RVA: 0x0013196C File Offset: 0x0012FB6C
		private void AddNetMsg(string msg)
		{
			this.MessageList.AddItem(msg);
			if (this.MessageList.Items.Count > 200)
			{
				this.MessageList.RemoveItemAt(0);
			}
			this.MessageList.ScrollToItem(this.MessageList.Items[this.MessageList.Items.Count - 1]);
			ComponentPlayer componentPlayer = this.PlayerData.ComponentPlayer;
			if (componentPlayer == null)
			{
				return;
			}
			componentPlayer.ComponentGui.DisplaySmallMessage(msg, Color.White, true, false);
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x00131A00 File Offset: 0x0012FC00
		public override void Update()
		{
			if (this.EditText.HasFocus && base.Input.IsKeyDownOnce(Key.Enter))
			{
				this.SendMessageButton.m_clickableWidget.IsClicked = true;
				this.EditText.HasFocus = true;
			}
			if (this.positionBtn.IsClicked && this.PlayerData.Project.FindSubsystem<SubsystemGameInfo>().WorldSettings.GameMode == GameMode.Creative)
			{
				this.MoreCanvas.IsVisible = false;
				if (this.PlayerData.ComponentPlayer != null)
				{
					Vector3 p2 = this.PlayerData.ComponentPlayer.ComponentBody.Position;
					TextBoxWidget editText = this.EditText;
					editText.Text += string.Format("<p>{0:0},{1:0},{2:0}</p>", p2.X, p2.Y, p2.Z);
				}
				else
				{
					this.AddNetMsg("<c=red>当前状态不可发送位置</c>");
				}
			}
			if (this.PlayerData.ComponentPlayer != null)
			{
				this.PlayerData.ComponentPlayer.ComponentInput.AllowHandleInput = !this.EditText.HasFocus;
			}
			if (this.MessageTypeButton.IsClicked)
			{
				switch (this.MessageType)
				{
				case 0:
					this.MessageType = 1;
					this.MessageTypeButton.Text = "队伍";
					break;
				case 1:
					this.MessageType = 2;
					this.MessageTypeButton.Text = "私聊";
					break;
				case 2:
					this.MessageType = 0;
					this.MessageTypeButton.Text = "全服";
					break;
				}
			}
			if (this.AddEmojiButton.IsClicked)
			{
				this.MoreCanvas.IsVisible = !this.MoreCanvas.IsVisible;
			}
			if (this.SendMessageButton.IsClicked)
			{
				this.EditText.Text = this.EditText.Text.Replace("<c=red>", "");
				if (this.MessageType == 2 && this.m_netPanelWidget.PlayerListWidget.players.SelectedIndex == null)
				{
					this.AddNetMsg("<c=red>请先在玩家列表选中要私聊的玩家</c>");
				}
				else if (this.MessageType == 1 && this.PlayerData.GroupKey == string.Empty)
				{
					this.AddNetMsg("<c=red>你还没有创建或加入队伍</c>");
				}
				else
				{
					List<byte> vs = new List<byte>();
					switch (this.MessageType)
					{
					case 0:
						goto IL_38B;
					case 1:
					{
						SubsystemPlayers.Group v;
						if (!this.PlayerData.Project.FindSubsystem<SubsystemPlayers>().ServerGroups.TryGetValue(this.PlayerData.GroupKey, out v))
						{
							goto IL_38B;
						}
						using (List<Guid>.Enumerator enumerator = v.members.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Guid item = enumerator.Current;
								PlayerData x = this.PlayerData.SubsystemPlayers.FindPlayerData((PlayerData p) => p.PlayerGUID == item);
								if (x != null && x.ClientId != null)
								{
									vs.Add(x.ClientId.Value);
								}
							}
							goto IL_38B;
						}
						break;
					}
					case 2:
						break;
					default:
						goto IL_38B;
					}
					PlayerData data = this.m_netPanelWidget.PlayerListWidget.players.Items[this.m_netPanelWidget.PlayerListWidget.players.SelectedIndex.Value] as PlayerData;
					if (data.ClientId != null)
					{
						vs.Add(data.ClientId.Value);
					}
					IL_38B:
					if (!string.IsNullOrEmpty(this.EditText.Text))
					{
						if (this.PlayerData.Project.FindSubsystem<SubsystemPlayers>().NoMsgPlayerGuidList.Contains(this.PlayerData.PlayerGUID.ToString()))
						{
							DialogsManager.Alert("你已被禁言，不可以发送消息", null);
						}
						else
						{
							this.m_subsystemGameWidgets.AddMessage(this.EditText.Text, this.PlayerData.Name, this.MessageType, vs);
							this.EditText.Text = string.Empty;
						}
					}
				}
			}
			this.Hint.IsVisible = (this.EditText.Text == string.Empty);
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x00131E54 File Offset: 0x00130054
		public void DragOver(Widget dragWidget, object data)
		{
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x00131E56 File Offset: 0x00130056
		public void DragDrop(Widget dragWidget, object data)
		{
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x00131E58 File Offset: 0x00130058
		public void DragOut(Widget dragWidget, object data)
		{
			InventoryDragData inventoryDragData = data as InventoryDragData;
			if (inventoryDragData != null)
			{
				int value = inventoryDragData.Inventory.GetSlotValue(inventoryDragData.SlotIndex);
				string str = string.Format("<b>{0}</b>", value);
				if (this.EditText.Text.EndsWith(str))
				{
					this.EditText.Text = this.EditText.Text.Substring(0, this.EditText.Text.Length - str.Length);
				}
			}
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x00131ED8 File Offset: 0x001300D8
		public void DragIn(Widget dragWidget, object data)
		{
			InventoryDragData inventoryDragData = data as InventoryDragData;
			if (inventoryDragData != null)
			{
				int value = inventoryDragData.Inventory.GetSlotValue(inventoryDragData.SlotIndex);
				TextBoxWidget editText = this.EditText;
				editText.Text += string.Format("<b>{0}</b>", value);
			}
		}

		// Token: 0x04001772 RID: 6002
		private BevelledRectangleWidget rectangleWidget = new BevelledRectangleWidget
		{
			CenterColor = new Color(0, 0, 0, 75),
			BevelColor = Color.White,
			BevelSize = 1f
		};

		// Token: 0x04001773 RID: 6003
		private ResizableListWidget MessageList = new ResizableListWidget
		{
			Direction = LayoutDirection.Vertical
		};

		// Token: 0x04001774 RID: 6004
		private CanvasWidget canvas_msglist = new CanvasWidget
		{
			HorizontalAlignment = WidgetAlignment.Center
		};

		// Token: 0x04001776 RID: 6006
		private SubsystemGameWidgets m_subsystemGameWidgets;

		// Token: 0x04001777 RID: 6007
		private SubsystemGameInfo m_gameInfo;

		// Token: 0x04001778 RID: 6008
		private CanvasWidget canvas_inputerea = new CanvasWidget
		{
			VerticalAlignment = WidgetAlignment.Far
		};

		// Token: 0x04001779 RID: 6009
		private BevelledRectangleWidget Bevelled = new BevelledRectangleWidget
		{
			CenterColor = new Color(0, 0, 0, 124),
			BevelColor = Color.White,
			VerticalAlignment = WidgetAlignment.Center,
			BevelSize = 2f
		};

		// Token: 0x0400177A RID: 6010
		public TextBoxWidget EditText = new TextBoxWidget
		{
			FontScale = 1f,
			Margin = new Vector2(5f, 0f),
			HideText = true
		};

		// Token: 0x0400177B RID: 6011
		public AutoCanvasWidget autoWidget = new AutoCanvasWidget
		{
			VerticalAlignment = WidgetAlignment.Center,
			HorizontalAlignment = WidgetAlignment.Near
		};

		// Token: 0x0400177C RID: 6012
		private LabelWidget Hint = new LabelWidget
		{
			FontScale = 1f,
			VerticalAlignment = WidgetAlignment.Center,
			Text = "输入...",
			Color = new Color(125, 125, 125),
			Margin = new Vector2(5f, 0f)
		};

		// Token: 0x0400177D RID: 6013
		private BevelledButtonWidget SendMessageButton = new BevelledButtonWidget
		{
			CenterColor = Color.SkyBlue,
			BevelColor = Color.White,
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Far,
			Text = "发送"
		};

		// Token: 0x0400177E RID: 6014
		private BevelledButtonWidget AddEmojiButton = new BevelledButtonWidget
		{
			CenterColor = Color.SkyBlue,
			BevelColor = Color.White,
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Far,
			Text = "更多"
		};

		// Token: 0x0400177F RID: 6015
		private BevelledButtonWidget MessageTypeButton = new BevelledButtonWidget
		{
			CenterColor = Color.SkyBlue,
			BevelColor = Color.White,
			HorizontalAlignment = WidgetAlignment.Center,
			VerticalAlignment = WidgetAlignment.Far,
			Text = "全服"
		};

		// Token: 0x04001780 RID: 6016
		private ListPanelWidget VLine = new ListPanelWidget
		{
			Direction = LayoutDirection.Vertical
		};

		// Token: 0x04001781 RID: 6017
		private NetPanelWidget m_netPanelWidget;

		// Token: 0x04001782 RID: 6018
		private BevelledButtonWidget positionBtn = new BevelledButtonWidget
		{
			Text = "位置",
			Size = new Vector2(64f, 48f),
			FontScale = 0.8f
		};

		// Token: 0x04001783 RID: 6019
		public CanvasWidget MoreCanvas = new CanvasWidget
		{
			IsVisible = false
		};

		// Token: 0x04001784 RID: 6020
		private byte MessageType;
	}
}
