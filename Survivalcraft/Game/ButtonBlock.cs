using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200002A RID: 42
	public class ButtonBlock : MountedElectricElementBlock
	{
		// Token: 0x06000151 RID: 337 RVA: 0x0000BBAC File Offset: 0x00009DAC
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Button", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Button", true).ParentBone);
			for (int i = 0; i < 6; i++)
			{
				Matrix matrix = (i >= 4) ? ((i != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)i * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
				this.m_blockMeshesByFace[i] = new BlockMesh();
				this.m_blockMeshesByFace[i].AppendModelMeshPart(model.FindMesh("Button", true).MeshParts[0], boneAbsoluteTransform * matrix, false, false, false, false, Color.White);
				this.m_collisionBoxesByFace[i] = new BoundingBox[]
				{
					this.m_blockMeshesByFace[i].CalculateBoundingBox()
				};
			}
			Matrix matrix2 = Matrix.CreateRotationY(-1.5707964f) * Matrix.CreateRotationZ(1.5707964f);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Button", true).MeshParts[0], boneAbsoluteTransform * matrix2, false, false, false, false, Color.White);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000BD3F File Offset: 0x00009F3F
		public static int GetVoltageLevel(int data)
		{
			return 15 - (data >> 3 & 15);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000BD4A File Offset: 0x00009F4A
		public static int SetVoltageLevel(int data, int voltageLevel)
		{
			return (data & -121) | 15 - (voltageLevel & 15) << 3;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000BD5A File Offset: 0x00009F5A
		public override int GetFace(int value)
		{
			return Terrain.ExtractData(value) & 7;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000BD64 File Offset: 0x00009F64
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			BlockPlacementData result = new BlockPlacementData
			{
				Value = Terrain.ReplaceData(value, raycastResult.CellFace.Face)
			};
			int data = ButtonBlock.SetVoltageLevel(Terrain.ExtractData(result.Value), ButtonBlock.GetVoltageLevel(Terrain.ExtractData(value)));
			result.Value = Terrain.ReplaceData(value, data);
			result.CellFace = raycastResult.CellFace;
			return result;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000BDCC File Offset: 0x00009FCC
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int face = this.GetFace(value);
			if (face >= this.m_collisionBoxesByFace.Length)
			{
				return null;
			}
			return this.m_collisionBoxesByFace[face];
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int face = this.GetFace(value);
			if (face < this.m_blockMeshesByFace.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByFace[face], Color.White, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 0.25f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000BE65 File Offset: 0x0000A065
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000BE80 File Offset: 0x0000A080
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new ButtonElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)), value);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000BE9C File Offset: 0x0000A09C
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			return null;
		}

		// Token: 0x040000BA RID: 186
		public const int Index = 142;

		// Token: 0x040000BB RID: 187
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040000BC RID: 188
		public BlockMesh[] m_blockMeshesByFace = new BlockMesh[6];

		// Token: 0x040000BD RID: 189
		public BoundingBox[][] m_collisionBoxesByFace = new BoundingBox[6][];
	}
}
