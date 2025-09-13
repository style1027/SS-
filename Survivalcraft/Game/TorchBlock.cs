using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200011C RID: 284
	public class TorchBlock : Block
	{
		// Token: 0x060005C6 RID: 1478 RVA: 0x00022064 File Offset: 0x00020264
		public override void Initialize()
		{
			for (int i = 0; i < this.m_blockMeshesByVariant.Length; i++)
			{
				this.m_blockMeshesByVariant[i] = new BlockMesh();
			}
			Model model = ContentManager.Get<Model>("Models/Torch", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Torch", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Flame", true).ParentBone);
			Matrix j = Matrix.CreateRotationX(0.6f) * Matrix.CreateRotationY(0f) * Matrix.CreateTranslation(0.5f, 0.15f, -0.05f);
			this.m_blockMeshesByVariant[0].AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
			this.m_blockMeshesByVariant[0].AppendModelMeshPart(model.FindMesh("Flame", true).MeshParts[0], boneAbsoluteTransform2 * j, true, false, false, false, Color.White);
			j = Matrix.CreateRotationX(0.6f) * Matrix.CreateRotationY(1.5707964f) * Matrix.CreateTranslation(-0.05f, 0.15f, 0.5f);
			this.m_blockMeshesByVariant[1].AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
			this.m_blockMeshesByVariant[1].AppendModelMeshPart(model.FindMesh("Flame", true).MeshParts[0], boneAbsoluteTransform2 * j, true, false, false, false, Color.White);
			j = Matrix.CreateRotationX(0.6f) * Matrix.CreateRotationY(3.1415927f) * Matrix.CreateTranslation(0.5f, 0.15f, 1.05f);
			this.m_blockMeshesByVariant[2].AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
			this.m_blockMeshesByVariant[2].AppendModelMeshPart(model.FindMesh("Flame", true).MeshParts[0], boneAbsoluteTransform2 * j, true, false, false, false, Color.White);
			j = Matrix.CreateRotationX(0.6f) * Matrix.CreateRotationY(4.712389f) * Matrix.CreateTranslation(1.05f, 0.15f, 0.5f);
			this.m_blockMeshesByVariant[3].AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
			this.m_blockMeshesByVariant[3].AppendModelMeshPart(model.FindMesh("Flame", true).MeshParts[0], boneAbsoluteTransform2 * j, true, false, false, false, Color.White);
			j = Matrix.CreateTranslation(0.5f, 0f, 0.5f);
			this.m_blockMeshesByVariant[4].AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
			this.m_blockMeshesByVariant[4].AppendModelMeshPart(model.FindMesh("Flame", true).MeshParts[0], boneAbsoluteTransform2 * j, true, false, false, false, Color.White);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Torch", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, false, false, Color.White);
			for (int k = 0; k < 5; k++)
			{
				this.m_collisionBoxes[k] = new BoundingBox[]
				{
					this.m_blockMeshesByVariant[k].CalculateBoundingBox()
				};
			}
			base.Initialize();
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00022464 File Offset: 0x00020664
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByVariant.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByVariant[num], Color.White, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000224AC File Offset: 0x000206AC
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int value2 = 0;
			if (raycastResult.CellFace.Face == 0)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 31), 0);
			}
			if (raycastResult.CellFace.Face == 1)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 31), 1);
			}
			if (raycastResult.CellFace.Face == 2)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 31), 2);
			}
			if (raycastResult.CellFace.Face == 3)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 31), 3);
			}
			if (raycastResult.CellFace.Face == 4)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 31), 4);
			}
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00022570 File Offset: 0x00020770
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxes.Length)
			{
				return this.m_collisionBoxes[num];
			}
			return null;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00022599 File Offset: 0x00020799
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x040002A0 RID: 672
		public const int Index = 31;

		// Token: 0x040002A1 RID: 673
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040002A2 RID: 674
		public BlockMesh[] m_blockMeshesByVariant = new BlockMesh[5];

		// Token: 0x040002A3 RID: 675
		public BoundingBox[][] m_collisionBoxes = new BoundingBox[5][];
	}
}
