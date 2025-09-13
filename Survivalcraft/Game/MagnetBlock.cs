using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000AE RID: 174
	public class MagnetBlock : Block
	{
		// Token: 0x060003BF RID: 959 RVA: 0x00017D20 File Offset: 0x00015F20
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Magnet", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Magnet", true).ParentBone);
			for (int i = 0; i < 2; i++)
			{
				this.m_meshesByData[i] = new BlockMesh();
				this.m_meshesByData[i].AppendModelMeshPart(model.FindMesh("Magnet", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateRotationY(1.5707964f * (float)i) * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, true, false, Color.White);
				this.m_collisionBoxesByData[i] = new BoundingBox[]
				{
					this.m_meshesByData[i].CalculateBoundingBox()
				};
			}
			this.m_standaloneMesh.AppendModelMeshPart(model.FindMesh("Magnet", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateScale(1.5f) * Matrix.CreateTranslation(0f, -0.25f, 0f), false, false, true, false, Color.White);
			base.Initialize();
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00017E4C File Offset: 0x0001604C
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				return this.m_collisionBoxesByData[num];
			}
			return null;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00017E78 File Offset: 0x00016078
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_meshesByData[num], Color.White, null, geometry.SubsetOpaque);
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00017EC0 File Offset: 0x000160C0
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneMesh, color, size, ref matrix, environmentData);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00017ED8 File Offset: 0x000160D8
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			if (componentMiner.Project.FindSubsystem<SubsystemMagnetBlockBehavior>(true).MagnetsCount < 8)
			{
				Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
				int data = (MathUtils.Abs(forward.X) <= MathUtils.Abs(forward.Z)) ? 1 : 0;
				return new BlockPlacementData
				{
					CellFace = raycastResult.CellFace,
					Value = Terrain.ReplaceData(value, data)
				};
			}
			ComponentPlayer componentPlayer = componentMiner.ComponentPlayer;
			if (componentPlayer != null)
			{
				componentPlayer.ComponentGui.DisplaySmallMessage("Too many magnets", Color.White, true, false);
			}
			return default(BlockPlacementData);
		}

		// Token: 0x040001CC RID: 460
		public const int Index = 167;

		// Token: 0x040001CD RID: 461
		public BlockMesh[] m_meshesByData = new BlockMesh[2];

		// Token: 0x040001CE RID: 462
		public BlockMesh m_standaloneMesh = new BlockMesh();

		// Token: 0x040001CF RID: 463
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[2][];
	}
}
