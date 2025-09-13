using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000084 RID: 132
	public class HygrometerBlock : Block, IElectricElementBlock
	{
		// Token: 0x06000325 RID: 805 RVA: 0x00015228 File Offset: 0x00013428
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Hygrometer", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Case", true).ParentBone);
			Matrix matrix = this.m_pointerMatrix = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Pointer", true).ParentBone);
			this.m_invPointerMatrix = Matrix.Invert(this.m_pointerMatrix);
			this.m_caseMesh.AppendModelMeshPart(model.FindMesh("Case", true).MeshParts[0], boneAbsoluteTransform, false, false, true, false, Color.White);
			this.m_pointerMesh.AppendModelMeshPart(model.FindMesh("Pointer", true).MeshParts[0], matrix, false, false, false, false, Color.White);
			for (int i = 0; i < 4; i++)
			{
				this.m_matricesByData[i] = Matrix.CreateScale(5f) * Matrix.CreateTranslation(0.95f, 0.15f, 0.5f) * Matrix.CreateTranslation(-0.5f, 0f, -0.5f) * Matrix.CreateRotationY((float)(i + 1) * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_collisionBoxesByData[i] = new BoundingBox[]
				{
					this.m_caseMesh.CalculateBoundingBox(this.m_matricesByData[i])
				};
			}
			base.Initialize();
		}

		// Token: 0x06000326 RID: 806 RVA: 0x000153B0 File Offset: 0x000135B0
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			return new HygrometerElectricElement(subsystemElectricity, new CellFace(x, y, z, num & 3));
		}

		// Token: 0x06000327 RID: 807 RVA: 0x000153D8 File Offset: 0x000135D8
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if ((Terrain.ExtractData(value) & 3) == face)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			return null;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x00015400 File Offset: 0x00013600
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00015408 File Offset: 0x00013608
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				return this.m_collisionBoxesByData[num];
			}
			return null;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00015434 File Offset: 0x00013634
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int value2 = 0;
			if (raycastResult.CellFace.Face == 0)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 121), 0);
			}
			if (raycastResult.CellFace.Face == 1)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 121), 1);
			}
			if (raycastResult.CellFace.Face == 2)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 121), 2);
			}
			if (raycastResult.CellFace.Face == 3)
			{
				value2 = Terrain.ReplaceData(Terrain.ReplaceContents(0, 121), 3);
			}
			return new BlockPlacementData
			{
				Value = value2,
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000154DC File Offset: 0x000136DC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_matricesByData.Length)
			{
				int humidity = generator.Terrain.GetHumidity(x, z);
				float radians = MathUtils.Lerp(1.5f, -1.5f, (float)humidity / 15f);
				Matrix matrix = this.m_matricesByData[num];
				Matrix value2 = this.m_invPointerMatrix * Matrix.CreateRotationX(radians) * this.m_pointerMatrix * matrix;
				generator.GenerateMeshVertices(this, x, y, z, this.m_caseMesh, Color.White, new Matrix?(matrix), geometry.SubsetOpaque);
				generator.GenerateMeshVertices(this, x, y, z, this.m_pointerMesh, Color.White, new Matrix?(value2), geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, num & 3, 0.25f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000155C0 File Offset: 0x000137C0
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			float num = 8f;
			if (environmentData != null && environmentData.SubsystemTerrain != null)
			{
				Vector3 translation = environmentData.InWorldMatrix.Translation;
				int num2 = Terrain.ToCell(translation.X);
				int num3 = Terrain.ToCell(translation.Z);
				float f = translation.X - (float)num2;
				float f2 = translation.Z - (float)num3;
				float x = (float)environmentData.SubsystemTerrain.Terrain.GetSeasonalHumidity(num2, num3);
				float x2 = (float)environmentData.SubsystemTerrain.Terrain.GetSeasonalHumidity(num2, num3 + 1);
				float x3 = (float)environmentData.SubsystemTerrain.Terrain.GetSeasonalHumidity(num2 + 1, num3);
				float x4 = (float)environmentData.SubsystemTerrain.Terrain.GetSeasonalHumidity(num2 + 1, num3 + 1);
				float x5 = MathUtils.Lerp(x, x2, f2);
				float x6 = MathUtils.Lerp(x3, x4, f2);
				num = MathUtils.Lerp(x5, x6, f);
			}
			float radians = MathUtils.Lerp(1.5f, -1.5f, num / 15f);
			Matrix matrix2 = Matrix.CreateScale(7f * size) * Matrix.CreateTranslation(0f, -0.1f, 0f) * matrix;
			Matrix matrix3 = this.m_invPointerMatrix * Matrix.CreateRotationX(radians) * this.m_pointerMatrix * matrix2;
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_caseMesh, color, 1f, ref matrix2, environmentData);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_pointerMesh, color, 1f, ref matrix3, environmentData);
		}

		// Token: 0x04000184 RID: 388
		public const int Index = 121;

		// Token: 0x04000185 RID: 389
		public BlockMesh m_caseMesh = new BlockMesh();

		// Token: 0x04000186 RID: 390
		public BlockMesh m_pointerMesh = new BlockMesh();

		// Token: 0x04000187 RID: 391
		public Matrix m_pointerMatrix;

		// Token: 0x04000188 RID: 392
		public Matrix m_invPointerMatrix;

		// Token: 0x04000189 RID: 393
		public Matrix[] m_matricesByData = new Matrix[4];

		// Token: 0x0400018A RID: 394
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[4][];
	}
}
