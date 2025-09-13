using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;
using TemplatesDatabase;

namespace Game
{
	// Token: 0x02000172 RID: 370
	public class SubsystemBedrockBlockBehavior : SubsystemBlockBehavior, IDrawable
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x000303C4 File Offset: 0x0002E5C4
		public override int[] HandledBlocks
		{
			get
			{
				return new int[]
				{
					1
				};
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x000303D0 File Offset: 0x0002E5D0
		public int[] DrawOrders
		{
			get
			{
				return new int[]
				{
					2
				};
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x000303DC File Offset: 0x0002E5DC
		public override bool OnInteract(TerrainRaycastResult raycastResult, ComponentMiner componentMiner)
		{
			if (Terrain.ExtractData(raycastResult.Value) == 0)
			{
				return false;
			}
			if (this.DrawText != null)
			{
				base.Project.FindSubsystem<SubsystemModelsRenderer>().RemoveDrawText(this.DrawText);
				this.DrawText = null;
			}
			if ((Terrain.ExtractData(raycastResult.Value) & 1) == 1)
			{
				Territoriy territoriy;
				if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(raycastResult.CellFace.X, raycastResult.CellFace.Z, out territoriy))
				{
					if (territoriy.OwnerGuid == componentMiner.ComponentPlayer.PlayerData.PlayerGUID)
					{
						CanvasWidget canvasWidget = new CanvasWidget
						{
							Size = new Vector2(360f, 180f),
							HorizontalAlignment = WidgetAlignment.Near
						};
						RectangleWidget rectangle = new RectangleWidget
						{
							FillColor = Color.Black,
							OutlineColor = Color.White,
							OutlineThickness = 2f
						};
						StackPanelWidget stackPanel = new StackPanelWidget
						{
							Margin = new Vector2(10f, 0f),
							HorizontalAlignment = WidgetAlignment.Near,
							VerticalAlignment = WidgetAlignment.Center,
							Direction = LayoutDirection.Vertical
						};
						CheckboxWidget show = new CheckboxWidget
						{
							Text = "显示范围",
							Size = new Vector2(36f)
						};
						CheckboxWidget applyToFriend = new CheckboxWidget
						{
							Text = "队友开放",
							Size = new Vector2(36f)
						};
						territoriy.AllowDig = false;
						territoriy.AllowPlace = false;
						show.CheckStatusChanged += delegate(bool flag)
						{
							territoriy.IsVisible = flag;
							CommonLib.Net.QueuePackage(new TerritoriyPackage(territoriy));
						};
						applyToFriend.CheckStatusChanged += delegate(bool flag)
						{
							territoriy.ApplyToFirend = flag;
							CommonLib.Net.QueuePackage(new TerritoriyPackage(territoriy));
						};
						show.IsChecked = territoriy.IsVisible;
						applyToFriend.IsChecked = territoriy.ApplyToFirend;
						canvasWidget.Children.Add(rectangle);
						canvasWidget.Children.Add(stackPanel);
						stackPanel.Children.Add(show);
						stackPanel.Children.Add(applyToFriend);
						componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget = ((componentMiner.ComponentPlayer.ComponentGui.ModalPanelWidget == null) ? canvasWidget : null);
					}
					else
					{
						componentMiner.ComponentPlayer.ComponentGui.DisplaySmallMessage("你没有该领地石使用权限", Color.Yellow, false, true);
					}
				}
				else
				{
					componentMiner.ComponentPlayer.ComponentGui.DisplaySmallMessage("该领地石未生效", Color.Yellow, false, true);
				}
			}
			return base.OnInteract(raycastResult, componentMiner);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0003063C File Offset: 0x0002E83C
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			int value = this.m_subsystemTerrain.Terrain.GetCellValue(cellFace.Point.X, cellFace.Point.Y, cellFace.Point.Z);
			if (Terrain.ExtractData(value) == 0)
			{
				return;
			}
			if (CommonLib.WorkType != WorkType.Client)
			{
				int v = worldItem.Value;
				if (v != 0)
				{
					Block b = BlocksManager.Blocks[Terrain.ExtractContents(v)];
					int data = Terrain.ExtractData(v);
					string tmp = string.Format("{0}:{1}", b.CraftingId, data);
					string t = "禁用方块ID " + tmp;
					if (this.DrawText == null)
					{
						this.DrawText = base.Project.FindSubsystem<SubsystemModelsRenderer>().AddDrawText(new Vector3(cellFace.Point) + new Vector3(0.5f), t, Color.White, 0.0, 24);
						return;
					}
					this.DrawText.Text = t;
				}
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00030734 File Offset: 0x0002E934
		public static bool CheckIsInTerritoriy(int x, int z, out Guid Owner)
		{
			foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
			{
				Territoriy territoriy = item.Value;
				if (x >= territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z >= territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && x <= territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z <= territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize)
				{
					Owner = item.Key;
					return true;
				}
			}
			Owner = Guid.Empty;
			return false;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00030808 File Offset: 0x0002EA08
		public static bool CheckIsInTerritoriy(int x, int z, out Territoriy territoriy)
		{
			foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
			{
				territoriy = item.Value;
				if (x >= territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z >= territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && x <= territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z <= territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize)
				{
					return true;
				}
			}
			territoriy = null;
			return false;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000308C8 File Offset: 0x0002EAC8
		public static bool CheckIsInTerritoriyInnerCircle(int x, int z, out Territoriy territoriy)
		{
			foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
			{
				territoriy = item.Value;
				if (x >= territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 && z >= territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 && x <= territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1 && z <= territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1)
				{
					return true;
				}
			}
			territoriy = null;
			return false;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00030994 File Offset: 0x0002EB94
		public static bool CheckIsInTerritoriyBorder(int x, int z, out Territoriy territoriy)
		{
			foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
			{
				territoriy = item.Value;
				if (x >= territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z >= territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && x <= territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z <= territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && (x < territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 || z < territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 || x > territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1 || z > territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1))
				{
					return true;
				}
			}
			territoriy = null;
			return false;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x00030ACC File Offset: 0x0002ECCC
		public static bool IsInTerritoriyBorder(Territoriy territoriy, int x, int z)
		{
			return x >= territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z >= territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize && x <= territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && z <= territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize && (x < territoriy.Origin.X - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 || z < territoriy.Origin.Y - 16 * SubsystemBedrockBlockBehavior.TerritoriySize + 1 || x > territoriy.Origin.X + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1 || z > territoriy.Origin.Y + 16 * SubsystemBedrockBlockBehavior.TerritoriySize - 1);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00030BA4 File Offset: 0x0002EDA4
		public static bool AllowPlayerAction(ComponentPlayer componentPlayer, Territoriy territoriy)
		{
			if (componentPlayer != null)
			{
				bool IsInGroup = componentPlayer.PlayerData.IsInGroup(territoriy.OwnerGuid);
				bool IsSelf = componentPlayer.PlayerData.PlayerGUID == territoriy.OwnerGuid;
				bool IsAdmin = componentPlayer.PlayerData.ServerManager || componentPlayer.PlayerData.ServerMaster;
				return IsSelf || IsAdmin || (IsInGroup && territoriy.ApplyToFirend);
			}
			return true;
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00030C10 File Offset: 0x0002EE10
		public override void OnBlockPlaced(ComponentMiner miner, int x, int y, int z, ref BlockPlacementData placementData, int itemValue)
		{
			int data = Terrain.ExtractData(itemValue);
			ComponentPlayer player = miner.ComponentPlayer;
			Point2 orign = Terrain.ToChunk(x, z) * 16;
			Territoriy territoriy;
			if (player != null && data == 1 && !SubsystemBedrockBlockBehavior.Territories.TryGetValue(player.PlayerData.PlayerGUID, out territoriy))
			{
				territoriy = new Territoriy
				{
					IsVisible = true,
					AllowDig = true,
					AllowPlace = true
				};
				territoriy.OwnerGuid = player.PlayerData.PlayerGUID;
				territoriy.OwnChunkCoord = new Point3(x, y, z);
				territoriy.Origin = orign;
				territoriy.CalculateBox(SubsystemBedrockBlockBehavior.TerritoriySize);
				foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
				{
					if (territoriy.BoundBox.Intersection(item.Value.BoundBox))
					{
						miner.ComponentPlayer.ComponentGui.DisplaySmallMessage("范围内有其它玩家领地，生效失败!", Color.Red, false, true);
						return;
					}
				}
				SubsystemBedrockBlockBehavior.Territories.Add(player.PlayerData.PlayerGUID, territoriy);
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00030D40 File Offset: 0x0002EF40
		public override void OnBlockRemoved(int value, int newValue, int x, int y, int z)
		{
			if (Terrain.ExtractData(value) == 0)
			{
				return;
			}
			Territoriy territoriy;
			if (SubsystemBedrockBlockBehavior.CheckIsInTerritoriy(x, z, out territoriy))
			{
				SubsystemBedrockBlockBehavior.Territories.Remove(territoriy.OwnerGuid);
			}
			if (this.DrawText != null)
			{
				base.Project.FindSubsystem<SubsystemModelsRenderer>().RemoveDrawText(this.DrawText);
				this.DrawText = null;
			}
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00030D98 File Offset: 0x0002EF98
		public override void Dispose()
		{
			SubsystemBedrockBlockBehavior.Territories.Clear();
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00030DA4 File Offset: 0x0002EFA4
		public override void Load(ValuesDictionary valuesDictionary)
		{
			base.Load(valuesDictionary);
			this.m_subsystemTerrain = base.Project.FindSubsystem<SubsystemTerrain>();
			foreach (object obj in valuesDictionary.GetValue<ValuesDictionary>("Territoriy").Values)
			{
				ValuesDictionary items = (ValuesDictionary)obj;
				Territoriy territoriy = new Territoriy
				{
					AllowDig = items.GetValue<bool>("AllowDig"),
					AllowPlace = items.GetValue<bool>("AllowPlace"),
					OwnChunkCoord = items.GetValue<Point3>("OwnChunkCoord"),
					IsVisible = items.GetValue<bool>("IsVisible"),
					ApplyToFirend = items.GetValue<bool>("ApplyToFirend"),
					OwnerGuid = items.GetValue<Guid>("Guid")
				};
				territoriy.Origin = Terrain.ToChunk(territoriy.OwnChunkCoord.X, territoriy.OwnChunkCoord.Z) * 16;
				territoriy.CalculateBox(SubsystemBedrockBlockBehavior.TerritoriySize);
				SubsystemBedrockBlockBehavior.Territories.Add(items.GetValue<Guid>("Guid"), territoriy);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00030ECC File Offset: 0x0002F0CC
		public override void Save(ValuesDictionary valuesDictionary)
		{
			ValuesDictionary keys = new ValuesDictionary();
			int i = 0;
			foreach (KeyValuePair<Guid, Territoriy> item in SubsystemBedrockBlockBehavior.Territories)
			{
				ValuesDictionary valuePairs = new ValuesDictionary();
				valuePairs.SetValue<Guid>("Guid", item.Key);
				valuePairs.SetValue<Point3>("OwnChunkCoord", item.Value.OwnChunkCoord);
				valuePairs.SetValue<bool>("AllowDig", item.Value.AllowDig);
				valuePairs.SetValue<bool>("AllowPlace", item.Value.AllowPlace);
				valuePairs.SetValue<bool>("AllowBlockBehavior", item.Value.AllowBlockBehavior);
				valuePairs.SetValue<bool>("ApplyToFirend", item.Value.ApplyToFirend);
				valuePairs.SetValue<bool>("IsVisible", item.Value.IsVisible);
				keys.SetValue<ValuesDictionary>(i++.ToString(), valuePairs);
			}
			valuesDictionary.SetValue<ValuesDictionary>("Territoriy", keys);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00030FF4 File Offset: 0x0002F1F4
		public void Draw(Camera camera, int drawOrder)
		{
			foreach (Territoriy c in SubsystemBedrockBlockBehavior.Territories.Values)
			{
				bool drawFlag = true;
				if (c.OwnerGuid == camera.GameWidget.PlayerData.PlayerGUID)
				{
					drawFlag = c.IsVisible;
				}
				if (drawFlag && c.ViewBoundBox.Contains(camera.ViewPosition))
				{
					FlatBatch3D flatBatch = this.primitives.FlatBatch(0, null, null, null);
					flatBatch.QueueBoundingBox(c.BoundBox, (c.OwnerGuid == camera.GameWidget.PlayerData.PlayerGUID) ? Color.Green : Color.Yellow);
					this.primitives.Flush(camera.ViewProjectionMatrix, true, int.MaxValue);
					break;
				}
			}
		}

		// Token: 0x040003D1 RID: 977
		public static int TerritoriySize = 1;

		// Token: 0x040003D2 RID: 978
		public static Dictionary<Guid, Territoriy> Territories = new Dictionary<Guid, Territoriy>();

		// Token: 0x040003D3 RID: 979
		public PrimitivesRenderer3D primitives = new PrimitivesRenderer3D();

		// Token: 0x040003D4 RID: 980
		public SubsystemTerrain m_subsystemTerrain;

		// Token: 0x040003D5 RID: 981
		private SubsystemModelsRenderer.DrawText DrawText;
	}
}
