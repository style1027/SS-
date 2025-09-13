using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x0200001B RID: 27
	public class BedrockBlock : CubeBlock
	{
		// Token: 0x06000111 RID: 273 RVA: 0x0000AE38 File Offset: 0x00009038
		public override void Initialize()
		{
			base.Initialize();
			this.IsPlaceable = true;
			this.CraftingId = "BedrockBlock";
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000AE54 File Offset: 0x00009054
		public override int GetFaceTextureSlot(int face, int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return 255;
			}
			return base.GetFaceTextureSlot(face, value);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000AE7A File Offset: 0x0000907A
		public override IEnumerable<int> GetCreativeValues()
		{
			return new int[]
			{
				Terrain.MakeBlockValue(1, 0, 1)
			};
		}

		// Token: 0x06000114 RID: 276 RVA: 0x0000AE90 File Offset: 0x00009090
		public override BlockDigMethod GetBlockDigMethod(int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return BlockDigMethod.Quarry;
			}
			return BlockDigMethod.None;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000AEAC File Offset: 0x000090AC
		public override CraftingRecipe GetAdHocCraftingRecipe(SubsystemTerrain subsystemTerrain, string[] ingredients, float heatLevel, ComponentPlayer player)
		{
			if (player != null)
			{
				int needLevel = 5;
				int userLevel = (int)player.PlayerData.Level;
				bool flag = true;
				for (int i = 0; i < 9; i++)
				{
					if (ingredients[i] != this.needIngredians[i])
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					if (userLevel < needLevel)
					{
						player.ComponentGui.DisplaySmallMessage(string.Format("需要等级大于或等于{0}级才能制作领地石，当前等级{1}级", needLevel, userLevel), Color.Red, false, true);
						return null;
					}
					return new CraftingRecipe
					{
						ResultValue = Terrain.MakeBlockValue(1, 0, 1),
						ResultCount = 1,
						Ingredients = this.needIngredians
					};
				}
			}
			return null;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000AF50 File Offset: 0x00009150
		public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
		{
			if (this.needIngredians == null)
			{
				this.needIngredians = new string[]
				{
					BlocksManager.Blocks[42].CraftingId,
					BlocksManager.Blocks[111].CraftingId,
					BlocksManager.Blocks[40].CraftingId,
					BlocksManager.Blocks[42].CraftingId,
					BlocksManager.Blocks[111].CraftingId,
					BlocksManager.Blocks[40].CraftingId,
					BlocksManager.Blocks[3].CraftingId,
					BlocksManager.Blocks[3].CraftingId,
					BlocksManager.Blocks[3].CraftingId
				};
				for (int i = 0; i < this.needIngredians.Length; i++)
				{
					this.needIngredians[i] = this.needIngredians[i] + ":0";
				}
			}
			return new CraftingRecipe[]
			{
				new CraftingRecipe
				{
					ResultValue = Terrain.MakeBlockValue(1, 0, 1),
					ResultCount = 1,
					Ingredients = this.needIngredians,
					IsAdHocCraftingRecipe = true
				}
			};
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000B068 File Offset: 0x00009268
		public override int GetMaxStacking(int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return 1;
			}
			return this.MaxStacking;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000B088 File Offset: 0x00009288
		public override float GetDigResilience(int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return 12f;
			}
			return float.PositiveInfinity;
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000B0AC File Offset: 0x000092AC
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return "领地石";
			}
			return base.GetDisplayName(subsystemTerrain, value);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000B0D4 File Offset: 0x000092D4
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return new BlockPlacementData
				{
					Value = value,
					CellFace = raycastResult.CellFace
				};
			}
			return base.GetPlacementValue(subsystemTerrain, componentMiner, value, raycastResult);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000B117 File Offset: 0x00009317
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			base.GetDropValues(subsystemTerrain, oldValue, newValue, toolLevel, dropValues, out showDebris);
			if (oldValue == Terrain.MakeBlockValue(1, 0, 1))
			{
				dropValues.Clear();
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000B13C File Offset: 0x0000933C
		public override string GetDescription(int value)
		{
			int id = Terrain.ExtractData(value);
			if (id == 1)
			{
				return "放置后可拥有该方块周围1x1区块的挖掘放置权限，每个玩家仅能拥有一个领地石，若放置多个，以最后放置的为准.";
			}
			return base.GetDescription(value);
		}

		// Token: 0x040000A3 RID: 163
		public const int Index = 1;

		// Token: 0x040000A4 RID: 164
		private string[] needIngredians;
	}
}
