using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200002F RID: 47
	public class CarpetBlock : CubeBlock
	{
		// Token: 0x06000171 RID: 369 RVA: 0x0000C7F3 File Offset: 0x0000A9F3
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			return face != 5;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000C7FC File Offset: 0x0000A9FC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			Color fabricColor = SubsystemPalette.GetFabricColor(generator, new int?(CarpetBlock.GetColor(data)));
			generator.GenerateCubeVertices(this, value, x, y, z, 0.0625f, 0.0625f, 0.0625f, 0.0625f, fabricColor, fabricColor, fabricColor, fabricColor, fabricColor, -1, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000C850 File Offset: 0x0000AA50
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			color *= SubsystemPalette.GetFabricColor(environmentData, new int?(CarpetBlock.GetColor(data)));
			BlocksManager.DrawCubeBlock(primitivesRenderer, value, new Vector3(size, 0.0625f * size, size), ref matrix, color, color, environmentData);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000C89C File Offset: 0x0000AA9C
		public override IEnumerable<int> GetCreativeValues()
		{
			return new CarpetBlock.<GetCreativeValues>d__5(-2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000C8A8 File Offset: 0x0000AAA8
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			if (toolLevel >= this.RequiredToolLevel)
			{
				int data = Terrain.ExtractData(oldValue);
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(208, 0, data),
					Count = 1
				});
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000C8F8 File Offset: 0x0000AAF8
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int data = Terrain.ExtractData(value);
			Color fabricColor = SubsystemPalette.GetFabricColor(subsystemTerrain, new int?(CarpetBlock.GetColor(data)));
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, fabricColor, this.DefaultTextureSlot);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000C934 File Offset: 0x0000AB34
		public override CraftingRecipe GetAdHocCraftingRecipe(SubsystemTerrain subsystemTerrain, string[] ingredients, float heatLevel, ComponentPlayer player)
		{
			if (heatLevel < 1f)
			{
				return null;
			}
			List<string> list = (from i in ingredients
			where !string.IsNullOrEmpty(i)
			select i).ToList<string>();
			if (list.Count == 2)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (string item in list)
				{
					string craftingId;
					int? data;
					CraftingRecipesManager.DecodeIngredient(item, out craftingId, out data);
					if (craftingId == BlocksManager.Blocks[208].CraftingId)
					{
						num3 = Terrain.MakeBlockValue(208, 0, (data != null) ? data.Value : 0);
					}
					else if (craftingId == BlocksManager.Blocks[129].CraftingId)
					{
						num = Terrain.MakeBlockValue(129, 0, (data != null) ? data.Value : 0);
					}
					else if (craftingId == BlocksManager.Blocks[128].CraftingId)
					{
						num2 = Terrain.MakeBlockValue(128, 0, (data != null) ? data.Value : 0);
					}
				}
				if (num != 0 && num3 != 0)
				{
					int num4 = Terrain.ExtractData(num3);
					int color = PaintBucketBlock.GetColor(Terrain.ExtractData(num));
					int damage = BlocksManager.Blocks[129].GetDamage(num);
					Block block = BlocksManager.Blocks[129];
					int num5 = PaintBucketBlock.CombineColors(num4, color);
					if (num5 != num4)
					{
						return new CraftingRecipe
						{
							ResultCount = 1,
							ResultValue = Terrain.MakeBlockValue(208, 0, num5),
							RemainsCount = 1,
							RemainsValue = BlocksManager.DamageItem(Terrain.MakeBlockValue(129, 0, color), damage + MathUtils.Max(block.Durability / 4, 1)),
							RequiredHeatLevel = 1f,
							Description = "Dye carpet " + SubsystemPalette.GetName(subsystemTerrain, new int?(color), null),
							Ingredients = (string[])ingredients.Clone()
						};
					}
				}
				if (num2 != 0 && num3 != 0)
				{
					int num6 = Terrain.ExtractData(num3);
					int damage2 = BlocksManager.Blocks[128].GetDamage(num2);
					Block block2 = BlocksManager.Blocks[128];
					if (num6 != 0)
					{
						return new CraftingRecipe
						{
							ResultCount = 1,
							ResultValue = Terrain.MakeBlockValue(208, 0, 0),
							RemainsCount = 1,
							RemainsValue = BlocksManager.DamageItem(Terrain.MakeBlockValue(128, 0, 0), damage2 + MathUtils.Max(block2.Durability / 4, 1)),
							RequiredHeatLevel = 1f,
							Description = "Undye carpet",
							Ingredients = (string[])ingredients.Clone()
						};
					}
				}
			}
			return null;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000CC10 File Offset: 0x0000AE10
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000CC18 File Offset: 0x0000AE18
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int value2 = Terrain.ExtractData(value);
			return SubsystemPalette.GetName(subsystemTerrain, new int?(value2), "地毯");
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000CC3D File Offset: 0x0000AE3D
		public static int GetColor(int data)
		{
			return data & 15;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000CC43 File Offset: 0x0000AE43
		public static int SetColor(int data, int color)
		{
			return (data & -16) | (color & 15);
		}

		// Token: 0x040000CA RID: 202
		public const int Index = 208;

		// Token: 0x040000CB RID: 203
		public BoundingBox[] m_collisionBoxes = new BoundingBox[]
		{
			new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.0625f, 1f))
		};
	}
}
