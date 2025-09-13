using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000013 RID: 19
	public abstract class AttachedSignBlock : SignBlock, IElectricElementBlock, IPaintableBlock
	{
		// Token: 0x060000D7 RID: 215 RVA: 0x00009D20 File Offset: 0x00007F20
		public AttachedSignBlock(string modelName, int coloredTextureSlot, int postedSignBlockIndex)
		{
			this.m_modelName = modelName;
			this.m_coloredTextureSlot = coloredTextureSlot;
			this.m_postedSignBlockIndex = postedSignBlockIndex;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00009D9C File Offset: 0x00007F9C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Sign", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Surface", true).ParentBone);
			for (int i = 0; i < 4; i++)
			{
				float radians = 1.5707964f * (float)i;
				Matrix j = Matrix.CreateTranslation(0f, 0f, -0.46875f) * Matrix.CreateRotationY(radians) * Matrix.CreateTranslation(0.5f, -0.3125f, 0.5f);
				BlockMesh blockMesh = new BlockMesh();
				blockMesh.AppendModelMeshPart(model.FindMesh("Sign", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_blockMeshes[i] = new BlockMesh();
				this.m_blockMeshes[i].AppendBlockMesh(blockMesh);
				this.m_coloredBlockMeshes[i] = new BlockMesh();
				this.m_coloredBlockMeshes[i].AppendBlockMesh(this.m_blockMeshes[i]);
				this.m_blockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
				this.m_coloredBlockMeshes[i].TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
				this.m_collisionBoxes[i] = new BoundingBox[1];
				this.m_collisionBoxes[i][0] = blockMesh.CalculateBoundingBox();
				this.m_surfaceMeshes[i] = new BlockMesh();
				this.m_surfaceMeshes[i].AppendModelMeshPart(model.FindMesh("Surface", true).MeshParts[0], boneAbsoluteTransform2 * j, false, false, false, false, Color.White);
				this.m_surfaceNormals[i] = -j.Forward;
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Sign", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.6f, 0f), false, false, false, false, Color.White);
			this.m_standaloneColoredBlockMesh.AppendBlockMesh(this.m_standaloneBlockMesh);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.DefaultTextureSlot % 16) / 16f, (float)(this.DefaultTextureSlot / 16) / 16f, 0f), -1);
			this.m_standaloneColoredBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation((float)(this.m_coloredTextureSlot % 16) / 16f, (float)(this.m_coloredTextureSlot / 16) / 16f, 0f), -1);
			base.Initialize();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000A070 File Offset: 0x00008270
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			int? color = AttachedSignBlock.GetColor(Terrain.ExtractData(oldValue));
			int data = PostedSignBlock.SetColor(0, color);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(this.m_postedSignBlockIndex, 0, data),
				Count = 1
			});
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000A0C4 File Offset: 0x000082C4
		public override BlockDebrisParticleSystem CreateDebrisParticleSystem(SubsystemTerrain subsystemTerrain, Vector3 position, int value, float strength)
		{
			int? color = AttachedSignBlock.GetColor(Terrain.ExtractData(value));
			if (color != null)
			{
				return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, SubsystemPalette.GetColor(subsystemTerrain, color), this.m_coloredTextureSlot);
			}
			return new BlockDebrisParticleSystem(subsystemTerrain, position, strength, this.DestructionDebrisScale, Color.White, this.DefaultTextureSlot);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000A120 File Offset: 0x00008320
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			int face = AttachedSignBlock.GetFace(data);
			int? color = AttachedSignBlock.GetColor(data);
			if (color != null)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_coloredBlockMeshes[face], SubsystemPalette.GetColor(generator, color), null, geometry.SubsetOpaque);
			}
			else
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshes[face], Color.White, null, geometry.SubsetOpaque);
			}
			generator.GenerateWireVertices(value, x, y, z, AttachedSignBlock.GetFace(data), 0.375f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x0000A1C4 File Offset: 0x000083C4
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? color2 = AttachedSignBlock.GetColor(Terrain.ExtractData(value));
			if (color2 != null)
			{
				BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneColoredBlockMesh, color * SubsystemPalette.GetColor(environmentData, color2), 1.25f * size, ref matrix, environmentData);
				return;
			}
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 1.25f * size, ref matrix, environmentData);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000A226 File Offset: 0x00008426
		public int? GetPaintColor(int value)
		{
			return AttachedSignBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000A234 File Offset: 0x00008434
		public int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, AttachedSignBlock.SetColor(data, color));
		}

		// Token: 0x060000DF RID: 223 RVA: 0x0000A258 File Offset: 0x00008458
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int face = AttachedSignBlock.GetFace(Terrain.ExtractData(value));
			return this.m_collisionBoxes[face];
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x0000A27C File Offset: 0x0000847C
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return default(BlockPlacementData);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x0000A292 File Offset: 0x00008492
		public override BlockMesh GetSignSurfaceBlockMesh(int data)
		{
			return this.m_surfaceMeshes[AttachedSignBlock.GetFace(data)];
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000A2A1 File Offset: 0x000084A1
		public override Vector3 GetSignSurfaceNormal(int data)
		{
			return this.m_surfaceNormals[AttachedSignBlock.GetFace(data)];
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000A2B4 File Offset: 0x000084B4
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			return new SignElectricElement(subsystemElectricity, new CellFace(x, y, z, AttachedSignBlock.GetFace(data)));
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000A2E0 File Offset: 0x000084E0
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (face != AttachedSignBlock.GetFace(data) || SubsystemElectricity.GetConnectorDirection(face, 0, connectorFace) == null)
			{
				return null;
			}
			return new ElectricConnectorType?(ElectricConnectorType.Input);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000A320 File Offset: 0x00008520
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000A327 File Offset: 0x00008527
		public static int GetFace(int data)
		{
			return data & 3;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000A32C File Offset: 0x0000852C
		public static int SetFace(int data, int face)
		{
			return (data & -4) | (face & 3);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000A338 File Offset: 0x00008538
		public static int? GetColor(int data)
		{
			if ((data & 4) != 0)
			{
				return new int?(data >> 3 & 15);
			}
			return null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000A35F File Offset: 0x0000855F
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -125) | 4 | (color.Value & 15) << 3;
			}
			return data & -125;
		}

		// Token: 0x0400008A RID: 138
		public string m_modelName;

		// Token: 0x0400008B RID: 139
		public int m_coloredTextureSlot;

		// Token: 0x0400008C RID: 140
		public int m_postedSignBlockIndex;

		// Token: 0x0400008D RID: 141
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x0400008E RID: 142
		public BlockMesh m_standaloneColoredBlockMesh = new BlockMesh();

		// Token: 0x0400008F RID: 143
		public BlockMesh[] m_blockMeshes = new BlockMesh[4];

		// Token: 0x04000090 RID: 144
		public BlockMesh[] m_coloredBlockMeshes = new BlockMesh[4];

		// Token: 0x04000091 RID: 145
		public BlockMesh[] m_surfaceMeshes = new BlockMesh[4];

		// Token: 0x04000092 RID: 146
		public Vector3[] m_surfaceNormals = new Vector3[4];

		// Token: 0x04000093 RID: 147
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[4][];
	}
}
