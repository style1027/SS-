using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Engine;
using Engine.Graphics;
using XmlUtilities;

namespace Game
{
	// Token: 0x020003BC RID: 956
	public class ClothingBlock : Block
	{
		// Token: 0x06001F95 RID: 8085 RVA: 0x00120D40 File Offset: 0x0011EF40
		public void LoadClothingData(XElement item)
		{
			if (item.Name.LocalName == "ClothingData")
			{
				int ClothIndex;
				int.TryParse(item.Attribute("Index").Value, out ClothIndex);
				XAttribute xattribute = item.Attribute("Description");
				string newDescription = (xattribute != null) ? xattribute.Value : null;
				XAttribute xattribute2 = item.Attribute("DisplayName");
				string newDisplayName = (xattribute2 != null) ? xattribute2.Value : null;
				string d;
				if (newDescription != null && newDescription.StartsWith("[") && newDescription.EndsWith("]") && LanguageControl.TryGetBlock(string.Format("{0}:{1}", base.GetType().Name, ClothIndex), "Description", out d))
				{
					newDescription = d;
				}
				string i;
				if (newDisplayName != null && newDisplayName.StartsWith("[") && newDisplayName.EndsWith("]") && LanguageControl.TryGetBlock(string.Format("{0}:{1}", base.GetType().Name, ClothIndex), "DisplayName", out i))
				{
					newDisplayName = i;
				}
				ClothingData clothingData = new ClothingData
				{
					Index = ClothIndex,
					DisplayIndex = this.num,
					DisplayName = newDisplayName,
					Slot = XmlUtils.GetAttributeValue<ClothingSlot>(item, "Slot"),
					ArmorProtection = XmlUtils.GetAttributeValue<float>(item, "ArmorProtection"),
					Sturdiness = XmlUtils.GetAttributeValue<float>(item, "Sturdiness"),
					Insulation = XmlUtils.GetAttributeValue<float>(item, "Insulation"),
					MovementSpeedFactor = XmlUtils.GetAttributeValue<float>(item, "MovementSpeedFactor"),
					SteedMovementSpeedFactor = XmlUtils.GetAttributeValue<float>(item, "SteedMovementSpeedFactor"),
					DensityModifier = XmlUtils.GetAttributeValue<float>(item, "DensityModifier"),
					IsOuter = XmlUtils.GetAttributeValue<bool>(item, "IsOuter"),
					CanBeDyed = XmlUtils.GetAttributeValue<bool>(item, "CanBeDyed"),
					Layer = XmlUtils.GetAttributeValue<int>(item, "Layer"),
					PlayerLevelRequired = XmlUtils.GetAttributeValue<int>(item, "PlayerLevelRequired"),
					Texture = ContentManager.Get<Texture2D>(XmlUtils.GetAttributeValue<string>(item, "TextureName"), null),
					ImpactSoundsFolder = XmlUtils.GetAttributeValue<string>(item, "ImpactSoundsFolder"),
					Description = newDescription
				};
				if (ClothIndex >= this.m_clothingData.Count)
				{
					this.m_clothingData.Count = ClothIndex + 1;
				}
				this.m_clothingData[ClothIndex] = clothingData;
			}
			this.num++;
			foreach (XElement xElement in item.Elements())
			{
				this.LoadClothingData(xElement);
			}
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x00120FDC File Offset: 0x0011F1DC
		public override void Initialize()
		{
			this.num = 0;
			XElement xElement = null;
			ModsManager.ModListAllDo(delegate(ModEntity modEntity)
			{
				modEntity.LoadClo(this, ref xElement);
			});
			this.LoadClothingData(xElement);
			Model playerModel = CharacterSkinsManager.GetPlayerModel(PlayerClass.Male);
			Matrix[] array = new Matrix[playerModel.Bones.Count];
			playerModel.CopyAbsoluteBoneTransformsTo(array);
			int index = playerModel.FindBone("Hand1", true).Index;
			int index2 = playerModel.FindBone("Hand2", true).Index;
			array[index] = Matrix.CreateRotationY(0.1f) * array[index];
			array[index2] = Matrix.CreateRotationY(-0.1f) * array[index2];
			this.m_innerMesh = new BlockMesh();
			foreach (ModelMesh mesh in playerModel.Meshes)
			{
				Matrix matrix = array[mesh.ParentBone.Index];
				foreach (ModelMeshPart meshPart in mesh.MeshParts)
				{
					Color color = Color.White * 0.8f;
					color.A = byte.MaxValue;
					this.m_innerMesh.AppendModelMeshPart(meshPart, matrix, false, false, false, false, Color.White);
					this.m_innerMesh.AppendModelMeshPart(meshPart, matrix, false, true, false, true, color);
				}
			}
			Model outerClothingModel = CharacterSkinsManager.GetOuterClothingModel(PlayerClass.Male);
			Matrix[] array2 = new Matrix[outerClothingModel.Bones.Count];
			outerClothingModel.CopyAbsoluteBoneTransformsTo(array2);
			int index3 = outerClothingModel.FindBone("Leg1", true).Index;
			int index4 = outerClothingModel.FindBone("Leg2", true).Index;
			array2[index3] = Matrix.CreateTranslation(-0.02f, 0f, 0f) * array2[index3];
			array2[index4] = Matrix.CreateTranslation(0.02f, 0f, 0f) * array2[index4];
			this.m_outerMesh = new BlockMesh();
			foreach (ModelMesh mesh2 in outerClothingModel.Meshes)
			{
				Matrix matrix2 = array2[mesh2.ParentBone.Index];
				foreach (ModelMeshPart meshPart2 in mesh2.MeshParts)
				{
					Color color2 = Color.White * 0.8f;
					color2.A = byte.MaxValue;
					this.m_outerMesh.AppendModelMeshPart(meshPart2, matrix2, false, false, false, false, Color.White);
					this.m_outerMesh.AppendModelMeshPart(meshPart2, matrix2, false, true, false, true, color2);
				}
			}
			base.Initialize();
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x0012133C File Offset: 0x0011F53C
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int data = Terrain.ExtractData(value);
			ClothingData clothingData = this.GetClothingData(data);
			int clothingColor = ClothingBlock.GetClothingColor(data);
			string displayName = clothingData.DisplayName;
			if (clothingColor != 0)
			{
				return SubsystemPalette.GetName(subsystemTerrain, new int?(clothingColor), displayName);
			}
			return displayName;
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x00121378 File Offset: 0x0011F578
		public override string GetDescription(int value)
		{
			int data = Terrain.ExtractData(value);
			ClothingData clothingData = this.GetClothingData(data);
			return clothingData.Description;
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x0012139A File Offset: 0x0011F59A
		public override string GetCategory(int value)
		{
			if (ClothingBlock.GetClothingColor(Terrain.ExtractData(value)) == 0)
			{
				return base.GetCategory(value);
			}
			return "Dyed";
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x001213B6 File Offset: 0x0011F5B6
		public override int GetDamage(int value)
		{
			return Terrain.ExtractData(value) >> 8 & 15;
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x001213C3 File Offset: 0x0011F5C3
		public override int GetDisplayOrder(int value)
		{
			return this.GetClothingData(Terrain.ExtractData(value)).DisplayIndex;
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x001213D8 File Offset: 0x0011F5D8
		public override int SetDamage(int value, int damage)
		{
			int num = Terrain.ExtractData(value);
			num = ((num & -3841) | (damage & 15) << 8);
			return Terrain.ReplaceData(value, num);
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x00121402 File Offset: 0x0011F602
		public override bool CanWear(int value)
		{
			return true;
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x00121408 File Offset: 0x0011F608
		public override ClothingData GetClothingData(int data)
		{
			int num = ClothingBlock.GetClothingIndex(data);
			return this.m_clothingData[num];
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x00121428 File Offset: 0x0011F628
		public override IEnumerable<int> GetCreativeValues()
		{
			ClothingBlock.<GetCreativeValues>d__16 <GetCreativeValues>d__ = new ClothingBlock.<GetCreativeValues>d__16(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x00121438 File Offset: 0x0011F638
		public override CraftingRecipe GetAdHocCraftingRecipe(SubsystemTerrain terrain, string[] ingredients, float heatLevel, ComponentPlayer player)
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
					if (craftingId == BlocksManager.Blocks[203].CraftingId)
					{
						num3 = Terrain.MakeBlockValue(203, 0, (data != null) ? data.Value : 0);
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
					int data2 = Terrain.ExtractData(num3);
					int clothingColor = ClothingBlock.GetClothingColor(data2);
					int clothingIndex = ClothingBlock.GetClothingIndex(data2);
					bool canBeDyed = this.GetClothingData(data2).CanBeDyed;
					int damage = BlocksManager.Blocks[203].GetDamage(num3);
					int color = PaintBucketBlock.GetColor(Terrain.ExtractData(num));
					int damage2 = BlocksManager.Blocks[129].GetDamage(num);
					Block block = BlocksManager.Blocks[129];
					Block block2 = BlocksManager.Blocks[203];
					if (!canBeDyed)
					{
						return null;
					}
					int num4 = PaintBucketBlock.CombineColors(clothingColor, color);
					if (num4 != clothingColor)
					{
						return new CraftingRecipe
						{
							ResultCount = 1,
							ResultValue = block2.SetDamage(Terrain.MakeBlockValue(203, 0, ClothingBlock.SetClothingIndex(ClothingBlock.SetClothingColor(0, num4), clothingIndex)), damage),
							RemainsCount = 1,
							RemainsValue = BlocksManager.DamageItem(Terrain.MakeBlockValue(129, 0, color), damage2 + MathUtils.Max(block.Durability / 4, 1)),
							RequiredHeatLevel = 1f,
							Description = LanguageControl.Get(new string[]
							{
								"BlocksManager",
								"Dyed"
							}) + " " + SubsystemPalette.GetName(terrain, new int?(color), null),
							Ingredients = (string[])ingredients.Clone()
						};
					}
				}
				if (num2 != 0 && num3 != 0)
				{
					int data3 = Terrain.ExtractData(num3);
					int clothingColor2 = ClothingBlock.GetClothingColor(data3);
					int clothingIndex2 = ClothingBlock.GetClothingIndex(data3);
					bool canBeDyed2 = this.GetClothingData(data3).CanBeDyed;
					int damage3 = BlocksManager.Blocks[203].GetDamage(num3);
					int damage4 = BlocksManager.Blocks[128].GetDamage(num2);
					Block block3 = BlocksManager.Blocks[128];
					Block block4 = BlocksManager.Blocks[203];
					if (!canBeDyed2)
					{
						return null;
					}
					if (clothingColor2 != 0)
					{
						return new CraftingRecipe
						{
							ResultCount = 1,
							ResultValue = block4.SetDamage(Terrain.MakeBlockValue(203, 0, ClothingBlock.SetClothingIndex(ClothingBlock.SetClothingColor(0, 0), clothingIndex2)), damage3),
							RemainsCount = 1,
							RemainsValue = BlocksManager.DamageItem(Terrain.MakeBlockValue(128, 0, 0), damage4 + MathUtils.Max(block3.Durability / 4, 1)),
							RequiredHeatLevel = 1f,
							Description = LanguageControl.Get(new string[]
							{
								"BlocksManager",
								"Not Dyed"
							}) + " " + LanguageControl.Get(new string[]
							{
								"BlocksManager",
								"Clothes"
							}),
							Ingredients = (string[])ingredients.Clone()
						};
					}
				}
			}
			return null;
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x00121840 File Offset: 0x0011FA40
		public static int GetClothingIndex(int data)
		{
			return data & 255;
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x00121849 File Offset: 0x0011FA49
		public static int SetClothingIndex(int data, int clothingIndex)
		{
			return (data & -256) | (clothingIndex & 255);
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x0012185A File Offset: 0x0011FA5A
		public static int GetClothingColor(int data)
		{
			return data >> 12 & 15;
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x00121863 File Offset: 0x0011FA63
		public static int SetClothingColor(int data, int color)
		{
			return (data & -61441) | (color & 15) << 12;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x00121874 File Offset: 0x0011FA74
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x00121878 File Offset: 0x0011FA78
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int data = Terrain.ExtractData(value);
			int clothingColor = ClothingBlock.GetClothingColor(data);
			ClothingData clothingData = this.GetClothingData(data);
			Matrix matrix2 = ClothingBlock.m_slotTransforms[(int)clothingData.Slot] * Matrix.CreateScale(size) * matrix;
			if (clothingData.IsOuter)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_outerMesh, clothingData.Texture, color * SubsystemPalette.GetFabricColor(environmentData, new int?(clothingColor)), 1f, ref matrix2, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_innerMesh, clothingData.Texture, color * SubsystemPalette.GetFabricColor(environmentData, new int?(clothingColor)), 1f, ref matrix2, environmentData);
		}

		// Token: 0x0400160B RID: 5643
		public const int Index = 203;

		// Token: 0x0400160C RID: 5644
		public DynamicArray<ClothingData> m_clothingData = new DynamicArray<ClothingData>();

		// Token: 0x0400160D RID: 5645
		public BlockMesh m_innerMesh;

		// Token: 0x0400160E RID: 5646
		public int num;

		// Token: 0x0400160F RID: 5647
		public BlockMesh m_outerMesh;

		// Token: 0x04001610 RID: 5648
		public static Matrix[] m_slotTransforms = new Matrix[]
		{
			Matrix.CreateTranslation(0f, -1.5f, 0f) * Matrix.CreateScale(2.7f),
			Matrix.CreateTranslation(0f, -1.1f, 0f) * Matrix.CreateScale(2.7f),
			Matrix.CreateTranslation(0f, -0.5f, 0f) * Matrix.CreateScale(2.7f),
			Matrix.CreateTranslation(0f, -0.1f, 0f) * Matrix.CreateScale(2.7f)
		};
	}
}
