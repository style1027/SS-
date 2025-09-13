using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200002C RID: 44
	public class CairnBlock : Block
	{
		// Token: 0x06000161 RID: 353 RVA: 0x0000C038 File Offset: 0x0000A238
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Cairn", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Cairn", true).ParentBone);
			Color white = Color.White;
			BlockMesh blockMesh = new BlockMesh();
			blockMesh.AppendModelMeshPart(model.FindMesh("Cairn", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, white);
			BlockMesh blockMesh2 = new BlockMesh();
			blockMesh2.AppendModelMeshPart(model.FindMesh("Wood", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, white);
			this.m_mesh.AppendBlockMesh(blockMesh);
			this.m_mesh.AppendBlockMesh(blockMesh2);
			this.m_standaloneMesh.AppendModelMeshPart(model.FindMesh("Cairn", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(1.3f) * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0f, 0f, 0f), false, false, true, false, white);
			this.m_standaloneMesh.AppendModelMeshPart(model.FindMesh("Wood", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(1.3f) * Matrix.CreateRotationX(-1.5707964f) * Matrix.CreateTranslation(0f, 0f, 0f), false, false, true, false, white);
			this.m_collisionBoxes = new BoundingBox[]
			{
				blockMesh.CalculateBoundingBox()
			};
			base.Initialize();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C218 File Offset: 0x0000A418
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C220 File Offset: 0x0000A420
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateMeshVertices(this, x, y, z, this.m_mesh, Color.White, null, geometry.SubsetOpaque);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000C254 File Offset: 0x0000A454
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000C26C File Offset: 0x0000A46C
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int num = Terrain.ExtractData(oldValue);
			int num2 = 10 + 4 * num;
			int num3 = (num >= 3) ? 1 : 0;
			for (int i = 0; i < 3; i++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = 79,
					Count = 1
				};
				dropValues.Add(item);
			}
			for (int j = 0; j < num2; j++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = 248,
					Count = 1
				};
				dropValues.Add(item);
			}
			for (int k = 0; k < num3; k++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = 111,
					Count = 1
				};
				dropValues.Add(item);
			}
			for (int l = 0; l < 2; l++)
			{
				BlockDropValue item = new BlockDropValue
				{
					Value = 23,
					Count = 1
				};
				dropValues.Add(item);
			}
			showDebris = false;
		}

		// Token: 0x040000C1 RID: 193
		public const int Index = 258;

		// Token: 0x040000C2 RID: 194
		private BlockMesh m_mesh = new BlockMesh();

		// Token: 0x040000C3 RID: 195
		private BlockMesh m_standaloneMesh = new BlockMesh();

		// Token: 0x040000C4 RID: 196
		private BoundingBox[] m_collisionBoxes;
	}
}
