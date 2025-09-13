using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200002D RID: 45
	public class CampfireBlock : Block
	{
		// Token: 0x06000167 RID: 359 RVA: 0x0000C384 File Offset: 0x0000A584
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Campfire", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Wood", true).ParentBone);
			Matrix boneAbsoluteTransform2 = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Ashes", true).ParentBone);
			for (int i = 0; i < 16; i++)
			{
				this.m_meshesByData[i] = new BlockMesh();
				if (i == 0)
				{
					this.m_meshesByData[i].AppendModelMeshPart(model.FindMesh("Ashes", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateScale(3f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
				}
				else
				{
					float scale = MathUtils.Lerp(1.5f, 4f, (float)i / 15f);
					float radians = (float)i * 3.1415927f / 2f;
					this.m_meshesByData[i].AppendModelMeshPart(model.FindMesh("Wood", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(scale) * Matrix.CreateRotationY(radians) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
					this.m_meshesByData[i].AppendModelMeshPart(model.FindMesh("Ashes", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateScale(scale) * Matrix.CreateRotationY(radians) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
				}
				BoundingBox boundingBox = this.m_meshesByData[i].CalculateBoundingBox();
				Vector3 min = boundingBox.Min;
				min.X = MathUtils.Saturate(min.X);
				min.Y = MathUtils.Saturate(min.Y);
				min.Z = MathUtils.Saturate(min.Z);
				boundingBox.Min = min;
				Vector3 max = boundingBox.Max;
				max.X = MathUtils.Saturate(max.X);
				max.Y = MathUtils.Saturate(max.Y);
				max.Z = MathUtils.Saturate(max.Z);
				boundingBox.Max = max;
				this.m_collisionBoxesByData[i] = new BoundingBox[]
				{
					boundingBox
				};
			}
			this.m_standaloneMesh.AppendModelMeshPart(model.FindMesh("Wood", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(3f) * Matrix.CreateTranslation(0f, 0f, 0f), false, false, true, false, Color.White);
			this.m_standaloneMesh.AppendModelMeshPart(model.FindMesh("Ashes", true).MeshParts[0], boneAbsoluteTransform2 * Matrix.CreateScale(3f) * Matrix.CreateTranslation(0f, 0f, 0f), false, false, true, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000C6B0 File Offset: 0x0000A8B0
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				return this.m_collisionBoxesByData[num];
			}
			return null;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_meshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_meshesByData[num], Color.White, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000C724 File Offset: 0x0000A924
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x0000C73C File Offset: 0x0000A93C
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			return new BlockPlacementData
			{
				CellFace = raycastResult.CellFace,
				Value = Terrain.MakeBlockValue(209, 0, 3)
			};
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000C773 File Offset: 0x0000A973
		public override bool ShouldAvoid(int value)
		{
			return Terrain.ExtractData(value) > 0;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000C780 File Offset: 0x0000A980
		public override int GetEmittedLightAmount(int value)
		{
			int num = Terrain.ExtractData(value);
			if (num > 0)
			{
				return MathUtils.Min(8 + num / 2, 15);
			}
			return 0;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000C7A6 File Offset: 0x0000A9A6
		public override float GetHeat(int value)
		{
			if (Terrain.ExtractData(value) <= 0)
			{
				return 0f;
			}
			return base.GetHeat(value);
		}

		// Token: 0x040000C5 RID: 197
		public const int Index = 209;

		// Token: 0x040000C6 RID: 198
		public BlockMesh[] m_meshesByData = new BlockMesh[16];

		// Token: 0x040000C7 RID: 199
		public BlockMesh m_standaloneMesh = new BlockMesh();

		// Token: 0x040000C8 RID: 200
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[16][];
	}
}
