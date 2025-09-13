using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game;

// Token: 0x02000005 RID: 5
public class ManageContentScreen : Screen
{
	// Token: 0x06000046 RID: 70 RVA: 0x00006A40 File Offset: 0x00004C40
	public ManageContentScreen()
	{
		XElement node = ContentManager.Get<XElement>("Screens/ManageContentScreen", null);
		base.LoadContents(this, node);
		this.m_contentList = this.Children.Find<ListPanelWidget>("ContentList", true);
		this.m_deleteButton = this.Children.Find<ButtonWidget>("DeleteButton", true);
		this.m_uploadButton = this.Children.Find<ButtonWidget>("UploadButton", true);
		this.m_changeFilterButton = this.Children.Find<ButtonWidget>("ChangeFilter", true);
		this.m_filterLabel = this.Children.Find<LabelWidget>("Filter", true);
		this.m_contentList.ItemWidgetFactory = delegate(object obj)
		{
			ManageContentScreen.ListItem listItem = (ManageContentScreen.ListItem)obj;
			ContainerWidget containerWidget;
			if (listItem.Type == ExternalContentType.BlocksTexture)
			{
				XElement node2 = ContentManager.Get<XElement>("Widgets/BlocksTextureItem", null);
				containerWidget = (ContainerWidget)Widget.LoadWidget(this, node2, null);
				RectangleWidget rectangleWidget = containerWidget.Children.Find<RectangleWidget>("BlocksTextureItem.Icon", true);
				LabelWidget labelWidget = containerWidget.Children.Find<LabelWidget>("BlocksTextureItem.Text", true);
				LabelWidget labelWidget2 = containerWidget.Children.Find<LabelWidget>("BlocksTextureItem.Details", true);
				Texture2D texture = this.m_blocksTexturesCache.GetTexture(listItem.Name);
				BlocksTexturesManager.GetCreationDate(listItem.Name);
				rectangleWidget.Subtexture = new Subtexture(texture, Vector2.Zero, Vector2.One);
				labelWidget.Text = listItem.DisplayName;
				labelWidget2.Text = string.Format(LanguageControl.Get(ManageContentScreen.fName, 1), texture.Width, texture.Height);
				if (!listItem.IsBuiltIn)
				{
					LabelWidget labelWidget7 = labelWidget2;
					labelWidget7.Text += string.Format(" | {0:dd MMM yyyy HH:mm}", listItem.CreationTime.ToLocalTime());
					if (listItem.UseCount > 0)
					{
						LabelWidget labelWidget8 = labelWidget2;
						labelWidget8.Text += string.Format(LanguageControl.Get(ManageContentScreen.fName, 2), listItem.UseCount);
					}
				}
			}
			else
			{
				if (listItem.Type != ExternalContentType.CharacterSkin)
				{
					if (listItem.Type == ExternalContentType.FurniturePack)
					{
						XElement node3 = ContentManager.Get<XElement>("Widgets/FurniturePackItem", null);
						containerWidget = (ContainerWidget)Widget.LoadWidget(this, node3, null);
						LabelWidget labelWidget3 = containerWidget.Children.Find<LabelWidget>("FurniturePackItem.Text", true);
						LabelWidget labelWidget4 = containerWidget.Children.Find<LabelWidget>("FurniturePackItem.Details", true);
						labelWidget3.Text = listItem.DisplayName;
						try
						{
							List<FurnitureDesign> designs = FurniturePacksManager.LoadFurniturePack(null, listItem.Name);
							labelWidget4.Text = string.Format(LanguageControl.Get(ManageContentScreen.fName, 3), FurnitureDesign.ListChains(designs).Count);
							if (string.IsNullOrEmpty(listItem.Name))
							{
								return containerWidget;
							}
							LabelWidget labelWidget9 = labelWidget4;
							labelWidget9.Text += string.Format(" | {0:dd MMM yyyy HH:mm}", listItem.CreationTime.ToLocalTime());
							return containerWidget;
						}
						catch (Exception ex)
						{
							labelWidget4.Text = labelWidget4.Text + LanguageControl.Get(new string[]
							{
								"Usual",
								"error"
							}) + ex.Message;
							return containerWidget;
						}
					}
					throw new InvalidOperationException(LanguageControl.Get(ManageContentScreen.fName, 10));
				}
				XElement node4 = ContentManager.Get<XElement>("Widgets/CharacterSkinItem", null);
				containerWidget = (ContainerWidget)Widget.LoadWidget(this, node4, null);
				PlayerModelWidget playerModelWidget = containerWidget.Children.Find<PlayerModelWidget>("CharacterSkinItem.Model", true);
				LabelWidget labelWidget5 = containerWidget.Children.Find<LabelWidget>("CharacterSkinItem.Text", true);
				LabelWidget labelWidget6 = containerWidget.Children.Find<LabelWidget>("CharacterSkinItem.Details", true);
				Texture2D texture2 = this.m_characterSkinsCache.GetTexture(listItem.Name);
				playerModelWidget.PlayerClass = PlayerClass.Male;
				playerModelWidget.CharacterSkinTexture = texture2;
				labelWidget5.Text = listItem.DisplayName;
				labelWidget6.Text = string.Format(LanguageControl.Get(ManageContentScreen.fName, 4), texture2.Width, texture2.Height);
				if (!listItem.IsBuiltIn)
				{
					LabelWidget labelWidget10 = labelWidget6;
					labelWidget10.Text += string.Format(" | {0:dd MMM yyyy HH:mm}", listItem.CreationTime.ToLocalTime());
					if (listItem.UseCount > 0)
					{
						LabelWidget labelWidget11 = labelWidget6;
						labelWidget11.Text += string.Format(LanguageControl.Get(ManageContentScreen.fName, 2), listItem.UseCount);
					}
				}
			}
			return containerWidget;
		};
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00006B07 File Offset: 0x00004D07
	public override void Enter(object[] parameters)
	{
		this.UpdateList();
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00006B0F File Offset: 0x00004D0F
	public override void Leave()
	{
		this.m_blocksTexturesCache.Clear();
		this.m_characterSkinsCache.Clear();
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00006B28 File Offset: 0x00004D28
	public override void Update()
	{
		ManageContentScreen.ListItem selectedItem = (ManageContentScreen.ListItem)this.m_contentList.SelectedItem;
		this.m_deleteButton.IsEnabled = (selectedItem != null && !selectedItem.IsBuiltIn);
		this.m_uploadButton.IsEnabled = (selectedItem != null && !selectedItem.IsBuiltIn);
		this.m_filterLabel.Text = ManageContentScreen.GetFilterDisplayName(this.m_filter);
		if (this.m_deleteButton.IsClicked)
		{
			string smallMessage = (selectedItem.UseCount <= 0) ? string.Format(LanguageControl.Get(ManageContentScreen.fName, 5), selectedItem.DisplayName) : string.Format(LanguageControl.Get(ManageContentScreen.fName, 6), selectedItem.DisplayName, selectedItem.UseCount);
			DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ManageContentScreen.fName, 9), smallMessage, LanguageControl.Get(new string[]
			{
				"Usual",
				"yes"
			}), LanguageControl.Get(new string[]
			{
				"Usual",
				"no"
			}), delegate(MessageDialogButton button)
			{
				if (button == MessageDialogButton.Button1)
				{
					ExternalContentManager.DeleteExternalContent(selectedItem.Type, selectedItem.Name);
					this.UpdateList();
				}
			}));
		}
		if (this.m_uploadButton.IsClicked)
		{
			ExternalContentManager.ShowUploadUi(selectedItem.Type, selectedItem.Name);
		}
		if (this.m_changeFilterButton.IsClicked)
		{
			List<ExternalContentType> list = new List<ExternalContentType>
			{
				ExternalContentType.Unknown,
				ExternalContentType.BlocksTexture,
				ExternalContentType.CharacterSkin,
				ExternalContentType.FurniturePack
			};
			DialogsManager.ShowDialog(null, new ListSelectionDialog(LanguageControl.Get(ManageContentScreen.fName, 7), list, 60f, (object item) => ManageContentScreen.GetFilterDisplayName((ExternalContentType)item), delegate(object item)
			{
				if ((ExternalContentType)item != this.m_filter)
				{
					this.m_filter = (ExternalContentType)item;
					this.UpdateList();
				}
			}));
		}
		if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
		{
			ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
		}
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00006D58 File Offset: 0x00004F58
	public void UpdateList()
	{
		WorldsManager.UpdateWorldsList();
		List<ManageContentScreen.ListItem> list = new List<ManageContentScreen.ListItem>();
		if (this.m_filter == ExternalContentType.BlocksTexture || this.m_filter == ExternalContentType.Unknown)
		{
			BlocksTexturesManager.UpdateBlocksTexturesList();
			using (ReadOnlyList<string>.Enumerator enumerator = BlocksTexturesManager.BlockTexturesNames.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string name2 = enumerator.Current;
					list.Add(new ManageContentScreen.ListItem
					{
						Name = name2,
						IsBuiltIn = BlocksTexturesManager.IsBuiltIn(name2),
						Type = ExternalContentType.BlocksTexture,
						DisplayName = BlocksTexturesManager.GetDisplayName(name2),
						CreationTime = BlocksTexturesManager.GetCreationDate(name2),
						UseCount = WorldsManager.WorldInfos.Count((WorldInfo wi) => wi.WorldSettings.BlocksTextureName == name2)
					});
				}
			}
		}
		if (this.m_filter == ExternalContentType.CharacterSkin || this.m_filter == ExternalContentType.Unknown)
		{
			CharacterSkinsManager.UpdateCharacterSkinsList();
			using (ReadOnlyList<string>.Enumerator enumerator2 = CharacterSkinsManager.CharacterSkinsNames.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					string name = enumerator2.Current;
					Func<PlayerInfo, bool> <>9__3;
					list.Add(new ManageContentScreen.ListItem
					{
						Name = name,
						IsBuiltIn = CharacterSkinsManager.IsBuiltIn(name),
						Type = ExternalContentType.CharacterSkin,
						DisplayName = CharacterSkinsManager.GetDisplayName(name),
						CreationTime = CharacterSkinsManager.GetCreationDate(name),
						UseCount = WorldsManager.WorldInfos.Count(delegate(WorldInfo wi)
						{
							IEnumerable<PlayerInfo> playerInfos = wi.PlayerInfos;
							Func<PlayerInfo, bool> predicate;
							if ((predicate = <>9__3) == null)
							{
								predicate = (<>9__3 = ((PlayerInfo pi) => pi.CharacterSkinName == name));
							}
							return playerInfos.Any(predicate);
						})
					});
				}
			}
		}
		if (this.m_filter == ExternalContentType.FurniturePack || this.m_filter == ExternalContentType.Unknown)
		{
			FurniturePacksManager.UpdateFurniturePacksList();
			foreach (string furniturePackName in FurniturePacksManager.FurniturePackNames)
			{
				list.Add(new ManageContentScreen.ListItem
				{
					Name = furniturePackName,
					IsBuiltIn = false,
					Type = ExternalContentType.FurniturePack,
					DisplayName = FurniturePacksManager.GetDisplayName(furniturePackName),
					CreationTime = FurniturePacksManager.GetCreationDate(furniturePackName)
				});
			}
		}
		list.Sort(delegate(ManageContentScreen.ListItem o1, ManageContentScreen.ListItem o2)
		{
			if (o1.IsBuiltIn && !o2.IsBuiltIn)
			{
				return -1;
			}
			if (o2.IsBuiltIn && !o1.IsBuiltIn)
			{
				return 1;
			}
			if (string.IsNullOrEmpty(o1.Name) && !string.IsNullOrEmpty(o2.Name))
			{
				return -1;
			}
			if (string.IsNullOrEmpty(o1.Name) || !string.IsNullOrEmpty(o2.Name))
			{
				return string.Compare(o1.DisplayName, o2.DisplayName);
			}
			return 1;
		});
		this.m_contentList.ClearItems();
		foreach (ManageContentScreen.ListItem item in list)
		{
			this.m_contentList.AddItem(item);
		}
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00007034 File Offset: 0x00005234
	public static string GetFilterDisplayName(ExternalContentType filter)
	{
		if (filter == ExternalContentType.Unknown)
		{
			return LanguageControl.Get(ManageContentScreen.fName, 8);
		}
		return ExternalContentManager.GetEntryTypeDescription(filter);
	}

	// Token: 0x04000050 RID: 80
	public static string fName = "ManageContentScreen";

	// Token: 0x04000051 RID: 81
	public ListPanelWidget m_contentList;

	// Token: 0x04000052 RID: 82
	public ButtonWidget m_deleteButton;

	// Token: 0x04000053 RID: 83
	public ButtonWidget m_uploadButton;

	// Token: 0x04000054 RID: 84
	public LabelWidget m_filterLabel;

	// Token: 0x04000055 RID: 85
	public ButtonWidget m_changeFilterButton;

	// Token: 0x04000056 RID: 86
	public BlocksTexturesCache m_blocksTexturesCache = new BlocksTexturesCache();

	// Token: 0x04000057 RID: 87
	public CharacterSkinsCache m_characterSkinsCache = new CharacterSkinsCache();

	// Token: 0x04000058 RID: 88
	public ExternalContentType m_filter;

	// Token: 0x020004CE RID: 1230
	public class ListItem
	{
		// Token: 0x04001C2A RID: 7210
		public ExternalContentType Type;

		// Token: 0x04001C2B RID: 7211
		public bool IsBuiltIn;

		// Token: 0x04001C2C RID: 7212
		public string Name;

		// Token: 0x04001C2D RID: 7213
		public string DisplayName;

		// Token: 0x04001C2E RID: 7214
		public DateTime CreationTime;

		// Token: 0x04001C2F RID: 7215
		public int UseCount;
	}
}
