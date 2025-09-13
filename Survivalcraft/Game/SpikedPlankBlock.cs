using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000103 RID: 259
	public class SpikedPlankBlock : MountedElectricElementBlock
	{
		// Token: 0x0600054C RID: 1356 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/SpikedPlanks", null);
			string[] array = new string[]
			{
				"SpikedPlankRetracted",
				"SpikedPlank"
			};
			for (int i = 0; i < 2; i++)
			{
				string name = array[i];
				Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh(name, true).ParentBone);
				for (int j = 0; j < 6; j++)
				{
					int num = SpikedPlankBlock.SetMountingFace(SpikedPlankBlock.SetSpikesState(0, i != 0), j);
					Matrix k = (j >= 4) ? ((j != 4) ? (Matrix.CreateRotationX(3.1415927f) * Matrix.CreateTranslation(0.5f, 1f, 0.5f)) : Matrix.CreateTranslation(0.5f, 0f, 0.5f)) : (Matrix.CreateRotationX(1.5707964f) * Matrix.CreateTranslation(0f, 0f, -0.5f) * Matrix.CreateRotationY((float)j * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0.5f, 0.5f));
					this.m_blockMeshesByData[num] = new BlockMesh();
					this.m_blockMeshesByData[num].AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * k, false, false, false, false, Color.White);
					this.m_collisionBoxesByData[num] = new BoundingBox[]
					{
						this.m_blockMeshesByData[num].CalculateBoundingBox()
					};
				}
				Matrix identity = Matrix.Identity;
				this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh(name, true).MeshParts[0], boneAbsoluteTransform * identity, false, false, false, false, Color.White);
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			int mountingFace = SpikedPlankBlock.GetMountingFace(Terrain.ExtractData(value));
			return face != CellFace.OppositeFace(mountingFace);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x0001EAA1 File Offset: 0x0001CCA1
		public override bool ShouldAvoid(int value)
		{
			return SpikedPlankBlock.GetSpikesState(Terrain.ExtractData(value));
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001EAAE File Offset: 0x0001CCAE
		public static bool GetSpikesState(int data)
		{
			return (data & 1) == 0;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001EAB6 File Offset: 0x0001CCB6
		public static int SetSpikesState(int data, bool spikesState)
		{
			if (spikesState)
			{
				return data & -2;
			}
			return data | 1;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x0001EAC3 File Offset: 0x0001CCC3
		public static int GetMountingFace(int data)
		{
			return ((data >> 1) + 4) % 6;
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0001EACC File Offset: 0x0001CCCC
		public static int SetMountingFace(int data, int face)
		{
			data &= -15;
			data |= ((face + 2) % 6 & 7) << 1;
			return data;
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x0001EAE2 File Offset: 0x0001CCE2
		public override int GetFace(int value)
		{
			return SpikedPlankBlock.GetMountingFace(Terrain.ExtractData(value));
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			int data = SpikedPlankBlock.SetMountingFace(SpikedPlankBlock.SetSpikesState(Terrain.ExtractData(value), true), raycastResult.CellFace.Face);
			return new BlockPlacementData
			{
				Value = Terrain.ReplaceData(value, data),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x0001EB40 File Offset: 0x0001CD40
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num >= this.m_collisionBoxesByData.Length)
			{
				return base.GetCustomCollisionBoxes(terrain, value);
			}
			return this.m_collisionBoxesByData[num];
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0001EB70 File Offset: 0x0001CD70
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_blockMeshesByData.Length && this.m_blockMeshesByData[num] != null)
			{
				generator.GenerateShadedMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, null, geometry.SubsetOpaque);
				generator.GenerateWireVertices(value, x, y, z, this.GetFace(value), 1f, Vector2.Zero, geometry.SubsetOpaque);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x0001EBE7 File Offset: 0x0001CDE7
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 1f * size, ref matrix, environmentData);
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001EC02 File Offset: 0x0001CE02
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new SpikedPlankElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0001EC1C File Offset: 0x0001CE1C
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int face2 = this.GetFace(value);
			if (face == face2 && SubsystemElectricity.GetConnectorDirection(face2, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			return null;
		}

		// Token: 0x0400026E RID: 622
		public const int Index = 86;

		// Token: 0x0400026F RID: 623
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000270 RID: 624
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[12];

		// Token: 0x04000271 RID: 625
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[12][];
	}
}
