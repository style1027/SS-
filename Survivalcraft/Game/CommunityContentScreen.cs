using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Engine.Media;
using SimpleJson;

namespace Game
{
	// Token: 0x02000189 RID: 393
	public class CommunityContentScreen : Screen
	{
		// Token: 0x060009D7 RID: 2519 RVA: 0x00064EBC File Offset: 0x000630BC
		public CommunityContentScreen()
		{
			XElement node = ContentManager.Get<XElement>("Screens/CommunityContentScreen", null);
			base.LoadContents(this, node);
			this.m_listPanel = this.Children.Find<ListPanelWidget>("List", true);
			this.m_orderLabel = this.Children.Find<LabelWidget>("Order", true);
			this.m_changeOrderButton = this.Children.Find<ButtonWidget>("ChangeOrder", true);
			this.m_filterLabel = this.Children.Find<LabelWidget>("Filter", true);
			this.m_changeFilterButton = this.Children.Find<ButtonWidget>("ChangeFilter", true);
			this.m_downloadButton = this.Children.Find<ButtonWidget>("Download", true);
			this.m_actionButton = this.Children.Find<ButtonWidget>("Action", true);
			this.m_action2Button = this.Children.Find<ButtonWidget>("Action2", true);
			this.m_action3Button = this.Children.Find<ButtonWidget>("Action3", true);
			this.m_moreOptionsButton = this.Children.Find<ButtonWidget>("MoreOptions", true);
			this.m_inputKey = this.Children.Find<TextBoxWidget>("key", true);
			this.m_placeHolder = this.Children.Find<LabelWidget>("placeholder", true);
			this.m_searchKey = this.Children.Find<ButtonWidget>("Search", true);
			this.m_searchTypeButton = this.Children.Find<ButtonWidget>("SearchType", true);
			this.m_searchType = CommunityContentScreen.SearchType.ByName;
			this.m_listPanel.ItemWidgetFactory = delegate(object item)
			{
				CommunityContentEntry communityContentEntry = item as CommunityContentEntry;
				if (communityContentEntry != null)
				{
					XElement node2 = ContentManager.Get<XElement>("Widgets/CommunityContentItem", null);
					ContainerWidget obj = (ContainerWidget)Widget.LoadWidget(this, node2, null);
					communityContentEntry.IconInstance = obj.Children.Find<RectangleWidget>("CommunityContentItem.Icon", true);
					communityContentEntry.IconInstance.Subtexture = ((communityContentEntry.Icon == null) ? ExternalContentManager.GetEntryTypeIcon(communityContentEntry.Type) : new Subtexture(communityContentEntry.Icon, Vector2.Zero, Vector2.One));
					obj.Children.Find<LabelWidget>("CommunityContentItem.Text", true).Text = communityContentEntry.Name;
					Color txtColor = Color.White;
					if (communityContentEntry.Boutique > 0)
					{
						txtColor = new Color(255, 215, 0);
					}
					if (this.m_isOwn && communityContentEntry.IsShow == 0)
					{
						txtColor = Color.Gray;
					}
					obj.Children.Find<LabelWidget>("CommunityContentItem.Text", true).Color = txtColor;
					obj.Children.Find<LabelWidget>("CommunityContentItem.Details", true).Text = ExternalContentManager.GetEntryTypeDescription(communityContentEntry.Type) + " " + DataSizeFormatter.Format(communityContentEntry.Size);
					obj.Children.Find<StarRatingWidget>("CommunityContentItem.Rating", true).Rating = communityContentEntry.RatingsAverage;
					obj.Children.Find<StarRatingWidget>("CommunityContentItem.Rating", true).IsVisible = (communityContentEntry.RatingsAverage > 0f);
					obj.Children.Find<LabelWidget>("CommunityContentItem.ExtraText", true).Text = communityContentEntry.ExtraText;
					return obj;
				}
				XElement node3 = ContentManager.Get<XElement>("Widgets/CommunityContentItemMore", null);
				ContainerWidget containerWidget = (ContainerWidget)Widget.LoadWidget(this, node3, null);
				this.m_moreLink = containerWidget.Children.Find<LinkWidget>("CommunityContentItemMore.Link", true);
				this.m_moreLink.Tag = (item as string);
				return containerWidget;
			};
			ListPanelWidget listPanel = this.m_listPanel;
			listPanel.SelectionChanged = (Action)Delegate.Combine(listPanel.SelectionChanged, new Action(delegate()
			{
				if (this.m_listPanel.SelectedItem != null && !(this.m_listPanel.SelectedItem is CommunityContentEntry))
				{
					this.m_listPanel.SelectedItem = null;
				}
			}));
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00065078 File Offset: 0x00063278
		public override void Enter(object[] parameters)
		{
			foreach (IExternalContentProvider provider in ExternalContentManager.m_providers)
			{
				if (provider is SchubExternalContentProvider)
				{
					this.m_provider = (SchubExternalContentProvider)provider;
					break;
				}
			}
			if (parameters.Length != 0 && parameters[0].ToString() == "Mod")
			{
				this.m_filter = ExternalContentType.Mod;
			}
			else
			{
				this.m_filter = string.Empty;
			}
			this.m_order = CommunityContentScreen.Order.ByRank;
			this.m_inputKey.Text = string.Empty;
			this.m_isOwn = false;
			string languageType = (!ModsManager.Configs.ContainsKey("Language")) ? "zh-CN" : ModsManager.Configs["Language"];
			this.m_isCNLanguageType = (languageType == "zh-CN");
			CommunityContentManager.IsAdmin(new CancellableProgress(), delegate(bool isAdmin)
			{
				this.m_isAdmin = isAdmin;
			}, delegate(Exception e)
			{
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
			});
			this.PopulateList(null, false);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000651A0 File Offset: 0x000633A0
		public override void Update()
		{
			this.m_placeHolder.IsVisible = string.IsNullOrEmpty(this.m_inputKey.Text);
			this.m_actionButton.IsVisible = (this.m_isAdmin || this.m_isOwn);
			this.m_action2Button.IsVisible = (this.m_isAdmin || this.m_isOwn);
			if (!this.m_isCNLanguageType)
			{
				this.m_actionButton.IsVisible = false;
				this.m_action2Button.IsVisible = false;
				this.m_action3Button.IsVisible = false;
			}
			CommunityContentEntry communityContentEntry = this.m_listPanel.SelectedItem as CommunityContentEntry;
			this.m_downloadButton.IsEnabled = (communityContentEntry != null);
			if (communityContentEntry != null)
			{
				this.m_actionButton.IsEnabled = (this.m_isAdmin || this.m_isOwn);
				if (this.m_order == CommunityContentScreen.Order.ByHide || this.m_isOwn)
				{
					this.m_actionButton.Text = LanguageControl.Get(base.GetType().Name, 23);
				}
				else
				{
					this.m_actionButton.Text = ((communityContentEntry.Boutique == 0) ? LanguageControl.Get(base.GetType().Name, 15) : LanguageControl.Get(base.GetType().Name, 16));
				}
				this.m_action2Button.IsEnabled = (this.m_filter.ToString() != "Mod" && (this.m_isAdmin || this.m_isOwn));
			}
			else
			{
				this.m_actionButton.IsEnabled = false;
				this.m_action2Button.IsEnabled = false;
				this.m_actionButton.Text = LanguageControl.Get(base.GetType().Name, 17);
			}
			if (this.m_isOwn)
			{
				this.m_searchType = CommunityContentScreen.SearchType.ByName;
				this.m_searchTypeButton.IsEnabled = false;
			}
			else
			{
				this.m_searchTypeButton.IsEnabled = true;
			}
			this.m_action2Button.Text = ((communityContentEntry != null && communityContentEntry.IsShow == 0) ? LanguageControl.Get(base.GetType().Name, 24) : LanguageControl.Get(base.GetType().Name, 25));
			this.m_orderLabel.Text = this.GetOrderDisplayName(this.m_order);
			this.m_filterLabel.Text = this.GetFilterDisplayName(this.m_filter);
			this.m_searchTypeButton.Text = this.GetSearchTypeDisplayName(this.m_searchType);
			if (this.m_changeOrderButton.IsClicked)
			{
				List<CommunityContentScreen.Order> items = EnumUtils.GetEnumValues(typeof(CommunityContentScreen.Order)).Cast<CommunityContentScreen.Order>().ToList<CommunityContentScreen.Order>();
				if (!this.m_isAdmin)
				{
					items.Remove(CommunityContentScreen.Order.ByHide);
				}
				DialogsManager.ShowDialog(null, new ListSelectionDialog(LanguageControl.Get(new string[]
				{
					base.GetType().Name,
					"Order Type"
				}), items, 60f, (object item) => this.GetOrderDisplayName((CommunityContentScreen.Order)item), delegate(object item)
				{
					this.m_order = (CommunityContentScreen.Order)item;
					this.PopulateList(null, true);
				}));
			}
			if (this.m_searchKey.IsClicked)
			{
				this.PopulateList(null, false);
			}
			if (this.m_changeFilterButton.IsClicked)
			{
				List<object> list = new List<object>();
				list.Add(string.Empty);
				foreach (ExternalContentType item2 in from ExternalContentType t in EnumUtils.GetEnumValues(typeof(ExternalContentType))
				where ExternalContentManager.IsEntryTypeDownloadSupported(t)
				select t)
				{
					list.Add(item2);
				}
				if (!string.IsNullOrEmpty(SettingsManager.CommunityAccessToken))
				{
					list.Add(SettingsManager.CommunityAccessToken);
				}
				DialogsManager.ShowDialog(null, new ListSelectionDialog(LanguageControl.Get(new string[]
				{
					base.GetType().Name,
					"Filter"
				}), list, 60f, (object item) => this.GetFilterDisplayName(item), delegate(object item)
				{
					this.m_filter = item;
					this.m_isOwn = (this.GetFilterDisplayName(item) == "只看自己");
					this.PopulateList(null, true);
				}));
			}
			if (this.m_downloadButton.IsClicked && communityContentEntry != null)
			{
				this.DownloadEntry(communityContentEntry);
			}
			if (this.m_actionButton.IsClicked && communityContentEntry != null)
			{
				if (this.m_order == CommunityContentScreen.Order.ByHide || this.m_isOwn)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(base.GetType().Name, 26), communityContentEntry.Name, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton button)
					{
						if (button == MessageDialogButton.Button1)
						{
							CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(this.GetType().Name, 2), false, false);
							DialogsManager.ShowDialog(null, busyDialog);
							CommunityContentManager.DeleteFile(communityContentEntry.Index, busyDialog.Progress, delegate(byte[] data)
							{
								DialogsManager.HideDialog(busyDialog);
								this.m_listPanel.RemoveItem(communityContentEntry);
								JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
								string msg2 = (result[0].ToString() == "200") ? (LanguageControl.Get(this.GetType().Name, 27) + communityContentEntry.Name) : result[1].ToString();
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.GetType().Name, 20), msg2, LanguageControl.Ok, null, null));
							}, delegate(Exception e)
							{
								DialogsManager.HideDialog(busyDialog);
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
							});
						}
					}));
				}
				else if (communityContentEntry.Boutique == 0)
				{
					DialogsManager.ShowDialog(null, new TextBoxDialog(LanguageControl.Get(base.GetType().Name, 18), "5", 4, delegate(string s)
					{
						if (!string.IsNullOrEmpty(s))
						{
							int boutique = 5;
							try
							{
								boutique = int.Parse(s);
							}
							catch
							{
							}
							CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(this.GetType().Name, 2), false, false);
							DialogsManager.ShowDialog(null, busyDialog);
							CommunityContentManager.UpdateBoutique(communityContentEntry.Type.ToString(), communityContentEntry.Index, boutique, busyDialog.Progress, delegate(byte[] data)
							{
								DialogsManager.HideDialog(busyDialog);
								this.m_order = CommunityContentScreen.Order.ByBoutique;
								this.PopulateList(null, true);
								JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
								string msg2 = (result[0].ToString() == "200") ? (LanguageControl.Get(this.GetType().Name, 19) + communityContentEntry.Name) : result[1].ToString();
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.GetType().Name, 20), msg2, LanguageControl.Ok, null, null));
							}, delegate(Exception e)
							{
								DialogsManager.HideDialog(busyDialog);
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
							});
						}
					}));
				}
				else
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(base.GetType().Name, 21), communityContentEntry.Name, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton button)
					{
						if (button == MessageDialogButton.Button1)
						{
							CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(this.GetType().Name, 2), false, false);
							DialogsManager.ShowDialog(null, busyDialog);
							CommunityContentManager.UpdateBoutique(communityContentEntry.Type.ToString(), communityContentEntry.Index, 0, busyDialog.Progress, delegate(byte[] data)
							{
								DialogsManager.HideDialog(busyDialog);
								this.PopulateList(null, true);
								JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
								string msg2 = (result[0].ToString() == "200") ? (LanguageControl.Get(this.GetType().Name, 22) + communityContentEntry.Name) : result[1].ToString();
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.GetType().Name, 20), msg2, LanguageControl.Ok, null, null));
							}, delegate(Exception e)
							{
								DialogsManager.HideDialog(busyDialog);
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
							});
						}
					}));
				}
			}
			if (this.m_action2Button.IsClicked && communityContentEntry != null)
			{
				CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(base.GetType().Name, 2), false, false);
				DialogsManager.ShowDialog(null, busyDialog);
				int isShow = (communityContentEntry.IsShow + 1) % 2;
				string sucessMsg = (isShow == 1) ? LanguageControl.Get(base.GetType().Name, 28) : LanguageControl.Get(base.GetType().Name, 29);
				CommunityContentManager.UpdateHidePara(communityContentEntry.Index, isShow, busyDialog.Progress, delegate(byte[] data)
				{
					DialogsManager.HideDialog(busyDialog);
					if (!this.m_isOwn)
					{
						this.m_listPanel.RemoveItem(communityContentEntry);
					}
					else
					{
						this.PopulateList(null, true);
					}
					JsonObject result = (JsonObject)WebManager.JsonFromBytes(data);
					string msg2 = (result[0].ToString() == "200") ? (sucessMsg + communityContentEntry.Name) : result[1].ToString();
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.GetType().Name, 20), msg2, LanguageControl.Ok, null, null));
				}, delegate(Exception e)
				{
					DialogsManager.HideDialog(busyDialog);
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, e.Message, LanguageControl.Ok, null, null));
				});
			}
			this.m_action3Button.Text = "申精";
			if (this.m_action3Button.IsClicked)
			{
				string msg = "如果你觉得你的作品足够优秀，\n可以申请加入精品区，让更多人看到。\n加精作品将会是社区认证的作品，是有机会上游戏公告推广的。\n\n具体申精方式\n请加[SC中文社区存档交流群(745540296)]了解。\n同时，如果你对某个作品有异议，\n也可加群举报，本群会受理作品归属问题，守护玩家的劳动成果！\n";
				DialogsManager.ShowDialog(null, new MessageDialog("作品如何申精？", msg, LanguageControl.Ok, null, null));
			}
			if (this.m_searchTypeButton.IsClicked)
			{
				if (this.m_isAdmin)
				{
					if (this.m_searchType == CommunityContentScreen.SearchType.ByName)
					{
						this.m_searchType = CommunityContentScreen.SearchType.ByAuthor;
					}
					else if (this.m_searchType == CommunityContentScreen.SearchType.ByAuthor)
					{
						this.m_searchType = CommunityContentScreen.SearchType.ByUserId;
					}
					else if (this.m_searchType == CommunityContentScreen.SearchType.ByUserId)
					{
						this.m_searchType = CommunityContentScreen.SearchType.ByName;
					}
				}
				else if (this.m_searchType == CommunityContentScreen.SearchType.ByName)
				{
					this.m_searchType = CommunityContentScreen.SearchType.ByAuthor;
				}
				else if (this.m_searchType == CommunityContentScreen.SearchType.ByAuthor)
				{
					this.m_searchType = CommunityContentScreen.SearchType.ByName;
				}
				else if (this.m_searchType == CommunityContentScreen.SearchType.ByUserId)
				{
					this.m_searchType = CommunityContentScreen.SearchType.ByName;
				}
			}
			if (this.m_moreOptionsButton.IsClicked)
			{
				if (this.m_provider.IsLoggedIn)
				{
					string info = string.IsNullOrEmpty(SettingsManager.ScpboxUserInfo) ? "暂无用户信息" : SettingsManager.ScpboxUserInfo;
					DialogsManager.ShowDialog(null, new MessageDialog("账号已登录,是否登出?", info, LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton button)
					{
						if (button == MessageDialogButton.Button1)
						{
							this.m_provider.Logout();
						}
					}));
				}
				else
				{
					ExternalContentManager.ShowLoginUiIfNeeded(this.m_provider, false, delegate
					{
					});
				}
			}
			if (this.m_moreLink != null && this.m_moreLink.IsClicked)
			{
				this.PopulateList((string)this.m_moreLink.Tag, false);
			}
			if (base.Input.Back || this.Children.Find<BevelledButtonWidget>("TopBar.Back", true).IsClicked)
			{
				ScreensManager.SwitchScreen("Content", Array.Empty<object>());
			}
			if (base.Input.Hold != null && base.Input.HoldTime > 2f && base.Input.Hold.Value.Y < 20f)
			{
				this.m_contentExpiryTime = 0.0;
				Task.Delay(250).Wait();
			}
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0006599C File Offset: 0x00063B9C
		public void PopulateList(string cursor, bool force = false)
		{
			string text = string.Empty;
			if (SettingsManager.CommunityContentMode == CommunityContentMode.Strict)
			{
				text = "1";
			}
			if (SettingsManager.CommunityContentMode == CommunityContentMode.Normal)
			{
				text = "0";
			}
			string text2 = (this.m_filter is string) ? ((string)this.m_filter) : string.Empty;
			string text3 = (this.m_filter is ExternalContentType) ? LanguageControl.Get(new string[]
			{
				base.GetType().Name,
				this.m_filter.ToString()
			}) : string.Empty;
			string text4 = this.m_order.ToString();
			string cacheKey = string.Concat(new string[]
			{
				text2,
				"\n",
				text3,
				"\n",
				text4,
				"\n",
				text,
				"\n",
				this.m_inputKey.Text
			});
			this.m_moreLink = null;
			if (string.IsNullOrEmpty(cursor) && !force)
			{
				this.m_listPanel.ClearItems();
				this.m_listPanel.ScrollPosition = 0f;
				IEnumerable<object> value;
				if (this.m_contentExpiryTime != 0.0 && Time.RealTime < this.m_contentExpiryTime && this.m_itemsCache.TryGetValue(cacheKey, out value))
				{
					foreach (object item in value)
					{
						this.m_listPanel.AddItem(item);
					}
					return;
				}
			}
			if (force)
			{
				this.m_listPanel.ClearItems();
			}
			CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(base.GetType().Name, 2), false, false);
			DialogsManager.ShowDialog(null, busyDialog);
			CommunityContentManager.List(cursor, text2, text3, text, text4, this.m_inputKey.Text, this.m_searchType.ToString(), busyDialog.Progress, delegate(List<CommunityContentEntry> list, string nextCursor)
			{
				DialogsManager.HideDialog(busyDialog);
				this.m_contentExpiryTime = Time.RealTime + 300.0;
				while (this.m_listPanel.Items.Count > 0 && !(this.m_listPanel.Items[this.m_listPanel.Items.Count - 1] is CommunityContentEntry))
				{
					this.m_listPanel.RemoveItemAt(this.m_listPanel.Items.Count - 1);
				}
				using (List<CommunityContentEntry>.Enumerator enumerator2 = list.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						CommunityContentEntry item2 = enumerator2.Current;
						this.m_listPanel.AddItem(item2);
						if (item2.Icon == null && !string.IsNullOrEmpty(item2.IconSrc))
						{
							WebManager.Get(item2.IconSrc, null, null, new CancellableProgress(), delegate(byte[] data)
							{
								Dispatcher.Dispatch(delegate
								{
									if (data.Length != 0)
									{
										try
										{
											Texture2D texture = Texture2D.Load(Image.Load(new MemoryStream(data), ImageFileFormat.Png), 1);
											item2.Icon = texture;
											if (item2.IconInstance != null)
											{
												item2.IconInstance.Subtexture = new Subtexture(texture, Vector2.Zero, Vector2.One);
											}
										}
										catch (Exception)
										{
										}
									}
								}, false);
							}, delegate(Exception e)
							{
							});
						}
						else if (item2.IconInstance != null)
						{
							item2.IconInstance.Subtexture = new Subtexture(item2.Icon, Vector2.Zero, Vector2.One);
						}
					}
				}
				if (list.Count > 0 && !string.IsNullOrEmpty(nextCursor))
				{
					this.m_listPanel.AddItem(nextCursor);
				}
				this.m_itemsCache[cacheKey] = new List<object>(this.m_listPanel.Items);
			}, delegate(Exception error)
			{
				DialogsManager.HideDialog(busyDialog);
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, error.Message, LanguageControl.Ok, null, null));
			});
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00065BCC File Offset: 0x00063DCC
		public void DownloadEntry(CommunityContentEntry entry)
		{
			string userId = (UserManager.ActiveUser != null) ? UserManager.ActiveUser.UniqueId : string.Empty;
			CancellableBusyDialog busyDialog = new CancellableBusyDialog(string.Format(LanguageControl.Get(base.GetType().Name, 1), entry.Name), false, false);
			DialogsManager.ShowDialog(null, busyDialog);
			CommunityContentManager.Download(entry.Address, entry.Name, entry.Type, userId, busyDialog.Progress, delegate
			{
				DialogsManager.HideDialog(busyDialog);
			}, delegate(Exception error)
			{
				DialogsManager.HideDialog(busyDialog);
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, error.Message, LanguageControl.Ok, null, null));
			});
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00065C68 File Offset: 0x00063E68
		public void DeleteEntry(CommunityContentEntry entry)
		{
			if (UserManager.ActiveUser != null)
			{
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(base.GetType().Name, 4), LanguageControl.Get(base.GetType().Name, 5), LanguageControl.Yes, LanguageControl.No, delegate(MessageDialogButton button)
				{
					if (button == MessageDialogButton.Button1)
					{
						CancellableBusyDialog busyDialog = new CancellableBusyDialog(string.Format(LanguageControl.Get(this.GetType().Name, 3), entry.Name), false, false);
						DialogsManager.ShowDialog(null, busyDialog);
						CommunityContentManager.Delete(entry.Address, UserManager.ActiveUser.UniqueId, busyDialog.Progress, delegate
						{
							DialogsManager.HideDialog(busyDialog);
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(this.GetType().Name, 6), LanguageControl.Get(this.GetType().Name, 7), LanguageControl.Ok, null, null));
						}, delegate(Exception error)
						{
							DialogsManager.HideDialog(busyDialog);
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Error, error.Message, LanguageControl.Ok, null, null));
						});
					}
				}));
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00065CD4 File Offset: 0x00063ED4
		public string GetFilterDisplayName(object filter)
		{
			if (filter is string)
			{
				if (!string.IsNullOrEmpty((string)filter))
				{
					return LanguageControl.Get(typeof(CommunityContentScreen).Name, 8);
				}
				return LanguageControl.Get(typeof(CommunityContentScreen).Name, 9);
			}
			else
			{
				if (filter is ExternalContentType)
				{
					return ExternalContentManager.GetEntryTypeDescription((ExternalContentType)filter);
				}
				throw new InvalidOperationException(LanguageControl.Get(typeof(CommunityContentScreen).Name, 10));
			}
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00065D54 File Offset: 0x00063F54
		public string GetOrderDisplayName(CommunityContentScreen.Order order)
		{
			switch (order)
			{
			case CommunityContentScreen.Order.ByRank:
				if (!this.m_isCNLanguageType)
				{
					return "ByRank";
				}
				return "评分最高";
			case CommunityContentScreen.Order.ByTime:
				if (!this.m_isCNLanguageType)
				{
					return "ByTime";
				}
				return "最新发布";
			case CommunityContentScreen.Order.ByBoutique:
				if (!this.m_isCNLanguageType)
				{
					return "ByBoutique";
				}
				return "精品推荐";
			case CommunityContentScreen.Order.ByHide:
				if (!this.m_isCNLanguageType)
				{
					return "ByHide";
				}
				return "尚未发布";
			default:
				throw new InvalidOperationException(LanguageControl.Get(typeof(CommunityContentScreen).Name, 13));
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00065DE4 File Offset: 0x00063FE4
		public string GetSearchTypeDisplayName(CommunityContentScreen.SearchType searchType)
		{
			switch (searchType)
			{
			case CommunityContentScreen.SearchType.ByName:
				if (!this.m_isCNLanguageType)
				{
					return "Name";
				}
				return "资源名";
			case CommunityContentScreen.SearchType.ByAuthor:
				if (!this.m_isCNLanguageType)
				{
					return "User";
				}
				return "用户名";
			case CommunityContentScreen.SearchType.ByUserId:
				if (!this.m_isCNLanguageType)
				{
					return "UID";
				}
				return "用户ID";
			default:
				return "null";
			}
		}

		// Token: 0x040005DA RID: 1498
		public ListPanelWidget m_listPanel;

		// Token: 0x040005DB RID: 1499
		public LinkWidget m_moreLink;

		// Token: 0x040005DC RID: 1500
		public LabelWidget m_orderLabel;

		// Token: 0x040005DD RID: 1501
		public ButtonWidget m_changeOrderButton;

		// Token: 0x040005DE RID: 1502
		public LabelWidget m_filterLabel;

		// Token: 0x040005DF RID: 1503
		public ButtonWidget m_changeFilterButton;

		// Token: 0x040005E0 RID: 1504
		public ButtonWidget m_downloadButton;

		// Token: 0x040005E1 RID: 1505
		public ButtonWidget m_actionButton;

		// Token: 0x040005E2 RID: 1506
		public ButtonWidget m_action2Button;

		// Token: 0x040005E3 RID: 1507
		public ButtonWidget m_action3Button;

		// Token: 0x040005E4 RID: 1508
		public ButtonWidget m_moreOptionsButton;

		// Token: 0x040005E5 RID: 1509
		public ButtonWidget m_searchKey;

		// Token: 0x040005E6 RID: 1510
		public ButtonWidget m_searchTypeButton;

		// Token: 0x040005E7 RID: 1511
		public TextBoxWidget m_inputKey;

		// Token: 0x040005E8 RID: 1512
		public LabelWidget m_placeHolder;

		// Token: 0x040005E9 RID: 1513
		public object m_filter;

		// Token: 0x040005EA RID: 1514
		public CommunityContentScreen.Order m_order;

		// Token: 0x040005EB RID: 1515
		public CommunityContentScreen.SearchType m_searchType;

		// Token: 0x040005EC RID: 1516
		public double m_contentExpiryTime;

		// Token: 0x040005ED RID: 1517
		public bool m_isOwn;

		// Token: 0x040005EE RID: 1518
		public bool m_isAdmin;

		// Token: 0x040005EF RID: 1519
		public bool m_isCNLanguageType;

		// Token: 0x040005F0 RID: 1520
		public Dictionary<string, IEnumerable<object>> m_itemsCache = new Dictionary<string, IEnumerable<object>>();

		// Token: 0x040005F1 RID: 1521
		public SchubExternalContentProvider m_provider;

		// Token: 0x02000578 RID: 1400
		public enum Order
		{
			// Token: 0x04001E69 RID: 7785
			ByRank,
			// Token: 0x04001E6A RID: 7786
			ByTime,
			// Token: 0x04001E6B RID: 7787
			ByBoutique,
			// Token: 0x04001E6C RID: 7788
			ByHide
		}

		// Token: 0x02000579 RID: 1401
		public enum SearchType
		{
			// Token: 0x04001E6E RID: 7790
			ByName,
			// Token: 0x04001E6F RID: 7791
			ByAuthor,
			// Token: 0x04001E70 RID: 7792
			ByUserId
		}
	}
}
