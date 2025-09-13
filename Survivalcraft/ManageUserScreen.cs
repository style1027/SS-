using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game;
using SimpleJson;

// Token: 0x02000003 RID: 3
public class ManageUserScreen : Screen
{
	// Token: 0x06000022 RID: 34 RVA: 0x00003A6C File Offset: 0x00001C6C
	public ManageUserScreen()
	{
		XElement node = ContentManager.Get<XElement>("Screens/ManageUserScreen", null);
		base.LoadContents(this, node);
		this.m_contentList = this.Children.Find<ListPanelWidget>("ContentList", true);
		this.m_lockButton = this.Children.Find<ButtonWidget>("Lock", true);
		this.m_resetButton = this.Children.Find<ButtonWidget>("Reset", true);
		this.m_orderButton = this.Children.Find<ButtonWidget>("Order", true);
		this.m_filterLabel = this.Children.Find<LabelWidget>("Filter", true);
		this.m_filterButton = this.Children.Find<ButtonWidget>("ChangeFilter", true);
		this.m_searchButton = this.Children.Find<ButtonWidget>("Search", true);
		this.m_searchTypeButton = this.Children.Find<ButtonWidget>("SearchType", true);
		this.m_searchKeyTextBox = this.Children.Find<TextBoxWidget>("SearchKey", true);
		this.m_contentList.ItemWidgetFactory = delegate(object obj)
		{
			ManageUserScreen.ComUserInfo listItem = obj as ManageUserScreen.ComUserInfo;
			if (listItem != null)
			{
				XElement node2 = ContentManager.Get<XElement>("Widgets/BlocksTextureItem", null);
				ContainerWidget containerWidget = (ContainerWidget)Widget.LoadWidget(this, node2, null);
				RectangleWidget rectangleWidget = containerWidget.Children.Find<RectangleWidget>("BlocksTextureItem.Icon", true);
				LabelWidget labelWidget = containerWidget.Children.Find<LabelWidget>("BlocksTextureItem.Text", true);
				LabelWidget labelWidget2 = containerWidget.Children.Find<LabelWidget>("BlocksTextureItem.Details", true);
				rectangleWidget.Subtexture = ((listItem.ImgTexture == null) ? ContentManager.Get<Subtexture>("Textures/headimg", null) : new Subtexture(listItem.ImgTexture, Vector2.Zero, Vector2.One));
				rectangleWidget.TextureLinearFilter = true;
				labelWidget.Text = string.Format("{0}   ID:{1}   账号:{2}", listItem.Name, listItem.Id, listItem.UserNo);
				if (listItem.IsLock == 1)
				{
					labelWidget2.Text = "锁定时长: " + ((float)((int)((float)listItem.LockDuration / 8.64f)) / 10000f).ToString() + "天";
					LabelWidget labelWidget3 = labelWidget2;
					labelWidget3.Text = labelWidget3.Text + "  解锁时间: " + this.GetMsg(listItem.UnlockTime);
					LabelWidget labelWidget4 = labelWidget2;
					labelWidget4.Text = labelWidget4.Text + "  锁定原因:" + this.GetMsg(listItem.LockReason);
				}
				else
				{
					labelWidget2.Text = string.Concat(new string[]
					{
						"经验:",
						this.GetMsg(listItem.Money),
						"  邮箱:",
						this.GetMsg(listItem.Email),
						" IP地址:",
						this.GetMsg(listItem.LoginIP)
					});
				}
				labelWidget.Color = Color.White;
				if (listItem.IsLock == 1)
				{
					labelWidget.Color = Color.LightBlue;
				}
				else if (listItem.IsAdmin == 1)
				{
					labelWidget.Color = Color.Green;
				}
				else if (listItem.Die == 1)
				{
					labelWidget.Color = Color.Red;
				}
				else if (listItem.Status == 0)
				{
					labelWidget.Color = Color.Gray;
				}
				return containerWidget;
			}
			XElement node3 = ContentManager.Get<XElement>("Widgets/CommunityContentItemMore", null);
			ContainerWidget containerWidget2 = (ContainerWidget)Widget.LoadWidget(this, node3, null);
			this.m_moreLink = containerWidget2.Children.Find<LinkWidget>("CommunityContentItemMore.Link", true);
			this.m_moreLink.Tag = (obj as string);
			return containerWidget2;
		};
		ListPanelWidget contentList = this.m_contentList;
		contentList.ItemClicked = (Action<object>)Delegate.Combine(contentList.ItemClicked, new Action<object>(delegate(object obj)
		{
			ManageUserScreen.ComUserInfo listItem = obj as ManageUserScreen.ComUserInfo;
			if (listItem != null && this.m_contentList.SelectedItem == listItem)
			{
				string msg = string.Format("用户ID: {0}\n用户名: {1}\n昵称: {2}\n邮箱{3}\nIP:{4}", new object[]
				{
					listItem.Id,
					this.GetMsg(listItem.UserNo),
					this.GetMsg(listItem.Name),
					this.GetMsg(listItem.Email),
					this.GetMsg(listItem.LoginIP)
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n用户Token: ",
					this.GetMsg(listItem.Token),
					"\n状态: ",
					(listItem.IsLock == 1) ? "锁定" : ((listItem.Status == 0) ? "未激活" : ((listItem.Die == 1) ? "死鱼" : "正常"))
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n是否为管理: ",
					(listItem.IsAdmin == 1) ? "是" : "否",
					"  权限等级: ",
					listItem.Authority
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n找回密码Token: ",
					this.GetMsg(listItem.PawToken),
					"\n称号组: ",
					this.GetMsg(listItem.MGroup),
					"\n注册时间: ",
					this.GetMsg(listItem.RegTime),
					"\n最后登录时间: ",
					this.GetMsg(listItem.LastLoginTime)
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n当天发送邮件次数: ",
					this.GetMsg(listItem.EmailCount),
					"\n邮箱锁定时间: ",
					this.GetMsg(listItem.EmailTime)
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n手机号: ",
					this.GetMsg(listItem.Moblie),
					"\n区号: ",
					this.GetMsg(listItem.AreaCode)
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n上次锁定时间: ",
					this.GetMsg(listItem.LockTime),
					"\n锁定原因: ",
					this.GetMsg(listItem.LockReason)
				});
				msg = string.Concat(new string[]
				{
					msg,
					"\n锁定时长: ",
					((float)((int)((float)listItem.LockDuration / 8.64f)) / 10000f).ToString(),
					"天\n解锁时间: ",
					this.GetMsg(listItem.UnlockTime)
				});
				MessageDialog messageDialog = new MessageDialog("详细信息:" + listItem.Name, msg, LanguageControl.Ok, null, null);
				DialogsManager.ShowDialog(null, messageDialog);
			}
		}));
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00003BA0 File Offset: 0x00001DA0
	public override void Enter(object[] parameters)
	{
		this.m_filter = ManageUserScreen.Filter.All;
		this.m_searchType = ManageUserScreen.SearchType.ByName;
		this.m_order = false;
		this.UpdateList(null);
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00003BC0 File Offset: 0x00001DC0
	public override void Update()
	{
		if (this.m_contentList.SelectedItem != null && this.m_contentList.SelectedItem is ManageUserScreen.ComUserInfo)
		{
			ManageUserScreen.ComUserInfo item4 = (ManageUserScreen.ComUserInfo)this.m_contentList.SelectedItem;
			if (item4.IsAdmin == 1)
			{
				this.m_lockButton.IsEnabled = false;
				this.m_resetButton.IsEnabled = false;
			}
			else
			{
				this.m_lockButton.IsEnabled = true;
				this.m_resetButton.IsEnabled = true;
			}
			this.m_lockButton.Text = ((item4.IsLock == 1) ? "解锁" : "锁定");
		}
		else
		{
			this.m_lockButton.IsEnabled = false;
			this.m_resetButton.IsEnabled = false;
		}
		this.m_filterLabel.Text = this.GetFilterDisplayName(this.m_filter);
		if (this.m_filterButton.IsClicked)
		{
			List<ManageUserScreen.Filter> filters = new List<ManageUserScreen.Filter>();
			using (IEnumerator<int> enumerator = EnumUtils.GetEnumValues(typeof(ManageUserScreen.Filter)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ManageUserScreen.Filter item2 = (ManageUserScreen.Filter)enumerator.Current;
					filters.Add(item2);
				}
			}
			DialogsManager.ShowDialog(null, new ListSelectionDialog("请选择", filters, 60f, (object item) => this.GetFilterDisplayName((ManageUserScreen.Filter)item), delegate(object result)
			{
				this.m_filter = (ManageUserScreen.Filter)result;
				this.UpdateList(null);
			}));
		}
		this.m_searchTypeButton.Text = this.GetSearchTypeName(this.m_searchType);
		if (this.m_searchTypeButton.IsClicked)
		{
			List<ManageUserScreen.SearchType> searchTypes = new List<ManageUserScreen.SearchType>();
			using (IEnumerator<int> enumerator2 = EnumUtils.GetEnumValues(typeof(ManageUserScreen.SearchType)).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					ManageUserScreen.SearchType item3 = (ManageUserScreen.SearchType)enumerator2.Current;
					searchTypes.Add(item3);
				}
			}
			DialogsManager.ShowDialog(null, new ListSelectionDialog("请选择", searchTypes, 60f, (object item) => this.GetSearchTypeName((ManageUserScreen.SearchType)item), delegate(object result)
			{
				this.m_searchType = (ManageUserScreen.SearchType)result;
			}));
		}
		if (this.m_searchButton.IsClicked)
		{
			this.UpdateList(null);
		}
		if (this.m_lockButton.IsClicked && this.m_contentList.SelectedItem != null && this.m_contentList.SelectedItem is ManageUserScreen.ComUserInfo)
		{
			ManageUserScreen.ComUserInfo item = (ManageUserScreen.ComUserInfo)this.m_contentList.SelectedItem;
			if (item.IsLock == 0)
			{
				DialogsManager.ShowDialog(null, new TextBoxDialog("请输入锁定原因", item.LockReason, 1024, delegate(string reason)
				{
					DialogsManager.ShowDialog(null, new TextBoxDialog("请输入锁定时长，单位为天", "1", 1024, delegate(string duration)
					{
						if (!string.IsNullOrEmpty(reason) && !string.IsNullOrEmpty(duration))
						{
							CancellableBusyDialog busyDialog = new CancellableBusyDialog("操作等待中", false, false);
							DialogsManager.ShowDialog(null, busyDialog);
							int s_duration = (int)(double.Parse(duration) * 86400.0);
							CommunityContentManager.UpdateLockState(item.Id, 1, reason, s_duration, busyDialog.Progress, delegate(byte[] data)
							{
								DialogsManager.HideDialog(busyDialog);
								this.UpdateList(null);
								JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
								string msg = (result[0].ToString() == "200") ? ("成功锁定：" + item.Name) : result[1].ToString();
								DialogsManager.ShowDialog(null, new MessageDialog("操作成功", msg, LanguageControl.Ok, null, null));
							}, delegate(Exception e)
							{
								DialogsManager.HideDialog(busyDialog);
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
							});
						}
					}));
				}));
			}
			else
			{
				DialogsManager.ShowDialog(null, new MessageDialog("确认解锁？", item.Name, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton button)
				{
					if (button == MessageDialogButton.Button1)
					{
						CancellableBusyDialog busyDialog = new CancellableBusyDialog("操作等待中", false, false);
						DialogsManager.ShowDialog(null, busyDialog);
						CommunityContentManager.UpdateLockState(item.Id, 0, "", 0, busyDialog.Progress, delegate(byte[] data)
						{
							DialogsManager.HideDialog(busyDialog);
							this.UpdateList(null);
							JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
							string msg = (result[0].ToString() == "200") ? ("成功解锁：" + item.Name) : result[1].ToString();
							DialogsManager.ShowDialog(null, new MessageDialog("操作成功", msg, LanguageControl.Ok, null, null));
						}, delegate(Exception e)
						{
							DialogsManager.HideDialog(busyDialog);
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
						});
					}
				}));
			}
		}
		if (this.m_resetButton.IsClicked && this.m_contentList.SelectedItem != null && this.m_contentList.SelectedItem is ManageUserScreen.ComUserInfo)
		{
			ManageUserScreen.ComUserInfo item = (ManageUserScreen.ComUserInfo)this.m_contentList.SelectedItem;
			DialogsManager.ShowDialog(null, new MessageDialog("确认重置密码？", item.Name, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton button)
			{
				if (button == MessageDialogButton.Button1)
				{
					CancellableBusyDialog busyDialog = new CancellableBusyDialog("操作等待中", false, false);
					DialogsManager.ShowDialog(null, busyDialog);
					CommunityContentManager.ResetPassword(item.Id, busyDialog.Progress, delegate(byte[] data)
					{
						DialogsManager.HideDialog(busyDialog);
						JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
						string msg = (result[0].ToString() == "200") ? "成功重置密码，密码为123456" : result[1].ToString();
						DialogsManager.ShowDialog(null, new MessageDialog("操作成功", msg, LanguageControl.Ok, null, null));
					}, delegate(Exception e)
					{
						DialogsManager.HideDialog(busyDialog);
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
					});
				}
			}));
		}
		if (this.m_orderButton.IsClicked)
		{
			this.m_order = !this.m_order;
			this.UpdateList(null);
		}
		if (this.m_moreLink != null && this.m_moreLink.IsClicked)
		{
			this.UpdateList((string)this.m_moreLink.Tag);
		}
		if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
		{
			ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00003FAC File Offset: 0x000021AC
	public string GetMsg(object msg)
	{
		if (string.IsNullOrEmpty(msg.ToString()))
		{
			return "Null";
		}
		return msg.ToString();
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003FC8 File Offset: 0x000021C8
	public void UpdateList(string cursor)
	{
		if (string.IsNullOrEmpty(cursor))
		{
			this.m_contentList.ClearItems();
			this.m_contentList.ScrollPosition = 0f;
		}
		CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get("CommunityContentScreen", 2), false, false);
		DialogsManager.ShowDialog(null, busyDialog);
		int order = (this.m_order > false) ? 1 : 0;
		CommunityContentManager.UserList(cursor, this.m_searchKeyTextBox.Text, this.m_searchType.ToString(), this.m_filter.ToString(), order, busyDialog.Progress, delegate(List<ManageUserScreen.ComUserInfo> list, string nextCursor)
		{
			DialogsManager.HideDialog(busyDialog);
			while (this.m_contentList.Items.Count > 0 && !(this.m_contentList.Items[this.m_contentList.Items.Count - 1] is ManageUserScreen.ComUserInfo))
			{
				this.m_contentList.RemoveItemAt(this.m_contentList.Items.Count - 1);
			}
			foreach (ManageUserScreen.ComUserInfo item in list)
			{
				this.m_contentList.AddItem(item);
			}
			if (list.Count > 0 && !string.IsNullOrEmpty(nextCursor))
			{
				this.m_contentList.AddItem(nextCursor);
			}
		}, delegate(Exception error)
		{
			DialogsManager.HideDialog(busyDialog);
			DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, error.Message, LanguageControl.Ok, null, null));
		});
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000408C File Offset: 0x0000228C
	public string GetFilterDisplayName(ManageUserScreen.Filter filter)
	{
		switch (filter)
		{
		case ManageUserScreen.Filter.All:
			return "全部名单";
		case ManageUserScreen.Filter.Blacklisted:
			return "封禁名单";
		case ManageUserScreen.Filter.Admin:
			return "管理员名单";
		case ManageUserScreen.Filter.Inactive:
			return "未激活名单";
		case ManageUserScreen.Filter.Die:
			return "死鱼名单";
		default:
			return "";
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x000040D8 File Offset: 0x000022D8
	public string GetSearchTypeName(ManageUserScreen.SearchType searchType)
	{
		switch (searchType)
		{
		case ManageUserScreen.SearchType.ByUserId:
			return "用户ID";
		case ManageUserScreen.SearchType.ByUserNo:
			return "用户名";
		case ManageUserScreen.SearchType.ByName:
			return "昵称";
		case ManageUserScreen.SearchType.ByEmail:
			return "邮箱";
		case ManageUserScreen.SearchType.ByToken:
			return "Token";
		case ManageUserScreen.SearchType.ByLoginIP:
			return "登录IP";
		case ManageUserScreen.SearchType.ByLockReason:
			return "锁定原因";
		default:
			return "";
		}
	}

	// Token: 0x0400001F RID: 31
	public static string fName = "ManageUserScreen";

	// Token: 0x04000020 RID: 32
	public ListPanelWidget m_contentList;

	// Token: 0x04000021 RID: 33
	public ButtonWidget m_lockButton;

	// Token: 0x04000022 RID: 34
	public ButtonWidget m_resetButton;

	// Token: 0x04000023 RID: 35
	public ButtonWidget m_orderButton;

	// Token: 0x04000024 RID: 36
	public ButtonWidget m_filterButton;

	// Token: 0x04000025 RID: 37
	public ButtonWidget m_searchButton;

	// Token: 0x04000026 RID: 38
	public ButtonWidget m_searchTypeButton;

	// Token: 0x04000027 RID: 39
	public LabelWidget m_filterLabel;

	// Token: 0x04000028 RID: 40
	public ManageUserScreen.Filter m_filter;

	// Token: 0x04000029 RID: 41
	public ManageUserScreen.SearchType m_searchType;

	// Token: 0x0400002A RID: 42
	public TextBoxWidget m_searchKeyTextBox;

	// Token: 0x0400002B RID: 43
	public LinkWidget m_moreLink;

	// Token: 0x0400002C RID: 44
	public bool m_order;

	// Token: 0x020004BA RID: 1210
	public class ComUserInfo
	{
		// Token: 0x04001BD9 RID: 7129
		public int Id;

		// Token: 0x04001BDA RID: 7130
		public string UserNo;

		// Token: 0x04001BDB RID: 7131
		public string Name;

		// Token: 0x04001BDC RID: 7132
		public string Token;

		// Token: 0x04001BDD RID: 7133
		public string LastLoginTime;

		// Token: 0x04001BDE RID: 7134
		public int ErrCount;

		// Token: 0x04001BDF RID: 7135
		public int IsLock;

		// Token: 0x04001BE0 RID: 7136
		public string LockTime;

		// Token: 0x04001BE1 RID: 7137
		public string UnlockTime;

		// Token: 0x04001BE2 RID: 7138
		public int LockDuration;

		// Token: 0x04001BE3 RID: 7139
		public int Money;

		// Token: 0x04001BE4 RID: 7140
		public string Authority;

		// Token: 0x04001BE5 RID: 7141
		public string HeadImg;

		// Token: 0x04001BE6 RID: 7142
		public int IsAdmin;

		// Token: 0x04001BE7 RID: 7143
		public string RegTime;

		// Token: 0x04001BE8 RID: 7144
		public string LoginIP;

		// Token: 0x04001BE9 RID: 7145
		public string MGroup;

		// Token: 0x04001BEA RID: 7146
		public string PawToken;

		// Token: 0x04001BEB RID: 7147
		public string Email;

		// Token: 0x04001BEC RID: 7148
		public int Status = 1;

		// Token: 0x04001BED RID: 7149
		public string LockReason;

		// Token: 0x04001BEE RID: 7150
		public int EmailCount;

		// Token: 0x04001BEF RID: 7151
		public string EmailTime;

		// Token: 0x04001BF0 RID: 7152
		public int Die;

		// Token: 0x04001BF1 RID: 7153
		public string Moblie;

		// Token: 0x04001BF2 RID: 7154
		public string AreaCode;

		// Token: 0x04001BF3 RID: 7155
		public Texture2D ImgTexture;
	}

	// Token: 0x020004BB RID: 1211
	public enum Filter
	{
		// Token: 0x04001BF5 RID: 7157
		All,
		// Token: 0x04001BF6 RID: 7158
		Blacklisted,
		// Token: 0x04001BF7 RID: 7159
		Admin,
		// Token: 0x04001BF8 RID: 7160
		Inactive,
		// Token: 0x04001BF9 RID: 7161
		Die
	}

	// Token: 0x020004BC RID: 1212
	public enum SearchType
	{
		// Token: 0x04001BFB RID: 7163
		ByUserId,
		// Token: 0x04001BFC RID: 7164
		ByUserNo,
		// Token: 0x04001BFD RID: 7165
		ByName,
		// Token: 0x04001BFE RID: 7166
		ByEmail,
		// Token: 0x04001BFF RID: 7167
		ByToken,
		// Token: 0x04001C00 RID: 7168
		ByLoginIP,
		// Token: 0x04001C01 RID: 7169
		ByLockReason
	}
}
