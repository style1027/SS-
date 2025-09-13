using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;

namespace Game
{
	// Token: 0x0200033C RID: 828
	public class CreateRoomDialog : Dialog
	{
		// Token: 0x06001B58 RID: 7000 RVA: 0x000FBE38 File Offset: 0x000FA038
		public CreateRoomDialog()
		{
			XElement node = ContentManager.Get<XElement>("Dialogs/CreateRoomDialog", null);
			base.LoadContents(this, node);
			this.m_worldsListWidget = this.Children.Find<ListPanelWidget>("CreateRoom.WorldsList", true);
			this.m_worldCountLabel = this.Children.Find<LabelWidget>("CreateRoom.WorldCountLabel", true);
			this.m_newWorldButton = this.Children.Find<ButtonWidget>("CreateRoom.NewWorldButton", true);
			this.m_createButton = this.Children.Find<ButtonWidget>("CreateRoom.CreateButton", true);
			this.m_cancelButton = this.Children.Find<ButtonWidget>("CreateRoom.CancelButton", true);
			this.m_worldsListWidget.ItemWidgetFactory = new Func<object, Widget>(this.CreateWorldWidget);
			ListPanelWidget worldsListWidget = this.m_worldsListWidget;
			worldsListWidget.ItemClicked = (Action<object>)Delegate.Combine(worldsListWidget.ItemClicked, new Action<object>(this.OnWorldClicked));
			this.LoadWorldsList();
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000FBF18 File Offset: 0x000FA118
		private void LoadWorldsList()
		{
			BusyDialog busyDialog = new BusyDialog("正在加载世界列表...", null);
			DialogsManager.ShowDialog(this, busyDialog);
			Task.Run(delegate()
			{
				WorldInfo selectedItem = (WorldInfo)this.m_worldsListWidget.SelectedItem;
				WorldsManager.UpdateWorldsList();
				List<WorldInfo> worldInfos = new List<WorldInfo>(WorldsManager.WorldInfos);
				worldInfos.Sort((WorldInfo w1, WorldInfo w2) => DateTime.Compare(w2.LastSaveTime, w1.LastSaveTime));
				Func<WorldInfo, bool> <>9__3;
				Dispatcher.Dispatch(delegate
				{
					this.m_worldsListWidget.ClearItems();
					IEnumerable<WorldInfo> worldInfos;
					foreach (WorldInfo worldInfo in worldInfos)
					{
						this.m_worldsListWidget.AddItem(worldInfo);
					}
					if (selectedItem != null)
					{
						ListPanelWidget worldsListWidget = this.m_worldsListWidget;
						worldInfos = worldInfos;
						Func<WorldInfo, bool> predicate;
						if ((predicate = <>9__3) == null)
						{
							predicate = (<>9__3 = ((WorldInfo wi) => wi.DirectoryName == selectedItem.DirectoryName));
						}
						worldsListWidget.SelectedItem = worldInfos.FirstOrDefault(predicate);
					}
					this.UpdateWorldCountLabel();
					DialogsManager.HideDialog(busyDialog);
				}, false);
			});
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000FBF64 File Offset: 0x000FA164
		private Widget CreateWorldWidget(object item)
		{
			WorldInfo worldInfo = (WorldInfo)item;
			XElement node = ContentManager.Get<XElement>("Widgets/SavedWorldItem", null);
			ContainerWidget containerWidget = (ContainerWidget)Widget.LoadWidget(this, node, null);
			containerWidget.Children.Find<LabelWidget>("WorldItem.Name", true).Text = worldInfo.WorldSettings.Name;
			LabelWidget detailsLabel = containerWidget.Children.Find<LabelWidget>("WorldItem.Details", true);
			detailsLabel.Text = string.Format("{0} | {1} | {2}", LanguageControl.Get(new string[]
			{
				"GameMode",
				worldInfo.WorldSettings.GameMode.ToString()
			}), LanguageControl.Get(new string[]
			{
				"EnvironmentBehaviorMode",
				worldInfo.WorldSettings.EnvironmentBehaviorMode.ToString()
			}), DataSizeFormatter.Format(worldInfo.Size));
			if (worldInfo.SerializationVersion != VersionsManager.SerializationVersion)
			{
				detailsLabel.Text = detailsLabel.Text + " | " + (string.IsNullOrEmpty(worldInfo.SerializationVersion) ? LanguageControl.GetContentWidgets("Usual", "Unknown") : ("(" + worldInfo.SerializationVersion + ")"));
			}
			return containerWidget;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x000FC094 File Offset: 0x000FA294
		private void OnWorldClicked(object item)
		{
			this.m_createButton.IsEnabled = (item != null);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x000FC0A8 File Offset: 0x000FA2A8
		private void UpdateWorldCountLabel()
		{
			this.m_worldCountLabel.Text = string.Format("世界列表 ({0}):", this.m_worldsListWidget.Items.Count);
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000FC0E4 File Offset: 0x000FA2E4
		public override void Update()
		{
			if (this.m_worldsListWidget.SelectedItem != null && WorldsManager.WorldInfos.IndexOf((WorldInfo)this.m_worldsListWidget.SelectedItem) < 0)
			{
				this.m_worldsListWidget.SelectedItem = null;
				this.m_createButton.IsEnabled = false;
			}
			if (this.m_cancelButton.IsClicked || base.Input.Cancel)
			{
				DialogsManager.HideDialog(this);
				return;
			}
			if (this.m_newWorldButton.IsClicked)
			{
				this.OnNewWorldClicked();
				return;
			}
			if (this.m_createButton.IsClicked)
			{
				this.OnCreateRoomClicked();
			}
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x000FC180 File Offset: 0x000FA380
		private void OnNewWorldClicked()
		{
			if (WorldsManager.WorldInfos.Count >= PlayScreen.MaxWorlds)
			{
				DialogsManager.ShowDialog(this, new MessageDialog("提示", string.Format("世界数量已达到上限 ({0})", PlayScreen.MaxWorlds), "确定", null, null));
				return;
			}
			DialogsManager.HideDialog(this);
			ScreensManager.SwitchScreen("NewWorld", Array.Empty<object>());
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000FC1E4 File Offset: 0x000FA3E4
		private void OnCreateRoomClicked()
		{
			WorldInfo selectedWorld = (WorldInfo)this.m_worldsListWidget.SelectedItem;
			if (selectedWorld != null)
			{
				DialogsManager.HideDialog(this);
				RoomSettingsScreen roomSettingsScreen = ScreensManager.FindScreen<RoomSettingsScreen>("RoomSettings");
				if (roomSettingsScreen != null)
				{
					roomSettingsScreen.Initialize(selectedWorld);
					ScreensManager.SwitchScreen("RoomSettings", Array.Empty<object>());
				}
			}
		}

		// Token: 0x0400132C RID: 4908
		private ListPanelWidget m_worldsListWidget;

		// Token: 0x0400132D RID: 4909
		private LabelWidget m_worldCountLabel;

		// Token: 0x0400132E RID: 4910
		private ButtonWidget m_newWorldButton;

		// Token: 0x0400132F RID: 4911
		private ButtonWidget m_createButton;

		// Token: 0x04001330 RID: 4912
		private ButtonWidget m_cancelButton;
	}
}
