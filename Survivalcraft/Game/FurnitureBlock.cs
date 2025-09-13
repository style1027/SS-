using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;
using Game.NetWork;
using Game.NetWork.Packages;

namespace Game
{
	// Token: 0x02000077 RID: 119
	public class FurnitureBlock : Block, IPaintableBlock, IElectricElementBlock
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0001336C File Offset: 0x0001156C
		public override void Initialize()
		{
			for (int i = 0; i < 4; i++)
			{
				this.m_matrices[i] = Matrix.CreateTranslation(new Vector3(-0.5f, 0f, -0.5f)) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(new Vector3(0.5f, 0f, 0.5f));
			}
			base.Initialize();
		}

		// Token: 0x060002DA RID: 730 RVA: 0x000133E8 File Offset: 0x000115E8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			if (generator.SubsystemFurnitureBlockBehavior == null)
			{
				return;
			}
			int data = Terrain.ExtractData(value);
			int designIndex = FurnitureBlock.GetDesignIndex(data);
			int rotation = FurnitureBlock.GetRotation(data);
			FurnitureDesign design = generator.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design == null)
			{
				return;
			}
			FurnitureGeometry geometry2 = design.Geometry;
			int mountingFacesMask = design.MountingFacesMask;
			for (int i = 0; i < 6; i++)
			{
				int num = CellFace.OppositeFace((i < 4) ? ((i + rotation) % 4) : i);
				byte b = (byte)(LightingManager.LightIntensityByLightValueAndFace[15 + 16 * num] * 255f);
				Color color = new Color(b, b, b);
				if (geometry2.SubsetOpaqueByFace[i] != null)
				{
					generator.GenerateShadedMeshVertices(this, x, y, z, geometry2.SubsetOpaqueByFace[i], color, new Matrix?(this.m_matrices[rotation]), this.m_facesMaps[rotation], geometry.OpaqueSubsetsByFace[num]);
				}
				if (geometry2.SubsetAlphaTestByFace[i] != null)
				{
					generator.GenerateShadedMeshVertices(this, x, y, z, geometry2.SubsetAlphaTestByFace[i], color, new Matrix?(this.m_matrices[rotation]), this.m_facesMaps[rotation], geometry.AlphaTestSubsetsByFace[num]);
				}
				int num2 = CellFace.OppositeFace((i < 4) ? ((i - rotation + 4) % 4) : i);
				if ((mountingFacesMask & 1 << num2) != 0)
				{
					generator.GenerateWireVertices(value, x, y, z, i, 0f, Vector2.Zero, geometry.SubsetOpaque);
				}
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00013558 File Offset: 0x00011758
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			if (environmentData.SubsystemTerrain == null)
			{
				return;
			}
			int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
			FurnitureDesign design = environmentData.SubsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design == null)
			{
				return;
			}
			Matrix matrix2 = Matrix.CreateTranslation(new Vector3
			{
				X = -0.5f * (float)(design.Box.Left + design.Box.Right) / (float)design.Resolution,
				Y = -0.5f * (float)(design.Box.Top + design.Box.Bottom) / (float)design.Resolution,
				Z = -0.5f * (float)(design.Box.Near + design.Box.Far) / (float)design.Resolution
			} * size) * matrix;
			FurnitureGeometry geometry = design.Geometry;
			for (int i = 0; i < 6; i++)
			{
				float s = LightingManager.LightIntensityByLightValueAndFace[environmentData.Light + 16 * CellFace.OppositeFace(i)];
				Color color2 = Color.MultiplyColorOnly(color, s);
				if (geometry.SubsetOpaqueByFace[i] != null)
				{
					BlocksManager.DrawMeshBlock(primitivesRenderer, geometry.SubsetOpaqueByFace[i], color2, size, ref matrix2, environmentData);
				}
				if (geometry.SubsetAlphaTestByFace[i] != null)
				{
					BlocksManager.DrawMeshBlock(primitivesRenderer, geometry.SubsetAlphaTestByFace[i], color2, size, ref matrix2, environmentData);
				}
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000136CC File Offset: 0x000118CC
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			if (subsystemTerrain != null)
			{
				int data = Terrain.ExtractData(value);
				int rotation = FurnitureBlock.GetRotation(data);
				int designIndex = FurnitureBlock.GetDesignIndex(data);
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					return (1 << this.m_reverseFacesMaps[rotation][face] & design.TransparentFacesMask) != 0;
				}
			}
			return false;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0001371C File Offset: 0x0001191C
		public override int GetShadowStrength(int value)
		{
			int data = Terrain.ExtractData(value);
			if (FurnitureBlock.GetIsLightEmitter(data))
			{
				return -99;
			}
			return FurnitureBlock.GetShadowStrengthFactor(data) * 3 + 1;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00013745 File Offset: 0x00011945
		public override int GetEmittedLightAmount(int value)
		{
			if (!FurnitureBlock.GetIsLightEmitter(Terrain.ExtractData(value)))
			{
				return 0;
			}
			return 15;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00013758 File Offset: 0x00011958
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			if (subsystemTerrain != null)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					if (!string.IsNullOrEmpty(design.Name))
					{
						return design.Name;
					}
					return design.GetDefaultName();
				}
			}
			return "家具";
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x000137A4 File Offset: 0x000119A4
		public override bool IsInteractive(SubsystemTerrain subsystemTerrain, int value)
		{
			if (subsystemTerrain != null)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					return design.InteractionMode == FurnitureInteractionMode.Multistate || design.InteractionMode == FurnitureInteractionMode.ElectricButton || design.InteractionMode == FurnitureInteractionMode.ElectricSwitch || design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate;
				}
			}
			return base.IsInteractive(subsystemTerrain, value);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00013800 File Offset: 0x00011A00
		public override string GetSoundMaterialName(SubsystemTerrain subsystemTerrain, int value)
		{
			if (subsystemTerrain != null)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					int mainValue = design.MainValue;
					int num = Terrain.ExtractContents(mainValue);
					return BlocksManager.Blocks[num].GetSoundMaterialName(subsystemTerrain, mainValue);
				}
			}
			return base.GetSoundMaterialName(subsystemTerrain, value);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00013854 File Offset: 0x00011A54
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain subsystemTerrain, int value)
		{
			if (subsystemTerrain != null)
			{
				int data = Terrain.ExtractData(value);
				int designIndex = FurnitureBlock.GetDesignIndex(data);
				int rotation = FurnitureBlock.GetRotation(data);
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					return design.GetCollisionBoxes(rotation);
				}
			}
			return base.GetCustomCollisionBoxes(subsystemTerrain, value);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0001389C File Offset: 0x00011A9C
		public override BoundingBox[] GetCustomInteractionBoxes(SubsystemTerrain subsystemTerrain, int value)
		{
			if (subsystemTerrain != null)
			{
				int data = Terrain.ExtractData(value);
				int designIndex = FurnitureBlock.GetDesignIndex(data);
				int rotation = FurnitureBlock.GetRotation(data);
				FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					return design.GetInteractionBoxes(rotation);
				}
			}
			return base.GetCustomInteractionBoxes(subsystemTerrain, value);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000138E4 File Offset: 0x00011AE4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int faceTextureSlot = this.GetFaceTextureSlot(4, value);
			int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
			FurnitureDesign design = subsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design != null)
			{
				int mainValue = design.MainValue;
				int num = Terrain.ExtractContents(mainValue);
				return BlocksManager.Blocks[num].CreateDebrisParticleSystem(subsystemTerrain, position, mainValue, strength);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, faceTextureSlot);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00013950 File Offset: 0x00011B50
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int rotation = 0;
			if (raycastResult.CellFace.Face < 4)
			{
				rotation = CellFace.OppositeFace(raycastResult.CellFace.Face);
			}
			else
			{
				Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
				float num = Vector3.Dot(forward, Vector3.UnitZ);
				float num2 = Vector3.Dot(forward, Vector3.UnitX);
				float num3 = Vector3.Dot(forward, -Vector3.UnitZ);
				float num4 = Vector3.Dot(forward, -Vector3.UnitX);
				if (num == MathUtils.Max(num, num2, num3, num4))
				{
					rotation = 0;
				}
				else if (num2 == MathUtils.Max(num, num2, num3, num4))
				{
					rotation = 1;
				}
				else if (num3 == MathUtils.Max(num, num2, num3, num4))
				{
					rotation = 2;
				}
				else if (num4 == MathUtils.Max(num, num2, num3, num4))
				{
					rotation = 3;
				}
			}
			int data = FurnitureBlock.SetRotation(Terrain.ExtractData(value), rotation);
			return new BlockPlacementData
			{
				CellFace = raycastResult.CellFace,
				Value = Terrain.ReplaceData(value, data)
			};
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00013A68 File Offset: 0x00011C68
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int data = Terrain.ExtractData(oldValue);
			data = FurnitureBlock.SetRotation(data, 0);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(227, 0, data),
				Count = 1
			});
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00013AB4 File Offset: 0x00011CB4
		public override float GetIconViewScale(int value, DrawBlockEnvironmentData environmentData)
		{
			if (environmentData.SubsystemTerrain != null)
			{
				int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
				FurnitureDesign design = environmentData.SubsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
				if (design != null)
				{
					float num = (float)design.Resolution / (float)MathUtils.Max(design.Box.Width, design.Box.Height, design.Box.Depth);
					return this.DefaultIconViewScale * num;
				}
			}
			return base.GetIconViewScale(value, environmentData);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00013B2C File Offset: 0x00011D2C
		public int? GetPaintColor(int value)
		{
			return null;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00013B44 File Offset: 0x00011D44
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			int designIndex = FurnitureBlock.GetDesignIndex(data);
			FurnitureDesign design = terrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design != null)
			{
				List<FurnitureDesign> list = design.CloneChain();
				foreach (FurnitureDesign item in list)
				{
					item.Paint(color);
				}
				FurnitureDesign furnitureDesign = terrain.SubsystemFurnitureBlockBehavior.TryAddDesignChain(list[0], true);
				if (furnitureDesign != null)
				{
					int data2 = FurnitureBlock.SetDesignIndex(data, furnitureDesign.Index, furnitureDesign.ShadowStrengthFactor, furnitureDesign.IsLightEmitter);
					CommonLib.Net.QueuePackage(new FurniturePackage(list[0], true));
					return Terrain.ReplaceData(value, data2);
				}
				this.DisplayError();
			}
			return value;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00013C1C File Offset: 0x00011E1C
		public override CraftingRecipe GetAdHocCraftingRecipe(SubsystemTerrain terrain, string[] ingredients, float heatLevel, ComponentPlayer player)
		{
			if (heatLevel != 0f)
			{
				return null;
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			List<FurnitureDesign> list = new List<FurnitureDesign>();
			for (int i = 0; i < ingredients.Length; i++)
			{
				if (!string.IsNullOrEmpty(ingredients[i]))
				{
					string craftingId;
					int? data;
					CraftingRecipesManager.DecodeIngredient(ingredients[i], out craftingId, out data);
					if (craftingId == BlocksManager.Blocks[227].CraftingId)
					{
						FurnitureDesign design = terrain.SubsystemFurnitureBlockBehavior.GetDesign(FurnitureBlock.GetDesignIndex(data.GetValueOrDefault()));
						if (design == null)
						{
							return null;
						}
						list.Add(design);
					}
					else if (craftingId == BlocksManager.Blocks[142].CraftingId)
					{
						num++;
					}
					else if (craftingId == BlocksManager.Blocks[141].CraftingId)
					{
						num2++;
					}
					else
					{
						if (!(craftingId == BlocksManager.Blocks[133].CraftingId))
						{
							return null;
						}
						num3++;
					}
				}
			}
			if (list.Count == 1 && num == 1 && num2 == 0 && num3 == 0)
			{
				FurnitureDesign furnitureDesign = list[0].Clone();
				furnitureDesign.InteractionMode = FurnitureInteractionMode.ElectricButton;
				FurnitureDesign furnitureDesign2 = terrain.SubsystemFurnitureBlockBehavior.TryAddDesignChain(furnitureDesign, true);
				if (furnitureDesign2 == null)
				{
					this.DisplayError();
					return null;
				}
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureDesign2, true));
				return new CraftingRecipe
				{
					ResultValue = Terrain.MakeBlockValue(227, 0, FurnitureBlock.SetDesignIndex(0, furnitureDesign2.Index, furnitureDesign2.ShadowStrengthFactor, furnitureDesign2.IsLightEmitter)),
					ResultCount = 1,
					Description = LanguageControl.Get(base.GetType().Name, 0),
					Ingredients = (string[])ingredients.Clone()
				};
			}
			else if (list.Count == 2 && num == 0 && num2 == 1 && num3 == 0)
			{
				List<FurnitureDesign> list2 = (from d in list
				select d.Clone()).ToList<FurnitureDesign>();
				for (int j = 0; j < list2.Count; j++)
				{
					list2[j].InteractionMode = FurnitureInteractionMode.ElectricSwitch;
					list2[j].LinkedDesign = list2[(j + 1) % list2.Count];
				}
				FurnitureDesign furnitureDesign3 = terrain.SubsystemFurnitureBlockBehavior.TryAddDesignChain(list2[0], true);
				if (furnitureDesign3 == null)
				{
					this.DisplayError();
					return null;
				}
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureDesign3, true));
				return new CraftingRecipe
				{
					ResultValue = Terrain.MakeBlockValue(227, 0, FurnitureBlock.SetDesignIndex(0, furnitureDesign3.Index, furnitureDesign3.ShadowStrengthFactor, furnitureDesign3.IsLightEmitter)),
					ResultCount = 1,
					Description = LanguageControl.Get(base.GetType().Name, 0),
					Ingredients = (string[])ingredients.Clone()
				};
			}
			else
			{
				if (list.Count < 2 || num != 0 || num2 != 0 || num3 > 1)
				{
					return null;
				}
				List<FurnitureDesign> list3 = (from d in list
				select d.Clone()).ToList<FurnitureDesign>();
				for (int k = 0; k < list3.Count; k++)
				{
					list3[k].InteractionMode = ((num3 == 0) ? FurnitureInteractionMode.Multistate : FurnitureInteractionMode.ConnectedMultistate);
					list3[k].LinkedDesign = list3[(k + 1) % list3.Count];
				}
				FurnitureDesign furnitureDesign4 = terrain.SubsystemFurnitureBlockBehavior.TryAddDesignChain(list3[0], true);
				if (furnitureDesign4 == null)
				{
					this.DisplayError();
					return null;
				}
				CommonLib.Net.QueuePackage(new FurniturePackage(furnitureDesign4, true));
				return new CraftingRecipe
				{
					ResultValue = Terrain.MakeBlockValue(227, 0, FurnitureBlock.SetDesignIndex(0, furnitureDesign4.Index, furnitureDesign4.ShadowStrengthFactor, furnitureDesign4.IsLightEmitter)),
					ResultCount = 1,
					Description = LanguageControl.Get(base.GetType().Name, 0),
					Ingredients = (string[])ingredients.Clone()
				};
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00014028 File Offset: 0x00012228
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
			FurnitureDesign design = subsystemElectricity.SubsystemTerrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design != null)
			{
				if (design.InteractionMode == FurnitureInteractionMode.Multistate || design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate)
				{
					return new MultistateFurnitureElectricElement(subsystemElectricity, new Point3(x, y, z));
				}
				if (design.InteractionMode == FurnitureInteractionMode.ElectricButton)
				{
					return new ButtonFurnitureElectricElement(subsystemElectricity, new Point3(x, y, z));
				}
				if (design.InteractionMode == FurnitureInteractionMode.ElectricSwitch)
				{
					return new SwitchFurnitureElectricElement(subsystemElectricity, new Point3(x, y, z), value);
				}
			}
			return null;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000140B0 File Offset: 0x000122B0
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int rotation = FurnitureBlock.GetRotation(data);
			int designIndex = FurnitureBlock.GetDesignIndex(data);
			FurnitureDesign design = terrain.SubsystemFurnitureBlockBehavior.GetDesign(designIndex);
			if (design != null)
			{
				int num = CellFace.OppositeFace((face < 4) ? ((face - rotation + 4) % 4) : face);
				if ((design.MountingFacesMask & 1 << num) != 0 && SubsystemElectricity.GetConnectorDirection(face, 0, connectorFace) != null)
				{
					Point3 point = CellFace.FaceToPoint3(face);
					int cellValue = terrain.Terrain.GetCellValue(x - point.X, y - point.Y, z - point.Z);
					if (!BlocksManager.Blocks[Terrain.ExtractContents(cellValue)].IsFaceTransparent(terrain, CellFace.OppositeFace(num), cellValue))
					{
						if (design.InteractionMode == FurnitureInteractionMode.Multistate || design.InteractionMode == FurnitureInteractionMode.ConnectedMultistate)
						{
							return new ElectricConnectorType?(ElectricConnectorType.Input);
						}
						if (design.InteractionMode == FurnitureInteractionMode.ElectricButton || design.InteractionMode == FurnitureInteractionMode.ElectricSwitch)
						{
							return new ElectricConnectorType?(ElectricConnectorType.Output);
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000141B1 File Offset: 0x000123B1
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000141B8 File Offset: 0x000123B8
		public void DisplayError()
		{
			DialogsManager.Alert(LanguageControl.Get(base.GetType().Name, 1), null);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000141D1 File Offset: 0x000123D1
		public static int GetRotation(int data)
		{
			return data & 3;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000141D6 File Offset: 0x000123D6
		public static int SetRotation(int data, int rotation)
		{
			return (data & -4) | (rotation & 3);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000141E0 File Offset: 0x000123E0
		public static int GetDesignIndex(int data)
		{
			return data >> 15 << 10 | (data >> 2 & 1023);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000141F4 File Offset: 0x000123F4
		public static int SetDesignIndex(int data, int designIndex, int shadowStrengthFactor, bool isLightEmitter)
		{
			int IndexI3 = designIndex >> 10;
			int IndexI4 = designIndex & 1023;
			data = ((data & 3) | (IndexI4 & 1023) << 2);
			data = ((data & 4095) | (shadowStrengthFactor & 3) << 12);
			data = ((data & 16383) | ((((isLightEmitter > false) ? 1 : 0) << 14) ? 1 : 0));
			data = ((data & 32767) | IndexI3 << 15);
			return data;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00014250 File Offset: 0x00012450
		public static FurnitureDesign GetDesign(SubsystemFurnitureBlockBehavior subsystemFurnitureBlockBehavior, int value)
		{
			int designIndex = FurnitureBlock.GetDesignIndex(Terrain.ExtractData(value));
			return subsystemFurnitureBlockBehavior.GetDesign(designIndex);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00014270 File Offset: 0x00012470
		public static int GetShadowStrengthFactor(int data)
		{
			return data >> 12 & 3;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00014278 File Offset: 0x00012478
		public static bool GetIsLightEmitter(int data)
		{
			return (data >> 14 & 1) != 0;
		}

		// Token: 0x04000167 RID: 359
		public const int Index = 227;

		// Token: 0x04000168 RID: 360
		public Matrix[] m_matrices = new Matrix[4];

		// Token: 0x04000169 RID: 361
		public int[][] m_facesMaps = new int[][]
		{
			new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5
			},
			new int[]
			{
				1,
				2,
				3,
				0,
				4,
				5
			},
			new int[]
			{
				2,
				3,
				0,
				1,
				4,
				5
			},
			new int[]
			{
				3,
				0,
				1,
				2,
				4,
				5
			}
		};

		// Token: 0x0400016A RID: 362
		public int[][] m_reverseFacesMaps = new int[][]
		{
			new int[]
			{
				0,
				1,
				2,
				3,
				4,
				5
			},
			new int[]
			{
				3,
				0,
				1,
				2,
				4,
				5
			},
			new int[]
			{
				2,
				3,
				0,
				1,
				4,
				5
			},
			new int[]
			{
				1,
				2,
				3,
				0,
				4,
				5
			}
		};
	}
}
