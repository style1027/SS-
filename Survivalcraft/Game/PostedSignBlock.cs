using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000D3 RID: 211
	public abstract class PostedSignBlock : SignBlock, IElectricElementBlock, IPaintableBlock
	{
		// Token: 0x06000474 RID: 1140 RVA: 0x0001A818 File Offset: 0x00018A18
		public PostedSignBlock(string modelName, int coloredTextureSlot, int attachedSignBlockIndex)
		{
			this.m_modelName = modelName;
			this.m_coloredTextureSlot = coloredTextureSlot;
			this.m_attachedSignBlockIndex = attachedSignBlockIndex;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001A8A4 File Offset: 0x00018AA4
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Sign", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Post", true).ParentBone);
			Matrix boneAbsoluteTransform3 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Surface", true).ParentBone);
			for (int i = 0; i < 16; i++)
			{
				bool hanging = PostedSignBlock.GetHanging(i);
				Matrix j = Matrix.CreateRotationY((float)PostedSignBlock.GetDirection(i) * 3.1415927f / 4f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				if (hanging)
				{
					j *= Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, 1f, 0f);
				}
				this.m_directions[i] = j.Forward;
				BlockMesh blockMesh = new BlockMesh();
				blockMesh.AppendModelMeshPart(model.FindMesh("Sign", true).MeshParts[0], boneAbsoluteTransform * j, false, hanging, false, false, Color.White);
				BlockMesh blockMesh2 = new BlockMesh();
				blockMesh2.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform2 * j, false, hanging, false, false, Color.White);
				this.m_blockMeshes[i] = new BlockMesh();
				this.m_blockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_blockMeshes[i].AppendBlockMesh(blockMesh2);
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendBlockMesh(this.m_blockMeshes[i]);
				this.m_blockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				this.m_collisionBoxes[i] = new BoundingBox[2];
				this.m_collisionBoxes[i][0] = blockMesh.CalculateBoundingBox();
				this.m_collisionBoxes[i][1] = blockMesh2.CalculateBoundingBox();
				this.m_surfaceMeshes[i] = new BlockMesh();
				this.m_surfaceMeshes[i].AppendModelMeshPart(model.FindMesh("Surface", true).MeshParts[0], boneAbsoluteTransform3 * j, false, hanging, false, false, Color.White);
				this.m_surfaceNormals[i] = -j.Forward;
				if (hanging)
				{
					for (int k = 0; k < this.m_surfaceMeshes[i].Vertices.Count; k++)
					{
						Vector2 textureCoordinates = this.m_surfaceMeshes[i].Vertices.Array[k].TextureCoordinates;
						textureCoordinates.Y = 1f - textureCoordinates.Y;
						this.m_surfaceMeshes[i].Vertices.Array[k].TextureCoordinates = textureCoordinates;
					}
				}
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Sign", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.6f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Post", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateTranslation(0f, -0.6f, 0f), false, false, false, false, Color.White);
			this.m_standaloneColoredBlockMesh.AppendBlockMesh(this.m_standaloneBlockMesh);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001AD10 File Offset: 0x00018F10
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? color = PostedSignBlock.GetColor(Terrain.ExtractData(value));
			return SubsystemPalette.GetName(subsystemTerrain, color, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001AD38 File Offset: 0x00018F38
		public override string GetCategory(int value)
		{
			if (PostedSignBlock.GetColor(Terrain.ExtractData(value)) == null)
			{
				return base.GetCategory(value);
			}
			return "Painted";
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001AD67 File Offset: 0x00018F67
		public override IEnumerable<int> GetCreativeValues()
		{
			PostedSignBlock.<GetCreativeValues>d__15 <GetCreativeValues>d__ = new PostedSignBlock.<GetCreativeValues>d__15(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001AD78 File Offset: 0x00018F78
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int? color = PostedSignBlock.GetColor(Terrain.ExtractData(oldValue));
			int data = PostedSignBlock.SetColor(0, color);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, data),
				Count = 1
			});
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001ADCC File Offset: 0x00018FCC
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = PostedSignBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.DefaultTextureSlot);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001AE28 File Offset: 0x00019028
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int variant = PostedSignBlock.GetVariant(data);
			int? color = PostedSignBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[variant], SubsystemPalette.GetColor(generator, color), null, geometry.SubsetOpaque);
			}
			else
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[variant], Color.White, null, geometry.SubsetOpaque);
			}
			generator.GenerateWireVertices(value, x, y, z, PostedSignBlock.GetHanging(data) ? 5 : 4, 0.01f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001AED4 File Offset: 0x000190D4
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = PostedSignBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), 1.25f * size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 1.25f * size, ref matrix, environmentData);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001AF36 File Offset: 0x00019136
		public int? GetPaintColor(int value)
		{
			return PostedSignBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001AF44 File Offset: 0x00019144
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, PostedSignBlock.SetColor(data, color));
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001AF68 File Offset: 0x00019168
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int variant = PostedSignBlock.GetVariant(Terrain.ExtractData(value));
			return this.m_collisionBoxes[variant];
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001AF8C File Offset: 0x0001918C
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int? color = PostedSignBlock.GetColor(Terrain.ExtractData(value));
			if (raycastResult.CellFace.Face < 4)
			{
				int data = AttachedSignBlock.SetFace(AttachedSignBlock.SetColor(0, color), raycastResult.CellFace.Face);
				return new BlockPlacementData
				{
					Value = Terrain.MakeBlockValue(this.m_attachedSignBlockIndex, 0, data),
					CellFace = raycastResult.CellFace
				};
			}
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = float.MinValue;
			int direction = 0;
			for (int i = 0; i < 8; i++)
			{
				float num2 = Vector3.Dot(forward, this.m_directions[i]);
				if (num2 > num)
				{
					num = num2;
					direction = i;
				}
			}
			int data2 = PostedSignBlock.SetHanging(PostedSignBlock.SetDirection(PostedSignBlock.SetColor(0, color), direction), raycastResult.CellFace.Face == 5);
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, data2),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001B0A4 File Offset: 0x000192A4
		public override BlockMesh GetSignSurfaceBlockMesh(int data)
		{
			return this.m_surfaceMeshes[PostedSignBlock.GetVariant(data)];
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001B0B3 File Offset: 0x000192B3
		public override Vector3 GetSignSurfaceNormal(int data)
		{
			return this.m_surfaceNormals[PostedSignBlock.GetVariant(data)];
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001B0C8 File Offset: 0x000192C8
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			return new SignElectricElement(subsystemElectricity, new CellFace(x, y, z, PostedSignBlock.GetHanging(data) ? 5 : 4));
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001B0F8 File Offset: 0x000192F8
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if (PostedSignBlock.GetHanging(Terrain.ExtractData(value)))
			{
				if (face != 5 || SubsystemElectricity.GetConnectorDirection(face, 0, connectorFace) == null)
				{
					return null;
				}
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			else
			{
				if (face != 4 || SubsystemElectricity.GetConnectorDirection(face, 0, connectorFace) == null)
				{
					return null;
				}
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001B161 File Offset: 0x00019361
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001B168 File Offset: 0x00019368
		public static int GetDirection(int data)
		{
			return data & 7;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001B16D File Offset: 0x0001936D
		public static int SetDirection(int data, int direction)
		{
			return (data & -8) | (direction & 7);
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001B177 File Offset: 0x00019377
		public static bool GetHanging(int data)
		{
			return (data & 8) != 0;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001B17F File Offset: 0x0001937F
		public static int SetHanging(int data, bool hanging)
		{
			if (!hanging)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001B18C File Offset: 0x0001938C
		public static int GetVariant(int data)
		{
			return data & 15;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001B192 File Offset: 0x00019392
		public static int SetVariant(int data, int variant)
		{
			return (data & -16) | (variant & 15);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001B1A0 File Offset: 0x000193A0
		public static int? GetColor(int data)
		{
			if ((data & 16) != 0)
			{
				return new int?(data >> 5 & 15);
			}
			return null;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001B1C8 File Offset: 0x000193C8
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -497) | 16 | (color.Value & 15) << 5;
			}
			return data & -497;
		}

		// Token: 0x0400020D RID: 525
		public string m_modelName;

		// Token: 0x0400020E RID: 526
		public int m_coloredTextureSlot;

		// Token: 0x0400020F RID: 527
		public int m_attachedSignBlockIndex;

		// Token: 0x04000210 RID: 528
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000211 RID: 529
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x04000212 RID: 530
		public BlockMesh[] m_blockMeshes = new BlockMesh[16];

		// Token: 0x04000213 RID: 531
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[16];

		// Token: 0x04000214 RID: 532
		public BlockMesh[] m_surfaceMeshes = new BlockMesh[16];

		// Token: 0x04000215 RID: 533
		public Vector3[] m_surfaceNormals = new Vector3[16];

		// Token: 0x04000216 RID: 534
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[16][];

		// Token: 0x04000217 RID: 535
		public Vector3[] m_directions = new Vector3[16];
	}
}
