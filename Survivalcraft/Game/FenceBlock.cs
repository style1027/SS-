using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200006A RID: 106
	public abstract class FenceBlock : Block, IPaintableBlock
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0001003C File Offset: 0x0000E23C
		public FenceBlock(string modelName, bool doubleSidedPlanks, bool useAlphaTest, int coloredTextureSlot, Color postColor, Color unpaintedColor)
		{
			this.m_modelName = modelName;
			this.m_doubleSidedPlanks = doubleSidedPlanks;
			this.m_useAlphaTest = useAlphaTest;
			this.m_coloredTextureSlot = coloredTextureSlot;
			this.m_postColor = postColor;
			this.m_unpaintedColor = unpaintedColor;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000100BC File Offset: 0x0000E2BC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Post", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Planks", true).ParentBone);
			for (int i = 0; i < 16; i++)
			{
				bool num = (i & 1) != 0;
				bool flag = (i & 2) != 0;
				bool flag2 = (i & 4) != 0;
				bool flag3 = (i & 8) != 0;
				List<BoundingBox> list = new List<BoundingBox>();
				Matrix j = Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				BlockMesh blockMesh = new BlockMesh();
				blockMesh.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				BoundingBox item = blockMesh.CalculateBoundingBox();
				Vector3 min = item.Min;
				Vector3 max = item.Max;
				min.X -= 0.1f;
				min.Z -= 0.1f;
				max.X += 0.1f;
				max.Z += 0.1f;
				item.Min = min;
				item.Max = max;
				list.Add(item);
				BlockMesh blockMesh2 = new BlockMesh();
				if (num)
				{
					BlockMesh blockMesh3 = new BlockMesh();
					Matrix m2 = Matrix.CreateRotationY(0f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
					blockMesh3.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m2, false, false, false, false, Color.White);
					if (this.m_doubleSidedPlanks)
					{
						blockMesh3.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m2, false, true, false, true, Color.White);
					}
					blockMesh2.AppendBlockMesh(blockMesh3);
					BoundingBox item2 = blockMesh3.CalculateBoundingBox();
					list.Add(item2);
				}
				if (flag)
				{
					BlockMesh blockMesh4 = new BlockMesh();
					Matrix m3 = Matrix.CreateRotationY(3.1415927f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
					blockMesh4.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m3, false, false, false, false, Color.White);
					if (this.m_doubleSidedPlanks)
					{
						blockMesh4.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m3, false, true, false, true, Color.White);
					}
					blockMesh2.AppendBlockMesh(blockMesh4);
					BoundingBox item3 = blockMesh4.CalculateBoundingBox();
					list.Add(item3);
				}
				if (flag2)
				{
					BlockMesh blockMesh5 = new BlockMesh();
					Matrix m4 = Matrix.CreateRotationY(4.712389f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
					blockMesh5.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m4, false, false, false, false, Color.White);
					if (this.m_doubleSidedPlanks)
					{
						blockMesh5.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m4, false, true, false, true, Color.White);
					}
					blockMesh2.AppendBlockMesh(blockMesh5);
					BoundingBox item4 = blockMesh5.CalculateBoundingBox();
					list.Add(item4);
				}
				if (flag3)
				{
					BlockMesh blockMesh6 = new BlockMesh();
					Matrix m5 = Matrix.CreateRotationY(1.5707964f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
					blockMesh6.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m5, false, false, false, false, Color.White);
					if (this.m_doubleSidedPlanks)
					{
						blockMesh6.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * m5, false, true, false, true, Color.White);
					}
					blockMesh2.AppendBlockMesh(blockMesh6);
					BoundingBox item5 = blockMesh6.CalculateBoundingBox();
					list.Add(item5);
				}
				blockMesh.ModulateColor(this.m_postColor, -1);
				this.m_blockMeshes[i] = new BlockMesh();
				this.m_blockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_blockMeshes[i].AppendBlockMesh(blockMesh2);
				this.m_blockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_blockMeshes[i].GenerateSidesData();
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_coloredBlockMeshes[i].AppendBlockMesh(blockMesh2);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].GenerateSidesData();
				this.m_collisionBoxes[i] = list.ToArray();
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(-0.5f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(0f) * Matrix.CreateTranslation(-0.5f, -0.5f, 0f), false, false, false, false, Color.White);
			if (this.m_doubleSidedPlanks)
			{
				this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(0f) * Matrix.CreateTranslation(-0.5f, -0.5f, 0f), false, true, false, true, Color.White);
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(3.1415927f) * Matrix.CreateTranslation(0.5f, -0.5f, 0f), false, false, false, false, Color.White);
			if (this.m_doubleSidedPlanks)
			{
				this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Planks", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateRotationY(3.1415927f) * Matrix.CreateTranslation(0.5f, -0.5f, 0f), false, true, false, true, Color.White);
			}
			this.m_standaloneColoredBlockMesh.AppendBlockMesh(this.m_standaloneBlockMesh);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00010880 File Offset: 0x0000EA80
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = FenceBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x0600025A RID: 602 RVA: 0x000108A8 File Offset: 0x0000EAA8
		public override string GetCategory(int value)
		{
			if (FenceBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000108D7 File Offset: 0x0000EAD7
		public override IEnumerable<int> GetCreativeValues()
		{
			FenceBlock.<GetCreativeValues>d__15 <GetCreativeValues>d__ = new FenceBlock.<GetCreativeValues>d__15(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x000108E8 File Offset: 0x0000EAE8
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int data = FenceBlock.SetVariant(Terrain.ExtractData(oldValue), 0);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, data),
				Count = 1
			});
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00010934 File Offset: 0x0000EB34
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = FenceBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.DefaultTextureSlot);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00010990 File Offset: 0x0000EB90
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int variant = FenceBlock.GetVariant(data);
			int? color = FenceBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[variant], SubsystemPalette.GetColor(generator, color), null, this.m_useAlphaTest ? geometry.SubsetAlphaTest : geometry.SubsetOpaque);
				return;
			}
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[variant], this.m_unpaintedColor, null, this.m_useAlphaTest ? geometry.SubsetAlphaTest : geometry.SubsetOpaque);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00010A34 File Offset: 0x0000EC34
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = FenceBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color * this.m_unpaintedColor, size, ref matrix, environmentData);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00010A95 File Offset: 0x0000EC95
		public int? GetPaintColor(int value)
		{
			return FenceBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00010AA4 File Offset: 0x0000ECA4
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, FenceBlock.SetColor(data, color));
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00010AC8 File Offset: 0x0000ECC8
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int variant = FenceBlock.GetVariant(Terrain.ExtractData(value));
			return this.m_collisionBoxes[variant];
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00010AEC File Offset: 0x0000ECEC
		public virtual bool ShouldConnectTo(int value)
		{
			int num = Terrain.ExtractContents(value);
			Block block = BlocksManager.Blocks[num];
			return block is FenceBlock || block is FenceGateBlock;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00010B1B File Offset: 0x0000ED1B
		public static int GetVariant(int data)
		{
			return data & 15;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00010B21 File Offset: 0x0000ED21
		public static int SetVariant(int data, int variant)
		{
			return (data & -16) | (variant & 15);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00010B2C File Offset: 0x0000ED2C
		public static int? GetColor(int data)
		{
			if ((data & 16) != 0)
			{
				return new int?(data >> 5 & 15);
			}
			return null;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00010B54 File Offset: 0x0000ED54
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -497) | 16 | (color.Value & 15) << 5;
			}
			return data & -497;
		}

		// Token: 0x04000134 RID: 308
		public string m_modelName;

		// Token: 0x04000135 RID: 309
		public bool m_doubleSidedPlanks;

		// Token: 0x04000136 RID: 310
		public bool m_useAlphaTest;

		// Token: 0x04000137 RID: 311
		public int m_coloredTextureSlot;

		// Token: 0x04000138 RID: 312
		public Color m_postColor;

		// Token: 0x04000139 RID: 313
		public Color m_unpaintedColor;

		// Token: 0x0400013A RID: 314
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x0400013B RID: 315
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x0400013C RID: 316
		public BlockMesh[] m_blockMeshes = new BlockMesh[16];

		// Token: 0x0400013D RID: 317
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[16];

		// Token: 0x0400013E RID: 318
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[16][];
	}
}
