using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000F5 RID: 245
	public class SeedsBlock : FlatBlock
	{
		// Token: 0x060004F6 RID: 1270 RVA: 0x0001D13C File Offset: 0x0001B33C
		public override IEnumerable<int> GetCreativeValues()
		{
			List<int> list = new List<int>();
			foreach (int enumValue in EnumUtils.GetEnumValues(typeof(SeedsBlock.SeedType)))
			{
				list.Add(Terrain.MakeBlockValue(173, 0, enumValue));
			}
			return list;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001D1A4 File Offset: 0x0001B3A4
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			switch (Terrain.ExtractData(value))
			{
			case 0:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 1)
				});
			case 1:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 2)
				});
			case 2:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 3)
				});
			case 3:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 4)
				});
			case 4:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 5)
				});
			case 5:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 6)
				});
			case 6:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 7)
				});
			case 7:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSeedBlock", 8)
				});
			default:
				return string.Empty;
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001D2B8 File Offset: 0x0001B4B8
		public override int GetFaceTextureSlot(int face, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num == 5 || num == 4)
			{
				return 74;
			}
			return 75;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001D2DC File Offset: 0x0001B4DC
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			BlockPlacementData result = default(BlockPlacementData);
			result.CellFace = raycastResult.CellFace;
			if (raycastResult.CellFace.Face == 4)
			{
				switch (Terrain.ExtractData(value))
				{
				case 0:
					result.Value = Terrain.MakeBlockValue(19, 0, TallGrassBlock.SetIsSmall(0, true));
					break;
				case 1:
					result.Value = Terrain.MakeBlockValue(20, 0, FlowerBlock.SetIsSmall(0, true));
					break;
				case 2:
					result.Value = Terrain.MakeBlockValue(24, 0, FlowerBlock.SetIsSmall(0, true));
					break;
				case 3:
					result.Value = Terrain.MakeBlockValue(25, 0, FlowerBlock.SetIsSmall(0, true));
					break;
				case 4:
					result.Value = Terrain.MakeBlockValue(174, 0, RyeBlock.SetSize(RyeBlock.SetIsWild(0, false), 0));
					break;
				case 5:
					result.Value = Terrain.MakeBlockValue(174, 0, RyeBlock.SetSize(RyeBlock.SetIsWild(0, false), 0));
					break;
				case 6:
					result.Value = Terrain.MakeBlockValue(204, 0, CottonBlock.SetSize(CottonBlock.SetIsWild(0, false), 0));
					break;
				case 7:
					result.Value = Terrain.MakeBlockValue(131, 0, BasePumpkinBlock.SetSize(BasePumpkinBlock.SetIsDead(0, false), 0));
					break;
				}
			}
			return result;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001D434 File Offset: 0x0001B634
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			switch (Terrain.ExtractData(value))
			{
			case 0:
				color *= new Color(160, 150, 125);
				break;
			case 1:
				color *= new Color(192, 160, 160);
				break;
			case 2:
				color *= new Color(192, 160, 192);
				break;
			case 3:
				color *= new Color(192, 192, 192);
				break;
			case 4:
				color *= new Color(60, 138, 76);
				break;
			case 6:
				color *= new Color(255, 255, 255);
				break;
			case 7:
				color *= new Color(240, 225, 190);
				break;
			}
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x04000250 RID: 592
		public const int Index = 173;

		// Token: 0x02000507 RID: 1287
		public enum SeedType
		{
			// Token: 0x04001D03 RID: 7427
			TallGrass,
			// Token: 0x04001D04 RID: 7428
			RedFlower,
			// Token: 0x04001D05 RID: 7429
			PurpleFlower,
			// Token: 0x04001D06 RID: 7430
			WhiteFlower,
			// Token: 0x04001D07 RID: 7431
			WildRye,
			// Token: 0x04001D08 RID: 7432
			Rye,
			// Token: 0x04001D09 RID: 7433
			Cotton,
			// Token: 0x04001D0A RID: 7434
			Pumpkin
		}
	}
}
