using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200006B RID: 107
	public abstract class FenceGateBlock : Block, IElectricElementBlock, IPaintableBlock
	{
		// Token: 0x06000268 RID: 616 RVA: 0x00010B80 File Offset: 0x0000ED80
		public FenceGateBlock(string modelName, float pivotDistance, bool doubleSided, bool useAlphaTest, int coloredTextureSlot, Color postColor, Color unpaintedColor)
		{
			this.m_modelName = modelName;
			this.m_pivotDistance = pivotDistance;
			this.m_doubleSided = doubleSided;
			this.m_useAlphaTest = useAlphaTest;
			this.m_coloredTextureSlot = coloredTextureSlot;
			this.m_postColor = postColor;
			this.m_unpaintedColor = unpaintedColor;
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00010C08 File Offset: 0x0000EE08
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Post", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Planks", true).ParentBone);
			for (int i = 0; i < 16; i++)
			{
				int rotation = FenceGateBlock.GetRotation(i);
				bool open = FenceGateBlock.GetOpen(i);
				bool rightHanded = FenceGateBlock.GetRightHanded(i);
				float num = (float)((!rightHanded) ? 1 : -1);
				Matrix identity = Matrix.Identity;
				identity *= Matrix.CreateScale(0f - num, 1f, 1f);
				identity *= Matrix.CreateTranslation((0.5f - this.m_pivotDistance) * num, 0f, 0f) * Matrix.CreateRotationY(open ? (num * 3.1415927f / 2f) : 0f) * Matrix.CreateTranslation((0f - (0.5f - this.m_pivotDistance)) * num, 0f, 0f);
				identity *= Matrix.CreateTranslation(0f, 0f, 0f) * Matrix.CreateRotationY((float)rotation * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_blockMeshes[i] = new BlockMesh();
				this.m_blockMeshes[i].AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform * identity, false, !rightHanded, false, false, this.m_postColor);
				this.m_blockMeshes[i].AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * identity, false, !rightHanded, false, false, Color.White);
				if (this.m_doubleSided)
				{
					this.m_blockMeshes[i].AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * identity, false, rightHanded, false, true, Color.White);
				}
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendBlockMesh(this.m_blockMeshes[i]);
				this.m_blockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				BoundingBox boundingBox = this.m_blockMeshes[i].CalculateBoundingBox();
				Vector3 min = boundingBox.Min;
				Vector3 max = boundingBox.Max;
				min.X = MathUtils.Saturate(min.X);
				min.Y = MathUtils.Saturate(min.Y);
				min.Z = MathUtils.Saturate(min.Z);
				max.X = MathUtils.Saturate(max.X);
				max.Y = MathUtils.Saturate(max.Y);
				max.Z = MathUtils.Saturate(max.Z);
				boundingBox.Min = min;
				boundingBox.Max = max;
				this.m_collisionBoxes[i] = new BoundingBox[]
				{
					boundingBox
				};
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, this.m_postColor);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			if (this.m_doubleSided)
			{
				this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.5f, 0f), false, true, false, true, Color.White);
			}
			this.m_standaloneColoredBlockMesh.AppendBlockMesh(this.m_standaloneBlockMesh);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000110F0 File Offset: 0x0000F2F0
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = FenceGateBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00011118 File Offset: 0x0000F318
		public override string GetCategory(int value)
		{
			if (FenceGateBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011147 File Offset: 0x0000F347
		public override IEnumerable<int> GetCreativeValues()
		{
			FenceGateBlock.<GetCreativeValues>d__16 <GetCreativeValues>d__ = new FenceGateBlock.<GetCreativeValues>d__16(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00011158 File Offset: 0x0000F358
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int data = FenceGateBlock.SetVariant(Terrain.ExtractData(oldValue), 0);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, data),
				Count = 1
			});
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000111A4 File Offset: 0x0000F3A4
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = Vector3.Dot(forward, Vector3.UnitZ);
			float num2 = Vector3.Dot(forward, Vector3.UnitX);
			float num3 = Vector3.Dot(forward, -Vector3.UnitZ);
			float num4 = Vector3.Dot(forward, -Vector3.UnitX);
			int num5 = 0;
			if (num == MathUtils.Max(num, num2, num3, num4))
			{
				num5 = 2;
			}
			else if (num2 == MathUtils.Max(num, num2, num3, num4))
			{
				num5 = 3;
			}
			else if (num3 == MathUtils.Max(num, num2, num3, num4))
			{
				num5 = 0;
			}
			else if (num4 == MathUtils.Max(num, num2, num3, num4))
			{
				num5 = 1;
			}
			Point3 point = CellFace.FaceToPoint3(raycastResult.CellFace.Face);
			int num6 = raycastResult.CellFace.X + point.X;
			int y = raycastResult.CellFace.Y + point.Y;
			int num7 = raycastResult.CellFace.Z + point.Z;
			int num8 = 0;
			int num9 = 0;
			switch (num5)
			{
			case 0:
				num8 = -1;
				break;
			case 1:
				num9 = 1;
				break;
			case 2:
				num8 = 1;
				break;
			default:
				num9 = -1;
				break;
			}
			int cellValue = subsystemTerrain.Terrain.GetCellValue(num6 + num8, y, num7 + num9);
			int cellValue2 = subsystemTerrain.Terrain.GetCellValue(num6 - num8, y, num7 - num9);
			Block block = BlocksManager.Blocks[Terrain.ExtractContents(cellValue)];
			Block block2 = BlocksManager.Blocks[Terrain.ExtractContents(cellValue2)];
			int data = Terrain.ExtractData(cellValue);
			int data2 = Terrain.ExtractData(cellValue2);
			bool rightHanded = (block is FenceGateBlock && FenceGateBlock.GetRotation(data) == num5) || ((!(block2 is FenceGateBlock) || FenceGateBlock.GetRotation(data2) != num5) && !block.IsCollidable);
			int data3 = FenceGateBlock.SetRightHanded(FenceGateBlock.SetOpen(FenceGateBlock.SetRotation(Terrain.ExtractData(value), num5), false), rightHanded);
			return new BlockPlacementData
			{
				Value = Terrain.ReplaceData(Terrain.ReplaceContents(0, this.BlockIndex), data3),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600026F RID: 623 RVA: 0x000113C4 File Offset: 0x0000F5C4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = FenceGateBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.DefaultTextureSlot);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00011420 File Offset: 0x0000F620
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int variant = FenceGateBlock.GetVariant(data);
			int? color = FenceGateBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[variant], SubsystemPalette.GetColor(generator, color), null, this.m_useAlphaTest ? geometry.SubsetAlphaTest : geometry.SubsetOpaque);
			}
			else
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[variant], this.m_unpaintedColor, null, this.m_useAlphaTest ? geometry.SubsetAlphaTest : geometry.SubsetOpaque);
			}
			generator.GenerateWireVertices(value, x, y, z, FenceGateBlock.GetHingeFace(data), this.m_pivotDistance * 2f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000114EC File Offset: 0x0000F6EC
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = FenceGateBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color * this.m_unpaintedColor, size, ref matrix, environmentData);
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001154D File Offset: 0x0000F74D
		public int? GetPaintColor(int value)
		{
			return FenceGateBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0001155C File Offset: 0x0000F75C
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, FenceGateBlock.SetColor(data, color));
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00011580 File Offset: 0x0000F780
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int variant = FenceGateBlock.GetVariant(Terrain.ExtractData(value));
			return this.m_collisionBoxes[variant];
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000115A4 File Offset: 0x0000F7A4
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			return new FenceGateElectricElement(subsystemElectricity, new CellFace(x, y, z, FenceGateBlock.GetHingeFace(data)));
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000115D0 File Offset: 0x0000F7D0
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int hingeFace = FenceGateBlock.GetHingeFace(Terrain.ExtractData(value));
			if (face == hingeFace)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000115FD File Offset: 0x0000F7FD
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00011604 File Offset: 0x0000F804
		public static int GetRotation(int data)
		{
			return data & 3;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00011609 File Offset: 0x0000F809
		public static bool GetOpen(int data)
		{
			return (data & 4) != 0;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00011611 File Offset: 0x0000F811
		public static bool GetRightHanded(int data)
		{
			return (data & 8) == 0;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00011619 File Offset: 0x0000F819
		public static int SetRotation(int data, int rotation)
		{
			return (data & -4) | (rotation & 3);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00011623 File Offset: 0x0000F823
		public static int SetOpen(int data, bool open)
		{
			if (!open)
			{
				return data & -5;
			}
			return data | 4;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00011630 File Offset: 0x0000F830
		public static int SetRightHanded(int data, bool rightHanded)
		{
			if (rightHanded)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00011640 File Offset: 0x0000F840
		public static int GetHingeFace(int data)
		{
			int rotation = FenceGateBlock.GetRotation(data);
			int num = (rotation - 1 < 0) ? 3 : (rotation - 1);
			if (!FenceGateBlock.GetRightHanded(data))
			{
				num = CellFace.OppositeFace(num);
			}
			return num;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00011671 File Offset: 0x0000F871
		public static int GetVariant(int data)
		{
			return data & 15;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00011677 File Offset: 0x0000F877
		public static int SetVariant(int data, int variant)
		{
			return (data & -16) | (variant & 15);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00011684 File Offset: 0x0000F884
		public static int? GetColor(int data)
		{
			if ((data & 16) != 0)
			{
				return new int?(data >> 5 & 15);
			}
			return null;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000116AC File Offset: 0x0000F8AC
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -497) | 16 | (color.Value & 15) << 5;
			}
			return data & -497;
		}

		// Token: 0x0400013F RID: 319
		public float m_pivotDistance;

		// Token: 0x04000140 RID: 320
		public string m_modelName;

		// Token: 0x04000141 RID: 321
		public bool m_doubleSided;

		// Token: 0x04000142 RID: 322
		public bool m_useAlphaTest;

		// Token: 0x04000143 RID: 323
		public int m_coloredTextureSlot;

		// Token: 0x04000144 RID: 324
		public Color m_postColor;

		// Token: 0x04000145 RID: 325
		public Color m_unpaintedColor;

		// Token: 0x04000146 RID: 326
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000147 RID: 327
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x04000148 RID: 328
		public BlockMesh[] m_blockMeshes = new BlockMesh[16];

		// Token: 0x04000149 RID: 329
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[16];

		// Token: 0x0400014A RID: 330
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[16][];
	}
}
