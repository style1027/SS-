using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x020002D4 RID: 724
	public class FurnitureInventoryPanel : CanvasWidget
	{
		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x000EA7CC File Offset: 0x000E89CC
		// (set) Token: 0x06001911 RID: 6417 RVA: 0x000EA7D4 File Offset: 0x000E89D4
		public SubsystemTerrain SubsystemTerrain { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x000EA7DD File Offset: 0x000E89DD
		// (set) Token: 0x06001913 RID: 6419 RVA: 0x000EA7E5 File Offset: 0x000E89E5
		public SubsystemFurnitureBlockBehavior SubsystemFurnitureBlockBehavior { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x000EA7EE File Offset: 0x000E89EE
		// (set) Token: 0x06001915 RID: 6421 RVA: 0x000EA7F6 File Offset: 0x000E89F6
		public ComponentFurnitureInventory ComponentFurnitureInventory { get; set; }

		// Token: 0x06001916 RID: 6422 RVA: 0x000EA800 File Offset: 0x000E8A00
		public FurnitureInventoryPanel(CreativeInventoryWidget creativeInventoryWidget)
		{
			this.m_creativeInventoryWidget = creativeInventoryWidget;
			this.ComponentFurnitureInventory = creativeInventoryWidget.Entity.FindComponent<ComponentFurnitureInventory>(true);
			this.m_componentPlayer = creativeInventoryWidget.Entity.FindComponent<ComponentPlayer>(true);
			this.SubsystemFurnitureBlockBehavior = this.ComponentFurnitureInventory.Project.FindSubsystem<SubsystemFurnitureBlockBehavior>(true);
			this.SubsystemTerrain = this.ComponentFurnitureInventory.Project.FindSubsystem<SubsystemTerrain>(true);
			XElement node = ContentManager.Get<XElement>("Widgets/FurnitureInventoryPanel", null);
			base.LoadContents(this, node);
			this.m_furnitureSetList = this.Children.Find<ListPanelWidget>("FurnitureSetList", true);
			this.m_inventoryGrid = this.Children.Find<GridPanelWidget>("InventoryGrid", true);
			this.m_addButton = this.Children.Find<ButtonWidget>("AddButton", true);
			this.m_moreButton = this.Children.Find<ButtonWidget>("MoreButton", true);
			for (int i = 0; i < this.m_inventoryGrid.RowsCount; i++)
			{
				for (int j = 0; j < this.m_inventoryGrid.ColumnsCount; j++)
				{
					InventorySlotWidget widget = new InventorySlotWidget();
					this.m_inventoryGrid.Children.Add(widget);
					this.m_inventoryGrid.SetWidgetCell(widget, new Point2(j, i));
				}
			}
			ListPanelWidget furnitureSetList = this.m_furnitureSetList;
			furnitureSetList.ItemWidgetFactory = (Func<object, Widget>)Delegate.Combine(furnitureSetList.ItemWidgetFactory, new Func<object, Widget>((object item) => new FurnitureSetItemWidget(this, (FurnitureSet)item)));
			ListPanelWidget furnitureSetList2 = this.m_furnitureSetList;
			furnitureSetList2.SelectionChanged = (Action)Delegate.Combine(furnitureSetList2.SelectionChanged, new Action(delegate()
			{
				if (!this.m_ignoreSelectionChanged && this.ComponentFurnitureInventory.FurnitureSet != this.m_furnitureSetList.SelectedItem as FurnitureSet)
				{
					this.ComponentFurnitureInventory.PageIndex = 0;
					this.ComponentFurnitureInventory.FurnitureSet = (this.m_furnitureSetList.SelectedItem as FurnitureSet);
					if (this.ComponentFurnitureInventory.FurnitureSet == null)
					{
						this.m_furnitureSetList.SelectedIndex = new int?(0);
					}
					this.AssignInventorySlots();
				}
			}));
			this.m_populateNeeded = true;
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000EA98C File Offset: 0x000E8B8C
		public override void Update()
		{
			if (this.m_populateNeeded)
			{
				this.Populate();
				this.m_populateNeeded = false;
			}
			if (this.ComponentFurnitureInventory.PageIndex != this.m_assignedPage)
			{
				this.AssignInventorySlots();
			}
			this.m_creativeInventoryWidget.PageUpButton.IsEnabled = (this.ComponentFurnitureInventory.PageIndex > 0);
			this.m_creativeInventoryWidget.PageDownButton.IsEnabled = (this.ComponentFurnitureInventory.PageIndex < this.m_pagesCount - 1);
			this.m_creativeInventoryWidget.PageLabel.Text = ((this.m_pagesCount > 0) ? string.Format("{0}/{1}", this.ComponentFurnitureInventory.PageIndex + 1, this.m_pagesCount) : string.Empty);
			this.m_moreButton.IsEnabled = (this.ComponentFurnitureInventory.FurnitureSet != null);
			if (base.Input.Scroll != null)
			{
				Widget widget = base.HitTestGlobal(base.Input.Scroll.Value.XY, null);
				if (widget != null && widget.IsChildWidgetOf(this.m_inventoryGrid))
				{
					this.ComponentFurnitureInventory.PageIndex -= (int)base.Input.Scroll.Value.Z;
				}
			}
			if (this.m_creativeInventoryWidget.PageUpButton.IsClicked)
			{
				ComponentFurnitureInventory componentFurnitureInventory = this.ComponentFurnitureInventory;
				int pageIndex = componentFurnitureInventory.PageIndex - 1;
				componentFurnitureInventory.PageIndex = pageIndex;
			}
			if (this.m_creativeInventoryWidget.PageDownButton.IsClicked)
			{
				ComponentFurnitureInventory componentFurnitureInventory2 = this.ComponentFurnitureInventory;
				int pageIndex = componentFurnitureInventory2.PageIndex + 1;
				componentFurnitureInventory2.PageIndex = pageIndex;
			}
			this.ComponentFurnitureInventory.PageIndex = ((this.m_pagesCount > 0) ? MathUtils.Clamp(this.ComponentFurnitureInventory.PageIndex, 0, this.m_pagesCount - 1) : 0);
			if (this.m_addButton.IsClicked)
			{
				List<Tuple<string, Action>> list = new List<Tuple<string, Action>>
				{
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 6), delegate()
					{
						if (this.SubsystemFurnitureBlockBehavior.FurnitureSets.Count < 32)
						{
							this.NewFurnitureSet();
							return;
						}
						DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 24), LanguageControl.Get(FurnitureInventoryPanel.fName, 25), LanguageControl.Get(new string[]
						{
							"Usual",
							"ok"
						}), null, null));
					}),
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 7), delegate()
					{
						this.ImportFurnitureSet(this.SubsystemTerrain);
					})
				};
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new ListSelectionDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 8), list, 64f, (object t) => ((Tuple<string, Action>)t).Item1, delegate(object t)
				{
					((Tuple<string, Action>)t).Item2();
				}));
			}
			if (this.m_moreButton.IsClicked && this.ComponentFurnitureInventory.FurnitureSet != null)
			{
				List<Tuple<string, Action>> list2 = new List<Tuple<string, Action>>
				{
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 9), delegate()
					{
						this.RenameFurnitureSet();
					}),
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 28), delegate()
					{
						if (this.SubsystemFurnitureBlockBehavior.GetFurnitureSetDesigns(this.ComponentFurnitureInventory.FurnitureSet).Count<FurnitureDesign>() > 0)
						{
							DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(new string[]
							{
								"Usual",
								"warning"
							}), LanguageControl.Get(FurnitureInventoryPanel.fName, 26), LanguageControl.Get(FurnitureInventoryPanel.fName, 27), LanguageControl.Get(FurnitureInventoryPanel.fName, 28), delegate(MessageDialogButton b)
							{
								if (b == MessageDialogButton.Button1)
								{
									this.DeleteFurnitureSet();
								}
							}));
							return;
						}
						this.DeleteFurnitureSet();
					}),
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 11), delegate()
					{
						this.MoveFurnitureSet(-1);
					}),
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 12), delegate()
					{
						this.MoveFurnitureSet(1);
					}),
					new Tuple<string, Action>(LanguageControl.Get(FurnitureInventoryPanel.fName, 13), delegate()
					{
						this.ExportFurnitureSet();
					})
				};
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new ListSelectionDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 14), list2, 64f, (object t) => ((Tuple<string, Action>)t).Item1, delegate(object t)
				{
					((Tuple<string, Action>)t).Item2();
				}));
			}
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x000EAD63 File Offset: 0x000E8F63
		public override void UpdateCeases()
		{
			base.UpdateCeases();
			this.ComponentFurnitureInventory.ClearSlots();
			this.m_populateNeeded = true;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x000EAD7D File Offset: 0x000E8F7D
		public void Invalidate()
		{
			this.m_populateNeeded = true;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x000EAD88 File Offset: 0x000E8F88
		public void Populate()
		{
			this.ComponentFurnitureInventory.FillSlots();
			try
			{
				this.m_ignoreSelectionChanged = true;
				this.m_furnitureSetList.ClearItems();
				this.m_furnitureSetList.AddItem(null);
				foreach (FurnitureSet furnitureSet in this.SubsystemFurnitureBlockBehavior.FurnitureSets)
				{
					this.m_furnitureSetList.AddItem(furnitureSet);
				}
			}
			finally
			{
				this.m_ignoreSelectionChanged = false;
			}
			this.m_furnitureSetList.SelectedItem = this.ComponentFurnitureInventory.FurnitureSet;
			this.AssignInventorySlots();
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000EAE44 File Offset: 0x000E9044
		public void AssignInventorySlots()
		{
			List<int> list = new List<int>();
			for (int i = 0; i < this.ComponentFurnitureInventory.SlotsCount; i++)
			{
				int slotValue = this.ComponentFurnitureInventory.GetSlotValue(i);
				int slotCount = this.ComponentFurnitureInventory.GetSlotCount(i);
				if (slotValue != 0 && slotCount > 0 && Terrain.ExtractContents(slotValue) == 227)
				{
					int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(slotValue));
					FurnitureDesign design = this.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
					if (design != null && design.FurnitureSet == this.ComponentFurnitureInventory.FurnitureSet)
					{
						list.Add(i);
					}
				}
			}
			List<InventorySlotWidget> list2 = new List<InventorySlotWidget>((from w in this.m_inventoryGrid.Children
			select w as InventorySlotWidget into w
			where w != null
			select w).Cast<InventorySlotWidget>());
			int num = this.ComponentFurnitureInventory.PageIndex * list2.Count;
			for (int j = 0; j < list2.Count; j++)
			{
				if (num < list.Count)
				{
					list2[j].AssignInventorySlot(this.ComponentFurnitureInventory, list[num]);
				}
				else
				{
					list2[j].AssignInventorySlot(null, 0);
				}
				num++;
			}
			this.m_pagesCount = (list.Count + list2.Count - 1) / list2.Count;
			this.m_assignedPage = this.ComponentFurnitureInventory.PageIndex;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000EAFCC File Offset: 0x000E91CC
		public void NewFurnitueSetLogic(string s, string from = null)
		{
			FurnitureSet furnitureSet = this.SubsystemFurnitureBlockBehavior.NewFurnitureSet(s, from);
			this.ComponentFurnitureInventory.FurnitureSet = furnitureSet;
			this.Populate();
			this.m_furnitureSetList.ScrollToItem(furnitureSet);
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000EB008 File Offset: 0x000E9208
		public void NewFurnitureSet()
		{
			ComponentPlayer componentPlayer = this.ComponentFurnitureInventory.Entity.FindComponent<ComponentPlayer>(true);
			DialogsManager.ShowDialog(componentPlayer.GameWidget, new TextBoxDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 15), LanguageControl.Get(FurnitureInventoryPanel.fName, 16), 20, delegate(string s)
			{
				if (s != null)
				{
					this.NewFurnitueSetLogic(s, null);
					CommonLib.Net.QueuePackage(new FurniturePackage(s));
				}
			}));
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000EB060 File Offset: 0x000E9260
		public void DeleteFurnitureSetLogic(FurnitureSet furnitureSet)
		{
			if (furnitureSet != null)
			{
				int num = this.SubsystemFurnitureBlockBehavior.FurnitureSets.IndexOf(furnitureSet);
				this.SubsystemFurnitureBlockBehavior.DeleteFurnitureSet(furnitureSet);
				this.SubsystemFurnitureBlockBehavior.GarbageCollectDesigns();
				this.ComponentFurnitureInventory.FurnitureSet = ((num > 0) ? this.SubsystemFurnitureBlockBehavior.FurnitureSets[num - 1] : null);
				this.Invalidate();
			}
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x000EB0CC File Offset: 0x000E92CC
		public void DeleteFurnitureSet()
		{
			FurnitureSet furnitureSet = this.m_furnitureSetList.SelectedItem as FurnitureSet;
			if (furnitureSet != null)
			{
				this.DeleteFurnitureSetLogic(furnitureSet);
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureSet.Name));
			}
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x000EB109 File Offset: 0x000E9309
		public void RenameFurnitureSetLogic(FurnitureSet furnitureSet, string s)
		{
			if (furnitureSet != null)
			{
				furnitureSet.Name = s;
				this.Invalidate();
			}
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000EB11C File Offset: 0x000E931C
		public void RenameFurnitureSet()
		{
			FurnitureSet furnitureSet = this.m_furnitureSetList.SelectedItem as FurnitureSet;
			if (furnitureSet != null)
			{
				ComponentPlayer componentPlayer = this.ComponentFurnitureInventory.Entity.FindComponent<ComponentPlayer>(true);
				base.Input.EnterText(componentPlayer.GuiWidget, LanguageControl.Get(FurnitureInventoryPanel.fName, 17), furnitureSet.Name, 20, delegate(string s)
				{
					if (s != null)
					{
						this.RenameFurnitureSetLogic(furnitureSet, s);
						CommonLib.Net.QueuePackage(new FurniturePackage(furnitureSet.Name, s));
					}
				});
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000EB19C File Offset: 0x000E939C
		public void MoveFurnitureSetLogic(FurnitureSet furnitureSet, int move)
		{
			if (furnitureSet != null)
			{
				this.SubsystemFurnitureBlockBehavior.MoveFurnitureSet(furnitureSet, move);
				this.Invalidate();
			}
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000EB1B4 File Offset: 0x000E93B4
		public void MoveFurnitureSet(int move)
		{
			FurnitureSet furnitureSet = this.m_furnitureSetList.SelectedItem as FurnitureSet;
			if (furnitureSet != null)
			{
				this.MoveFurnitureSetLogic(furnitureSet, move);
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureSet, move));
			}
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000EB1F0 File Offset: 0x000E93F0
		private void ImportFurnitureSet(SubsystemTerrain subsystemTerrain, string text)
		{
			int num = 0;
			int num2 = 0;
			List<List<FurnitureDesign>> list = FurnitureDesign.ListChains(FurniturePacksManager.LoadFurniturePack(subsystemTerrain, text));
			List<FurnitureDesign> list2 = new List<FurnitureDesign>();
			this.SubsystemFurnitureBlockBehavior.GarbageCollectDesigns();
			foreach (List<FurnitureDesign> item in list)
			{
				FurnitureDesign furnitureDesign = this.SubsystemFurnitureBlockBehavior.TryAddDesignChain(item[0], false);
				if (furnitureDesign == item[0])
				{
					list2.Add(furnitureDesign);
				}
				else if (furnitureDesign == null)
				{
					num2++;
				}
				else
				{
					num++;
				}
			}
			if (list2.Count > 0)
			{
				FurnitureSet furnitureSet = this.SubsystemFurnitureBlockBehavior.NewFurnitureSet(FurniturePacksManager.GetDisplayName(text), text);
				if (CommonLib.WorkType == WorkType.Server)
				{
					CommonLib.Net.QueuePackage(new FurniturePackage(furnitureSet));
				}
				foreach (FurnitureDesign item2 in list2)
				{
					this.SubsystemFurnitureBlockBehavior.AddToFurnitureSet(item2, furnitureSet);
					if (CommonLib.WorkType == WorkType.Server)
					{
						CommonLib.Net.QueuePackage(new FurniturePackage(item2, furnitureSet));
					}
				}
				this.ComponentFurnitureInventory.FurnitureSet = furnitureSet;
			}
			this.Invalidate();
			string text2 = string.Format(LanguageControl.Get(FurnitureInventoryPanel.fName, 1), list2.Count);
			if (num > 0)
			{
				text2 += string.Format(LanguageControl.Get(FurnitureInventoryPanel.fName, 2), num);
			}
			if (num2 > 0)
			{
				text2 += string.Format(LanguageControl.Get(FurnitureInventoryPanel.fName, 3), num2, 65535);
			}
			DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 4), text2.Trim(), LanguageControl.Get(new string[]
			{
				"Usual",
				"ok"
			}), null, null));
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000EB3F4 File Offset: 0x000E95F4
		public void ImportFurnitureSet(SubsystemTerrain subsystemTerrain)
		{
			FurniturePacksManager.UpdateFurniturePacksList();
			if (FurniturePacksManager.FurniturePackNames.Count<string>() == 0)
			{
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 18), LanguageControl.Get(FurnitureInventoryPanel.fName, 19), LanguageControl.Ok, null, null));
				return;
			}
			DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new ListSelectionDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 20), FurniturePacksManager.FurniturePackNames, 64f, (object s) => FurniturePacksManager.GetDisplayName((string)s), delegate(object s)
			{
				try
				{
					string text = (string)s;
					this.ImportFurnitureSet(subsystemTerrain, text);
				}
				catch (Exception ex)
				{
					DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 5), ex.Message, LanguageControl.Ok, null, null));
				}
			}));
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x000EB4BC File Offset: 0x000E96BC
		public void ExportFurnitureSet()
		{
			try
			{
				FurnitureDesign[] designs = this.SubsystemFurnitureBlockBehavior.GetFurnitureSetDesigns(this.ComponentFurnitureInventory.FurnitureSet).ToArray<FurnitureDesign>();
				string displayName = FurniturePacksManager.GetDisplayName(FurniturePacksManager.CreateFurniturePack(this.ComponentFurnitureInventory.FurnitureSet.Name, designs));
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 21), string.Format(LanguageControl.Get(FurnitureInventoryPanel.fName, 22), displayName), LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, null));
			}
			catch (Exception ex)
			{
				DialogsManager.ShowDialog(this.m_componentPlayer.GuiWidget, new MessageDialog(LanguageControl.Get(FurnitureInventoryPanel.fName, 23), ex.Message, LanguageControl.Get(new string[]
				{
					"Usual",
					"ok"
				}), null, null));
			}
		}

		// Token: 0x04001103 RID: 4355
		public CreativeInventoryWidget m_creativeInventoryWidget;

		// Token: 0x04001104 RID: 4356
		public ComponentPlayer m_componentPlayer;

		// Token: 0x04001105 RID: 4357
		public ListPanelWidget m_furnitureSetList;

		// Token: 0x04001106 RID: 4358
		public GridPanelWidget m_inventoryGrid;

		// Token: 0x04001107 RID: 4359
		public ButtonWidget m_addButton;

		// Token: 0x04001108 RID: 4360
		public ButtonWidget m_moreButton;

		// Token: 0x04001109 RID: 4361
		public int m_pagesCount;

		// Token: 0x0400110A RID: 4362
		public int m_assignedPage;

		// Token: 0x0400110B RID: 4363
		public bool m_ignoreSelectionChanged;

		// Token: 0x0400110C RID: 4364
		public bool m_populateNeeded;

		// Token: 0x0400110D RID: 4365
		public static string fName = "FurnitureInventoryPanel";
	}
}
