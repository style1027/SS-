using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using Game;

// Token: 0x02000004 RID: 4
public class ModsManageContentScreen : Screen
{
	// Token: 0x06000030 RID: 48 RVA: 0x000046AC File Offset: 0x000028AC
	public ModsManageContentScreen()
	{
		this.m_androidSystem = (Environment.CurrentDirectory == "/");
		if (this.m_androidSystem)
		{
			this.m_uninstallPath = this.m_uninstallPath.Replace("app:", "android:/SurvivalCraft2.4_Net");
			this.m_installPath = this.m_installPath.Replace("app:", "android:/SurvivalCraft2.4_Net");
			this.m_androidDataPathEnterEnabled = true;
			try
			{
				Storage.ListFileNames(this.m_androidDataPath);
			}
			catch
			{
				this.m_androidDataPathEnterEnabled = false;
			}
		}
		this.m_updatable = true;
		XElement node = ContentManager.Get<XElement>("Screens/ModsManageContentScreen", null);
		base.LoadContents(this, node);
		this.m_modsContentList = this.Children.Find<ListPanelWidget>("ModsContentList", true);
		this.m_topBarLabel = this.Children.Find<LabelWidget>("TopBar.Label", true);
		this.m_modsContentLabel = this.Children.Find<LabelWidget>("ModsContentLabel", true);
		this.m_actionButton = this.Children.Find<BevelledButtonWidget>("ActionButton", true);
		this.m_actionButton2 = this.Children.Find<BevelledButtonWidget>("ActionButton2", true);
		this.m_actionButton3 = this.Children.Find<BevelledButtonWidget>("ActionButton3", true);
		this.m_uninstallFilterButton = this.Children.Find<BevelledButtonWidget>("UninstallFilter", true);
		this.m_installFilterButton = this.Children.Find<BevelledButtonWidget>("InstallFilter", true);
		this.m_upDirectoryButton = this.Children.Find<BevelledButtonWidget>("UpDirectory", true);
		this.m_topBarLabel.Text = LanguageControl.Get(ModsManageContentScreen.fName, 1);
		this.m_uninstallFilterButton.Text = LanguageControl.Get(ModsManageContentScreen.fName, 44);
		this.m_installFilterButton.Text = LanguageControl.Get(ModsManageContentScreen.fName, 45);
		this.m_firstEnterScreen = false;
		this.m_actionButton3.Text = LanguageControl.Get(ModsManageContentScreen.fName, 73);
		this.m_modsContentList.ItemWidgetFactory = delegate(object item)
		{
			ModsManageContentScreen.ModItem modItem = (ModsManageContentScreen.ModItem)item;
			XElement node2 = ContentManager.Get<XElement>("Widgets/ExternalContentItem", null);
			ContainerWidget containerWidget = (ContainerWidget)Widget.LoadWidget(this, node2, null);
			string details = LanguageControl.Get(ModsManageContentScreen.fName, 2);
			Color color = Color.White;
			if (this.m_latestScanModList.Contains(modItem.Name))
			{
				color = Color.Green;
			}
			if (modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
			{
				if (modItem.ModInfo == null)
				{
					details = LanguageControl.Get(ModsManageContentScreen.fName, 68);
					color = Color.Red;
				}
				else
				{
					details = string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 3), modItem.ModInfo.Version, modItem.ModInfo.Author, MathUtils.Round((float)(modItem.ExternalContentEntry.Size / 1000L)));
				}
			}
			containerWidget.Children.Find<LabelWidget>("ExternalContentItem.Text", true).Text = modItem.Name;
			containerWidget.Children.Find<LabelWidget>("ExternalContentItem.Text", true).Color = color;
			containerWidget.Children.Find<LabelWidget>("ExternalContentItem.Details", true).Text = details;
			RectangleWidget iconWidget = containerWidget.Children.Find<RectangleWidget>("ExternalContentItem.Icon", true);
			iconWidget.Subtexture = modItem.Subtexture;
			iconWidget.Size = new Vector2(50f, 50f);
			iconWidget.Margin = new Vector2(10f, 10f);
			return containerWidget;
		};
		ListPanelWidget modsContentList = this.m_modsContentList;
		modsContentList.ItemClicked = (Action<object>)Delegate.Combine(modsContentList.ItemClicked, new Action<object>(delegate(object item)
		{
			if (item != null && this.m_modsContentList.SelectedItem == item)
			{
				ModsManageContentScreen.ModItem modItem = (ModsManageContentScreen.ModItem)item;
				if (modItem.ExternalContentEntry.Type == ExternalContentType.Directory && modItem.ExternalContentEntry.Path != this.m_installPath)
				{
					try
					{
						if (modItem.ExternalContentEntry.Path != this.m_androidDataPath)
						{
							this.SetPath(modItem.ExternalContentEntry.Path);
							this.UpdateListWithBusyDialog(false);
						}
						else
						{
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 71), LanguageControl.Get(ModsManageContentScreen.fName, 72) + this.m_androidDataPath, LanguageControl.Ok, null, null));
						}
						return;
					}
					catch
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), LanguageControl.Get(ModsManageContentScreen.fName, 5) + "\n" + modItem.ExternalContentEntry.Path, LanguageControl.Ok, null, null));
						return;
					}
				}
				if (modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
				{
					if (this.m_filter == ModsManageContentScreen.StateFilter.UninstallState)
					{
						string title;
						string modDescription;
						if (modItem.ModInfo != null)
						{
							title = modItem.ModInfo.Name;
							modDescription = string.Concat(new string[]
							{
								LanguageControl.Get(ModsManageContentScreen.fName, 6),
								modItem.ModInfo.Description,
								"\n",
								LanguageControl.Get(ModsManageContentScreen.fName, 7),
								modItem.ModInfo.PackageName,
								"，",
								LanguageControl.Get(ModsManageContentScreen.fName, 8)
							});
						}
						else
						{
							title = LanguageControl.Get(ModsManageContentScreen.fName, 8);
							modDescription = LanguageControl.Get(ModsManageContentScreen.fName, 69);
						}
						DialogsManager.ShowDialog(null, new MessageDialog(title, modDescription, LanguageControl.Get(ModsManageContentScreen.fName, 9), LanguageControl.Get(ModsManageContentScreen.fName, 10), delegate(MessageDialogButton result)
						{
							if (result == MessageDialogButton.Button1)
							{
								Storage.DeleteFile(modItem.ExternalContentEntry.Path);
								this.UpdateListWithBusyDialog(false);
							}
						}));
						return;
					}
					if (modItem.ModInfo == null)
					{
						return;
					}
					string modDescription2 = string.Concat(new string[]
					{
						LanguageControl.Get(ModsManageContentScreen.fName, 6),
						modItem.ModInfo.Description,
						"\n",
						LanguageControl.Get(ModsManageContentScreen.fName, 7),
						modItem.ModInfo.PackageName
					});
					DialogsManager.ShowDialog(null, new MessageDialog(modItem.ModInfo.Name, modDescription2, LanguageControl.Get(ModsManageContentScreen.fName, 60), LanguageControl.Get(ModsManageContentScreen.fName, 10), delegate(MessageDialogButton result)
					{
						if (result == MessageDialogButton.Button1)
						{
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 61), null, LanguageControl.Ok, null, null));
						}
					}));
				}
			}
		}));
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00004998 File Offset: 0x00002B98
	public override void Enter(object[] parameters)
	{
		CommunityContentManager.IsAdmin(new CancellableProgress(), delegate(bool isAdmin)
		{
			this.m_isAdmin = isAdmin;
		}, delegate(Exception e)
		{
		});
		if (!Storage.DirectoryExists(this.m_uninstallPath))
		{
			Storage.CreateDirectory(this.m_uninstallPath);
		}
		BusyDialog busyDialog = new BusyDialog(LanguageControl.Get(ModsManageContentScreen.fName, 26), LanguageControl.Get(ModsManageContentScreen.fName, 32));
		DialogsManager.ShowDialog(null, busyDialog);
		foreach (string commonPath in this.m_commonPaths)
		{
			if ((this.m_androidSystem && commonPath.StartsWith("android:")) || (!this.m_androidSystem && !commonPath.StartsWith("android:")))
			{
				this.AddCommonPath(commonPath);
			}
		}
		string commonPathsFile = Storage.CombinePaths(new string[]
		{
			this.m_uninstallPath,
			"CommonPaths.txt"
		});
		if (Storage.FileExists(commonPathsFile))
		{
			Stream stream = Storage.OpenFile(commonPathsFile, OpenFileMode.Read);
			StreamReader streamReader = new StreamReader(stream);
			string line;
			while ((line = streamReader.ReadLine()) != null)
			{
				this.AddCommonPath(line.Replace("\n", "").Replace("\r", ""));
			}
			stream.Dispose();
		}
		if (!this.m_firstEnterScreen)
		{
			this.m_firstEnterScreen = true;
			string explanation = "";
			if (this.m_androidSystem && !this.m_androidDataPathEnterEnabled)
			{
				explanation = explanation + LanguageControl.Get(ModsManageContentScreen.fName, 46) + "\n\n";
			}
			explanation += LanguageControl.Get(ModsManageContentScreen.fName, 47);
			if (this.m_commonPathList.Count > 0)
			{
				explanation = explanation + "\n\n" + LanguageControl.Get(ModsManageContentScreen.fName, 48);
				for (int i = 0; i < this.m_commonPathList.Count; i++)
				{
					explanation = string.Concat(new string[]
					{
						explanation,
						"\n",
						(i + 1).ToString(),
						". ",
						this.m_commonPathList[i]
					});
				}
				explanation = explanation + "\n\n" + LanguageControl.Get(ModsManageContentScreen.fName, 12);
			}
			DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 14), explanation, LanguageControl.Get(ModsManageContentScreen.fName, 15), null, null));
		}
		Task.Run(delegate()
		{
			this.FastScanModFile(false);
			this.SetPath(this.m_installPath);
			this.m_filter = ModsManageContentScreen.StateFilter.InstallState;
			this.UpdateList(false);
			this.SetPath(this.m_uninstallPath);
			this.m_filter = ModsManageContentScreen.StateFilter.UninstallState;
			this.UpdateList(false);
			this.m_updatable = true;
			this.m_firstEnterInstallScreen = false;
			Dispatcher.Dispatch(delegate
			{
				foreach (ModInfo modInfo in this.m_installModInfo)
				{
					this.m_lastInstallModInfo.Add(modInfo);
				}
				if (parameters.Length != 0 && (bool)parameters[0])
				{
					this.SetPath(this.m_installPath);
					this.m_filter = ModsManageContentScreen.StateFilter.InstallState;
					this.UpdateList(false);
				}
				this.UpdateList(true);
				DialogsManager.HideDialog(busyDialog);
			}, false);
		});
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00004C28 File Offset: 0x00002E28
	public override void Leave()
	{
		this.m_modsContentList.ClearItems();
		this.m_installModInfo.Clear();
		this.m_lastInstallModInfo.Clear();
		this.m_uninstallModList.Clear();
		this.m_installModList.Clear();
		this.m_scanFailPaths.Clear();
		this.m_latestScanModList.Clear();
		if (!Storage.DirectoryExists(this.m_uninstallPath))
		{
			Storage.CreateDirectory(this.m_uninstallPath);
		}
		string commonPathsFile = Storage.CombinePaths(new string[]
		{
			this.m_uninstallPath,
			"CommonPaths.txt"
		});
		if (this.m_commonPathList.Count > 0)
		{
			Stream stream = Storage.OpenFile(commonPathsFile, OpenFileMode.Create);
			StreamWriter streamWriter = new StreamWriter(stream);
			foreach (string commonPath in this.m_commonPathList)
			{
				streamWriter.WriteLine(commonPath);
			}
			streamWriter.Flush();
			stream.Dispose();
		}
		this.m_commonPathList.Clear();
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00004D34 File Offset: 0x00002F34
	public override void Update()
	{
		this.m_actionButton3.IsVisible = this.m_isAdmin;
		this.m_uninstallFilterButton.IsChecked = (this.m_filter != ModsManageContentScreen.StateFilter.InstallState);
		this.m_installFilterButton.IsChecked = (this.m_filter == ModsManageContentScreen.StateFilter.InstallState);
		this.m_uninstallFilterButton.Color = ((this.m_filter == ModsManageContentScreen.StateFilter.InstallState) ? Color.White : Color.Green);
		this.m_installFilterButton.Color = ((this.m_filter == ModsManageContentScreen.StateFilter.InstallState) ? Color.Green : Color.White);
		this.m_upDirectoryButton.IsVisible = (this.m_filter != ModsManageContentScreen.StateFilter.InstallState);
		if (this.m_filter != ModsManageContentScreen.StateFilter.InstallState)
		{
			this.m_actionButton2.Text = ((this.m_path == this.m_uninstallPath) ? LanguageControl.Get(ModsManageContentScreen.fName, 16) : LanguageControl.Get(ModsManageContentScreen.fName, 17));
		}
		else
		{
			this.m_actionButton2.Text = LanguageControl.Get(ModsManageContentScreen.fName, 63);
		}
		ModsManageContentScreen.ModItem modItem = null;
		if (this.m_modsContentList.SelectedIndex != null)
		{
			modItem = (this.m_modsContentList.Items[this.m_modsContentList.SelectedIndex.Value] as ModsManageContentScreen.ModItem);
		}
		if (modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
		{
			this.m_actionButton.Text = ((this.m_filter == ModsManageContentScreen.StateFilter.InstallState) ? LanguageControl.Get(ModsManageContentScreen.fName, 18) : LanguageControl.Get(ModsManageContentScreen.fName, 19));
			this.m_actionButton.IsEnabled = (modItem.ModInfo != null || this.m_filter == ModsManageContentScreen.StateFilter.InstallState);
			this.m_actionButton2.IsEnabled = (modItem.ModInfo != null || this.m_filter != ModsManageContentScreen.StateFilter.InstallState);
		}
		else if (modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Directory)
		{
			this.m_actionButton.IsEnabled = true;
			this.m_actionButton.Text = LanguageControl.Get(ModsManageContentScreen.fName, 20);
			this.m_actionButton2.IsEnabled = (this.m_filter != ModsManageContentScreen.StateFilter.InstallState);
		}
		else
		{
			this.m_actionButton.Text = LanguageControl.Get(ModsManageContentScreen.fName, 21);
			this.m_actionButton.IsEnabled = false;
			this.m_actionButton2.IsEnabled = (this.m_filter != ModsManageContentScreen.StateFilter.InstallState);
		}
		if (this.m_actionButton.IsClicked)
		{
			if (modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
			{
				string fileName = Storage.GetFileName(modItem.ExternalContentEntry.Path);
				string installPathName = Storage.CombinePaths(new string[]
				{
					this.m_installPath,
					fileName
				});
				string uninstallPathName = modItem.ExternalContentEntry.Path;
				if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
				{
					string modDescription;
					if (modItem.ModInfo != null)
					{
						modDescription = string.Concat(new string[]
						{
							LanguageControl.Get(ModsManageContentScreen.fName, 6),
							modItem.ModInfo.Description,
							"\n",
							LanguageControl.Get(ModsManageContentScreen.fName, 7),
							modItem.ModInfo.PackageName,
							"，",
							LanguageControl.Get(ModsManageContentScreen.fName, 8)
						});
					}
					else
					{
						modDescription = LanguageControl.Get(ModsManageContentScreen.fName, 70);
					}
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 49), modDescription, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton result)
					{
						if (result == MessageDialogButton.Button1)
						{
							try
							{
								Storage.DeleteFile(installPathName);
								this.UpdateListWithBusyDialog(false);
								this.m_updatable = false;
							}
							catch (Exception e)
							{
								DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 50), LanguageControl.Get(ModsManageContentScreen.fName, 51) + e.Message, LanguageControl.Get(new string[]
								{
									"Usual",
									"ok"
								}), null, null));
							}
						}
					}));
				}
				else
				{
					ModInfo samePackmModInfo = null;
					foreach (ModInfo modInfo in this.m_installModInfo)
					{
						if (modInfo.PackageName == modItem.ModInfo.PackageName)
						{
							samePackmModInfo = modInfo;
						}
					}
					if (!Storage.FileExists(installPathName) && samePackmModInfo == null)
					{
						Storage.CopyFile(uninstallPathName, installPathName);
						this.m_installModInfo.Add(modItem.ModInfo);
						this.m_installModList.Add(modItem);
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 23), fileName, LanguageControl.Get(new string[]
						{
							"Usual",
							"ok"
						}), null, null));
					}
					else if (samePackmModInfo != null)
					{
						if (samePackmModInfo.Version == modItem.ModInfo.Version)
						{
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 52), LanguageControl.Get(ModsManageContentScreen.fName, 53), LanguageControl.Get(new string[]
							{
								"Usual",
								"ok"
							}), null, null));
						}
						else
						{
							string tips = string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 54), modItem.ModInfo.Version, samePackmModInfo.Version);
							DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 55), tips, LanguageControl.Ok, LanguageControl.Cancel, delegate(MessageDialogButton result)
							{
								if (result == MessageDialogButton.Button1)
								{
									foreach (ModsManageContentScreen.ModItem modItem3 in this.m_installModList)
									{
										if (modItem3.ModInfo.PackageName == samePackmModInfo.PackageName)
										{
											try
											{
												Storage.DeleteFile(modItem3.ExternalContentEntry.Path);
												Storage.CopyFile(uninstallPathName, installPathName);
												this.m_updatable = true;
												break;
											}
											catch (Exception e)
											{
												DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 56), LanguageControl.Get(ModsManageContentScreen.fName, 51) + e.Message, LanguageControl.Get(new string[]
												{
													"Usual",
													"ok"
												}), null, null));
												break;
											}
										}
									}
								}
							}));
						}
					}
					else if (Storage.FileExists(installPathName))
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 24), fileName + LanguageControl.Get(ModsManageContentScreen.fName, 57), LanguageControl.Get(new string[]
						{
							"Usual",
							"ok"
						}), null, null));
					}
				}
			}
			else if (modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Directory)
			{
				CancellableBusyDialog busyDialog = new CancellableBusyDialog(LanguageControl.Get(ModsManageContentScreen.fName, 26), true, false);
				this.ReadyForScan(busyDialog);
				Task.Run(delegate()
				{
					string scanPath = modItem.ExternalContentEntry.Path;
					int allCount = this.ScanModFile(scanPath, busyDialog);
					DialogsManager.HideDialog(busyDialog);
					if (allCount == 0)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), LanguageControl.Get(ModsManageContentScreen.fName, 33), LanguageControl.Get(ModsManageContentScreen.fName, 10), null, null));
						return;
					}
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 28), string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 29), allCount), LanguageControl.Get(ModsManageContentScreen.fName, 30), LanguageControl.Get(ModsManageContentScreen.fName, 31), delegate(MessageDialogButton result)
					{
						if (result == MessageDialogButton.Button1)
						{
							this.SetPath(this.m_uninstallPath);
							this.UpdateListWithBusyDialog(false);
						}
					}));
				});
			}
		}
		if (this.m_actionButton2.IsClicked)
		{
			if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
			{
				if (modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
				{
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 64), LanguageControl.Get(ModsManageContentScreen.fName, 65), LanguageControl.Get(ModsManageContentScreen.fName, 63), LanguageControl.Cancel, delegate(MessageDialogButton result)
					{
						if (result == MessageDialogButton.Button1)
						{
							try
							{
								if (ModsManageContentScreen.StrengtheningMod(modItem.ExternalContentEntry.Path))
								{
									Storage.DeleteFile(modItem.ExternalContentEntry.Path);
									this.UpdateListWithBusyDialog(false);
								}
								else
								{
									DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), LanguageControl.Get(ModsManageContentScreen.fName, 66), LanguageControl.Ok, null, null));
								}
							}
							catch (Exception e)
							{
								ContainerWidget parentWidget = null;
								string largeMessage = LanguageControl.Get(ModsManageContentScreen.fName, 4);
								string str = LanguageControl.Get(ModsManageContentScreen.fName, 67);
								Exception ex = e;
								DialogsManager.ShowDialog(parentWidget, new MessageDialog(largeMessage, str + ((ex != null) ? ex.ToString() : null), LanguageControl.Ok, null, null));
							}
						}
					}));
				}
			}
			else if (this.m_path == this.m_uninstallPath)
			{
				if (this.m_cancellableBusyDialog != null)
				{
					DialogsManager.ShowDialog(null, this.m_cancellableBusyDialog);
					return;
				}
				this.m_cancellableBusyDialog = new CancellableBusyDialog(LanguageControl.Get(ModsManageContentScreen.fName, 26), LanguageControl.Get(ModsManageContentScreen.fName, 62), true);
				this.ReadyForScan(this.m_cancellableBusyDialog);
				Task.Run(delegate()
				{
					string scanPath;
					if (this.m_androidSystem)
					{
						scanPath = "android:";
					}
					else
					{
						string systemPath2 = Storage.GetSystemPath(this.m_path);
						systemPath2 = systemPath2.Replace("\\", "/");
						int index2 = systemPath2.IndexOf('/');
						scanPath = "system:" + systemPath2.Substring(0, index2) + "/";
					}
					int allCount = this.ScanModFile(scanPath, this.m_cancellableBusyDialog);
					DialogsManager.HideDialog(this.m_cancellableBusyDialog);
					this.m_cancellableBusyDialog = null;
					if (allCount == 0)
					{
						string tips2 = LanguageControl.Get(ModsManageContentScreen.fName, 33);
						if (this.m_scanFailPaths.Count > 0)
						{
							tips2 = tips2 + "\n\n" + LanguageControl.Get(ModsManageContentScreen.fName, 58) + "\n";
							foreach (string p in this.m_scanFailPaths)
							{
								tips2 = tips2 + p + "\n";
							}
						}
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), tips2, LanguageControl.Get(ModsManageContentScreen.fName, 10), null, null));
						return;
					}
					string tips3 = string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 35), allCount);
					if (this.m_scanFailPaths.Count > 0)
					{
						tips3 = tips3 + "\n\n" + LanguageControl.Get(ModsManageContentScreen.fName, 58) + "\n";
						foreach (string p2 in this.m_scanFailPaths)
						{
							tips3 = tips3 + p2 + "\n";
						}
					}
					if (ScreensManager.CurrentScreen == this)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 28), tips3, LanguageControl.Get(ModsManageContentScreen.fName, 30), null, delegate(MessageDialogButton result)
						{
							this.SetPath(this.m_uninstallPath);
							this.UpdateListWithBusyDialog(false);
						}));
						return;
					}
					DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 28), tips3, LanguageControl.Ok, null, null));
				});
			}
			else
			{
				this.SetPath(this.m_uninstallPath);
				this.UpdateListWithBusyDialog(false);
			}
		}
		if (this.m_uninstallFilterButton.IsClicked && this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
		{
			this.m_filter = ModsManageContentScreen.StateFilter.UninstallState;
			this.SetPath(this.m_uninstallPath);
			this.UpdateList(true);
		}
		if (this.m_installFilterButton.IsClicked && this.m_filter != ModsManageContentScreen.StateFilter.InstallState)
		{
			this.m_latestScanModList.Clear();
			this.m_filter = ModsManageContentScreen.StateFilter.InstallState;
			this.SetPath(this.m_installPath);
			if (!this.m_firstEnterInstallScreen)
			{
				this.m_firstEnterInstallScreen = true;
				this.m_updatable = true;
			}
			this.UpdateList(true);
		}
		if (this.m_actionButton3.IsClicked && modItem != null && modItem.ExternalContentEntry.Type == ExternalContentType.Mod)
		{
			Stream stream = Storage.OpenFile(modItem.ExternalContentEntry.Path, OpenFileMode.ReadWrite);
			if (stream == null)
			{
				return;
			}
			Stream stream2 = ModsManageContentScreen.GetDecipherStream(stream);
			FileStream fileStream = new FileStream(Storage.GetSystemPath("app:/ModsCache") + "/Original.netmod", FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
			byte[] buff = new byte[stream2.Length];
			stream2.Read(buff, 0, buff.Length);
			fileStream.Write(buff, 0, buff.Length);
			fileStream.Flush();
			fileStream.Dispose();
			stream.Dispose();
			stream2.Dispose();
			DialogsManager.ShowDialog(null, new MessageDialog("操作成功", Storage.GetSystemPath("app:/ModsCache") + "/Original.netmod", LanguageControl.Ok, null, null));
		}
		if (this.m_upDirectoryButton.IsClicked)
		{
			string directory = Storage.GetDirectoryName(this.m_path);
			if (this.m_path != "android:" && this.m_path != "app:")
			{
				if (directory.StartsWith("system:") && !directory.Contains("/"))
				{
					directory += "/";
				}
				this.SetPath(directory);
				this.UpdateListWithBusyDialog(false);
			}
			else if (this.m_path == "app:")
			{
				string systemPath = Storage.GetSystemPath(this.m_path);
				systemPath = systemPath.Replace("\\", "/");
				int index = systemPath.LastIndexOf('/');
				directory = "system:" + systemPath.Substring(0, index);
				this.SetPath(directory);
				this.UpdateListWithBusyDialog(false);
			}
		}
		if (base.Input.Back || base.Input.Cancel || this.Children.Find<ButtonWidget>("TopBar.Back", true).IsClicked)
		{
			if (this.InstallModChange())
			{
				DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), LanguageControl.Get(ModsManageContentScreen.fName, 38), LanguageControl.Get(ModsManageContentScreen.fName, 39), LanguageControl.Get(ModsManageContentScreen.fName, 31), delegate(MessageDialogButton result)
				{
					if (result == MessageDialogButton.Button1)
					{
						Environment.Exit(0);
					}
					if (result == MessageDialogButton.Button2)
					{
						ScreensManager.SwitchScreen("Content", Array.Empty<object>());
					}
				}));
				return;
			}
			ScreensManager.SwitchScreen(ScreensManager.PreviousScreen, Array.Empty<object>());
		}
	}

	// Token: 0x06000034 RID: 52 RVA: 0x000057FC File Offset: 0x000039FC
	public void UpdateListWithBusyDialog(bool fast = false)
	{
		BusyDialog busyDialog = new BusyDialog(LanguageControl.Get(ModsManageContentScreen.fName, 43), null);
		DialogsManager.ShowDialog(null, busyDialog);
		Task.Run(delegate()
		{
			this.UpdateList(fast);
			Dispatcher.Dispatch(delegate
			{
				this.UpdateList(true);
				DialogsManager.HideDialog(busyDialog);
			}, false);
		});
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00005854 File Offset: 0x00003A54
	public void UpdateList(bool fast = false)
	{
		this.m_modsContentLabel.Text = LanguageControl.Get(ModsManageContentScreen.fName, 40) + this.SetPathText(this.m_path);
		if (!fast || this.m_updatable)
		{
			this.SetModItemList();
			if (fast)
			{
				this.m_updatable = false;
			}
		}
		this.m_modsContentList.ClearItems();
		if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
		{
			using (List<ModsManageContentScreen.ModItem>.Enumerator enumerator = this.m_installModList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					ModsManageContentScreen.ModItem modItem = enumerator.Current;
					this.m_modsContentList.AddItem(modItem);
				}
				return;
			}
		}
		foreach (ModsManageContentScreen.ModItem modItem2 in this.m_uninstallModList)
		{
			this.m_modsContentList.AddItem(modItem2);
		}
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0000594C File Offset: 0x00003B4C
	public void SetModItemList()
	{
		this.m_updatable = true;
		if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
		{
			this.m_installModInfo.Clear();
			this.m_installModList.Clear();
		}
		else
		{
			this.m_uninstallModList.Clear();
		}
		try
		{
			IEnumerable<string> fileNameList = Storage.ListFileNames(this.m_path);
			foreach (string fileName in fileNameList)
			{
				string extension = Storage.GetExtension(fileName);
				if (!string.IsNullOrEmpty(extension) && extension.ToLower() == ".netmod")
				{
					ModsManageContentScreen.ModItem modItem = this.GetModItem(fileName, false);
					if (modItem != null && (modItem.ModInfo == null || !string.IsNullOrEmpty(modItem.ModInfo.PackageName)))
					{
						if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
						{
							if (modItem.ModInfo != null)
							{
								this.m_installModInfo.Add(modItem.ModInfo);
							}
							this.m_installModList.Add(modItem);
						}
						else
						{
							this.m_uninstallModList.Add(modItem);
						}
					}
				}
			}
			IEnumerable<string> directoryNameList = Storage.ListDirectoryNames(this.m_path);
			foreach (string directoryName in directoryNameList)
			{
				ModsManageContentScreen.ModItem modItem2 = this.GetModItem(directoryName, true);
				if (this.m_filter == ModsManageContentScreen.StateFilter.InstallState)
				{
					this.m_installModList.Add(modItem2);
				}
				else
				{
					this.m_uninstallModList.Add(modItem2);
				}
			}
		}
		catch (Exception e)
		{
			Log.Warning("SetModItemList:" + e.Message);
		}
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00005B20 File Offset: 0x00003D20
	public void ReadyForScan(CancellableBusyDialog busyDialog)
	{
		this.m_cancelScan = false;
		this.m_scanFailPaths.Clear();
		this.m_count = 0;
		DialogsManager.ShowDialog(null, busyDialog);
		busyDialog.ShowProgressMessage = false;
		busyDialog.Progress.Cancelled += delegate()
		{
			this.m_cancelScan = true;
		};
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00005B60 File Offset: 0x00003D60
	public int ScanModFile(string path, CancellableBusyDialog busyDialog = null)
	{
		string validPath = path;
		if (this.m_cancelScan)
		{
			return this.m_count;
		}
		try
		{
			string systemPath = Storage.GetSystemPath(path);
			if (systemPath != Storage.GetSystemPath(this.m_uninstallPath))
			{
				foreach (string fileName in Storage.ListFileNames(validPath))
				{
					if (this.m_cancelScan)
					{
						return this.m_count;
					}
					if (validPath.EndsWith("/"))
					{
						validPath = path.Substring(0, validPath.Length - 1);
					}
					if (busyDialog != null)
					{
						string showName = validPath;
						if (validPath.Length > 40)
						{
							showName = validPath.Substring(0, 40) + "...";
						}
						busyDialog.SmallMessage = string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 59) + showName, this.m_count);
					}
					string extension = Storage.GetExtension(fileName);
					if (!string.IsNullOrEmpty(extension) && extension.ToLower() == ".netmod")
					{
						string pathName = Storage.CombinePaths(new string[]
						{
							validPath,
							fileName
						});
						Stream stream = null;
						ModInfo modInfo = null;
						try
						{
							stream = Storage.OpenFile(pathName, OpenFileMode.Read);
							stream = ModsManageContentScreen.GetDecipherStream(stream);
							ZipArchive zipArchive = ZipArchive.Open(stream, false);
							foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.ReadCentralDir())
							{
								if (zipArchiveEntry.FilenameInZip == "modinfo.json")
								{
									MemoryStream memoryStream = new MemoryStream();
									zipArchive.ExtractFile(zipArchiveEntry, memoryStream);
									memoryStream.Position = 0L;
									modInfo = ModsManager.DeserializeJson<ModInfo>(ModsManager.StreamToString(memoryStream));
									memoryStream.Dispose();
									break;
								}
							}
							stream.Dispose();
						}
						catch
						{
						}
						if (stream != null && (modInfo == null || !string.IsNullOrEmpty(modInfo.PackageName)))
						{
							string uninstallPathName = Storage.CombinePaths(new string[]
							{
								this.m_uninstallPath,
								fileName
							});
							if (!Storage.FileExists(uninstallPathName))
							{
								Storage.CopyFile(pathName, uninstallPathName);
								if (systemPath != Storage.GetSystemPath(this.m_installPath))
								{
									Storage.DeleteFile(pathName);
								}
								this.AddCommonPath(validPath);
								if (modInfo != null)
								{
									this.m_latestScanModList.Add(fileName);
									this.m_count++;
								}
							}
							if (stream != null)
							{
								stream.Close();
							}
						}
					}
				}
			}
			foreach (string directory in Storage.ListDirectoryNames(path))
			{
				if (this.m_cancelScan)
				{
					return this.m_count;
				}
				if (validPath.EndsWith("/"))
				{
					validPath = path.Substring(0, validPath.Length - 1);
				}
				string subPath = Storage.CombinePaths(new string[]
				{
					validPath,
					directory
				});
				this.ScanModFile(subPath, busyDialog);
			}
		}
		catch
		{
			this.m_scanFailPaths.Add(validPath);
		}
		return this.m_count;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00005ED4 File Offset: 0x000040D4
	public int FastScanModFile(bool showTips = true)
	{
		int allCount = 0;
		foreach (string commonPath in this.m_commonPathList)
		{
			if ((this.m_androidSystem && commonPath.StartsWith("android:")) || (!this.m_androidSystem && !commonPath.StartsWith("android:")))
			{
				try
				{
					if (Storage.DirectoryExists(commonPath))
					{
						this.m_count = 0;
						int sucesssCount = this.ScanModFile(commonPath, null);
						allCount += sucesssCount;
					}
				}
				catch
				{
					if (showTips)
					{
						DialogsManager.ShowDialog(null, new MessageDialog(LanguageControl.Get(ModsManageContentScreen.fName, 4), string.Format(LanguageControl.Get(ModsManageContentScreen.fName, 41), commonPath), LanguageControl.Get(ModsManageContentScreen.fName, 15), null, null));
					}
				}
			}
		}
		return allCount;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00005FBC File Offset: 0x000041BC
	public ModsManageContentScreen.ModItem GetModItem(string fileName, bool IsDirectory)
	{
		ModsManageContentScreen.ModItem modItem = new ModsManageContentScreen.ModItem();
		string pathName = Storage.CombinePaths(new string[]
		{
			this.m_path,
			fileName
		});
		modItem.Name = fileName;
		modItem.Subtexture = ExternalContentManager.GetEntryTypeIcon(IsDirectory ? ExternalContentType.Directory : ExternalContentType.Mod);
		modItem.ExternalContentEntry = new ExternalContentEntry
		{
			Type = (IsDirectory ? ExternalContentType.Directory : ExternalContentType.Mod),
			Path = pathName,
			Size = (IsDirectory ? 0L : Storage.GetFileSize(pathName)),
			Time = Storage.GetFileLastWriteTime(pathName)
		};
		if (IsDirectory)
		{
			return modItem;
		}
		Stream stream = Storage.OpenFile(pathName, OpenFileMode.Read);
		try
		{
			stream = ModsManageContentScreen.GetDecipherStream(stream);
			ZipArchive zipArchive = ZipArchive.Open(stream, false);
			foreach (ZipArchiveEntry zipArchiveEntry in zipArchive.ReadCentralDir())
			{
				if (zipArchiveEntry.FilenameInZip == "icon.png")
				{
					MemoryStream memoryStream = new MemoryStream();
					zipArchive.ExtractFile(zipArchiveEntry, memoryStream);
					memoryStream.Position = 0L;
					modItem.Subtexture = new Subtexture(Texture2D.Load(memoryStream, false, 1), Vector2.Zero, Vector2.One);
					memoryStream.Dispose();
				}
				else if (zipArchiveEntry.FilenameInZip == "modinfo.json")
				{
					MemoryStream memoryStream2 = new MemoryStream();
					zipArchive.ExtractFile(zipArchiveEntry, memoryStream2);
					memoryStream2.Position = 0L;
					modItem.ModInfo = ModsManager.DeserializeJson<ModInfo>(ModsManager.StreamToString(memoryStream2));
					memoryStream2.Dispose();
				}
			}
		}
		catch (Exception)
		{
			modItem = null;
		}
		finally
		{
			stream.Dispose();
		}
		return modItem;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00006164 File Offset: 0x00004364
	public bool InstallModChange()
	{
		bool IsChange = false;
		if (this.m_installModInfo.Count != this.m_lastInstallModInfo.Count)
		{
			return true;
		}
		foreach (ModInfo modInfo in this.m_installModInfo)
		{
			if (!this.m_lastInstallModInfo.Contains(modInfo))
			{
				IsChange = true;
				break;
			}
		}
		return IsChange;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x000061E0 File Offset: 0x000043E0
	public void SetPath(string path)
	{
		path = path.Replace("\\", "/");
		if (path != this.m_path)
		{
			this.m_lastPath = this.m_path;
			this.m_path = path;
		}
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00006218 File Offset: 0x00004418
	public string SetPathText(string path)
	{
		string newText = Storage.GetSystemPath(path);
		string[] arPath = path.Split(new char[]
		{
			'/'
		});
		if (arPath.Length > 5)
		{
			newText = string.Concat(new string[]
			{
				".../",
				arPath[arPath.Length - 3],
				"/",
				arPath[arPath.Length - 2],
				"/",
				arPath[arPath.Length - 1]
			});
		}
		return newText;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00006287 File Offset: 0x00004487
	public void AddCommonPath(string path)
	{
		if (!this.m_commonPathList.Contains(path) && !string.IsNullOrEmpty(path))
		{
			this.m_commonPathList.Add(path);
		}
	}

	// Token: 0x0600003F RID: 63 RVA: 0x000062AC File Offset: 0x000044AC
	private static Stream GetDecipherStream(Stream stream)
	{
		MemoryStream keepOpenStream = new MemoryStream();
		byte[] buff = new byte[stream.Length];
		stream.Read(buff, 0, buff.Length);
		byte[] hc = Encoding.UTF8.GetBytes(ModsManageContentScreen.HeadingCode);
		bool decipher = true;
		for (int i = 0; i < hc.Length; i++)
		{
			if (hc[i] != buff[i])
			{
				decipher = false;
				break;
			}
		}
		byte[] hc2 = Encoding.UTF8.GetBytes(ModsManageContentScreen.HeadingCode2);
		bool decipher2 = true;
		for (int j = 0; j < hc2.Length; j++)
		{
			if (hc2[j] != buff[j])
			{
				decipher2 = false;
				break;
			}
		}
		if (decipher)
		{
			byte[] buff2 = new byte[buff.Length - hc.Length];
			for (int k = 0; k < buff2.Length; k++)
			{
				buff2[k] = buff[buff.Length - 1 - k];
			}
			keepOpenStream.Write(buff2, 0, buff2.Length);
			keepOpenStream.Flush();
		}
		else if (decipher2)
		{
			byte[] buff3 = new byte[buff.Length - hc2.Length];
			int l = 0;
			int t = 0;
			int m = (buff3.Length + 1) / 2;
			for (int n = 0; n < buff3.Length; n++)
			{
				if (n % 2 == 0)
				{
					buff3[n] = buff[hc2.Length + l];
					l++;
				}
				else
				{
					buff3[n] = buff[hc2.Length + m + t];
					t++;
				}
			}
			keepOpenStream.Write(buff3, 0, buff3.Length);
			keepOpenStream.Flush();
		}
		else
		{
			stream.Position = 0L;
			stream.CopyTo(keepOpenStream);
		}
		stream.Dispose();
		keepOpenStream.Position = 0L;
		return keepOpenStream;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00006428 File Offset: 0x00004628
	private static bool StrengtheningMod(string path)
	{
		Stream stream = Storage.OpenFile(path, OpenFileMode.Read);
		byte[] buff = new byte[stream.Length];
		stream.Read(buff, 0, buff.Length);
		byte[] hc = Encoding.UTF8.GetBytes(ModsManageContentScreen.HeadingCode);
		bool decipher = true;
		for (int i = 0; i < hc.Length; i++)
		{
			if (hc[i] != buff[i])
			{
				decipher = false;
				break;
			}
		}
		byte[] hc2 = Encoding.UTF8.GetBytes(ModsManageContentScreen.HeadingCode2);
		bool decipher2 = true;
		for (int j = 0; j < hc2.Length; j++)
		{
			if (hc2[j] != buff[j])
			{
				decipher2 = false;
				break;
			}
		}
		if (decipher || decipher2)
		{
			return false;
		}
		byte[] buff2 = new byte[buff.Length + hc2.Length];
		int k = 0;
		int l = hc2.Length;
		for (int m = 0; m < hc2.Length; m++)
		{
			buff2[m] = hc2[m];
		}
		for (int n = 0; n < buff.Length; n++)
		{
			if (n % 2 == 0)
			{
				buff2[k + l] = buff[n];
				k++;
			}
		}
		k = 0;
		l = hc2.Length + (buff.Length + 1) / 2;
		for (int i2 = 0; i2 < buff.Length; i2++)
		{
			if (i2 % 2 != 0)
			{
				buff2[k + l] = buff[i2];
				k++;
			}
		}
		string newPath = string.Format("{0}({1}).netmod", path.Substring(0, path.LastIndexOf('.')), LanguageControl.Get(ModsManageContentScreen.fName, 63));
		FileStream fileStream = new FileStream(Storage.GetSystemPath(newPath), FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);
		fileStream.Write(buff2, 0, buff2.Length);
		fileStream.Flush();
		stream.Dispose();
		fileStream.Dispose();
		return true;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x000065BC File Offset: 0x000047BC
	public void UpdateModFromCommunity(ModInfo modInfo)
	{
	}

	// Token: 0x0400002D RID: 45
	public static string fName = "ModsManageContentScreen";

	// Token: 0x0400002E RID: 46
	public static string HeadingCode = "有头有脸天才少年,耍猴表演敢为人先";

	// Token: 0x0400002F RID: 47
	public static string HeadingCode2 = "修改他人mod请获得原作者授权，否则小心出名！";

	// Token: 0x04000030 RID: 48
	public ListPanelWidget m_modsContentList;

	// Token: 0x04000031 RID: 49
	public LabelWidget m_topBarLabel;

	// Token: 0x04000032 RID: 50
	public LabelWidget m_modsContentLabel;

	// Token: 0x04000033 RID: 51
	public ButtonWidget m_actionButton;

	// Token: 0x04000034 RID: 52
	public ButtonWidget m_actionButton2;

	// Token: 0x04000035 RID: 53
	public ButtonWidget m_actionButton3;

	// Token: 0x04000036 RID: 54
	public ButtonWidget m_uninstallFilterButton;

	// Token: 0x04000037 RID: 55
	public ButtonWidget m_installFilterButton;

	// Token: 0x04000038 RID: 56
	public ButtonWidget m_upDirectoryButton;

	// Token: 0x04000039 RID: 57
	public ModsManageContentScreen.StateFilter m_filter;

	// Token: 0x0400003A RID: 58
	public List<ModsManageContentScreen.ModItem> m_installModList = new List<ModsManageContentScreen.ModItem>();

	// Token: 0x0400003B RID: 59
	public List<ModsManageContentScreen.ModItem> m_uninstallModList = new List<ModsManageContentScreen.ModItem>();

	// Token: 0x0400003C RID: 60
	public List<ModInfo> m_installModInfo = new List<ModInfo>();

	// Token: 0x0400003D RID: 61
	public List<ModInfo> m_lastInstallModInfo = new List<ModInfo>();

	// Token: 0x0400003E RID: 62
	public List<string> m_latestScanModList = new List<string>();

	// Token: 0x0400003F RID: 63
	public int m_count;

	// Token: 0x04000040 RID: 64
	public bool m_androidSystem;

	// Token: 0x04000041 RID: 65
	public bool m_androidDataPathEnterEnabled;

	// Token: 0x04000042 RID: 66
	public string m_androidDataPath = "android:/Android/data";

	// Token: 0x04000043 RID: 67
	public string m_path;

	// Token: 0x04000044 RID: 68
	public string m_lastPath;

	// Token: 0x04000045 RID: 69
	public string m_uninstallPath = "app:/ModsCache";

	// Token: 0x04000046 RID: 70
	public string m_installPath = "app:/NetMods";

	// Token: 0x04000047 RID: 71
	public bool m_updatable;

	// Token: 0x04000048 RID: 72
	public bool m_firstEnterInstallScreen;

	// Token: 0x04000049 RID: 73
	public bool m_firstEnterScreen;

	// Token: 0x0400004A RID: 74
	public bool m_cancelScan;

	// Token: 0x0400004B RID: 75
	public List<string> m_scanFailPaths = new List<string>();

	// Token: 0x0400004C RID: 76
	public CancellableBusyDialog m_cancellableBusyDialog;

	// Token: 0x0400004D RID: 77
	public List<string> m_commonPathList = new List<string>();

	// Token: 0x0400004E RID: 78
	public bool m_isAdmin;

	// Token: 0x0400004F RID: 79
	public string[] m_commonPaths = new string[]
	{
		"android:/Download",
		"android:/Android/data/com.tencent.mobileqq/Tencent/QQfile_recv",
		"android:/Android/data/com.tencent.tim/Tencent/TIMfile_recv",
		"android:tencent/TIMfile_recv",
		"android:tencent/QQfile_recv",
		"android:/Quark/Download",
		"android:/BaiduNetdisk",
		"android:/UCDownloads",
		"android:/baidu/searchbox/downloads",
		"android:/SurvivalCraft2.4_Net/NetMods"
	};

	// Token: 0x020004C4 RID: 1220
	public enum StateFilter
	{
		// Token: 0x04001C0F RID: 7183
		UninstallState,
		// Token: 0x04001C10 RID: 7184
		InstallState
	}

	// Token: 0x020004C5 RID: 1221
	public class ModItem
	{
		// Token: 0x060029F3 RID: 10739 RVA: 0x00154496 File Offset: 0x00152696
		public ModItem()
		{
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x0015449E File Offset: 0x0015269E
		public ModItem(string Name, ModInfo ModInfo, ExternalContentEntry ExternalContentEntry, Subtexture Subtexture)
		{
			this.Name = Name;
			this.ModInfo = ModInfo;
			this.ExternalContentEntry = ExternalContentEntry;
			this.Subtexture = Subtexture;
		}

		// Token: 0x04001C11 RID: 7185
		public string Name;

		// Token: 0x04001C12 RID: 7186
		public ModInfo ModInfo;

		// Token: 0x04001C13 RID: 7187
		public ExternalContentEntry ExternalContentEntry;

		// Token: 0x04001C14 RID: 7188
		public Subtexture Subtexture;
	}
}
