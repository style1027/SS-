using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000052 RID: 82
	public class DetonatorBlock : MountedElectricElementBlock
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x0000E8A4 File Offset: 0x0000CAA4
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Detonator", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Detonator", true).ParentBone);
			for (int i = 0; i < 6; i++)
			{
				int num = i;
				Matrix j = (i >= 4) ? ((i != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
				this.m_blockMeshesByData[num] = new BlockMesh();
				this.m_blockMeshesByData[num].AppendModelMeshPart(model.FindMesh("Detonator", true).MeshParts[0], boneAbsoluteTransform * j, false, false, false, false, Color.White);
				this.m_collisionBoxesByData[num] = new BoundingBox[]
				{
					this.m_blockMeshesByData[num].CalculateBoundingBox()
				};
			}
			Matrix m2 = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Detonator", true).MeshParts[0], boneAbsoluteTransform * m2, false, false, false, false, Color.White);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000EA3E File Offset: 0x0000CC3E
		public override int GetFace(int value)
		{
			return Terrain.ExtractData(value) & 7;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000EA48 File Offset: 0x0000CC48
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				Value = Terrain.ReplaceData(value, raycastResult.CellFace.Face),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000EA88 File Offset: 0x0000CC88
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num >= this.m_collisionBoxesByData.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByData[num];
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000EAB4 File Offset: 0x0000CCB4
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 0.125f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000EB20 File Offset: 0x0000CD20
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 4f * size, ref matrix, environmentData);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000EB3B File Offset: 0x0000CD3B
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new DetonatorElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000EB54 File Offset: 0x0000CD54
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x0400010D RID: 269
		public const int Index = 147;

		// Token: 0x0400010E RID: 270
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x0400010F RID: 271
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[6];

		// Token: 0x04000110 RID: 272
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[6][];
	}
}
