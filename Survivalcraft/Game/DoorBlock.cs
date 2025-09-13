using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000061 RID: 97
	public abstract class DoorBlock : Block, IElectricElementBlock
	{
		// Token: 0x06000213 RID: 531 RVA: 0x0000EFC0 File Offset: 0x0000D1C0
		public DoorBlock(string modelName, float pivotDistance)
		{
			this.m_modelName = modelName;
			this.m_pivotDistance = pivotDistance;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000F01C File Offset: 0x0000D21C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>(this.m_modelName, null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Door", true).ParentBone);
			for (int i = 0; i < 16; i++)
			{
				int rotation = DoorBlock.GetRotation(i);
				bool open = DoorBlock.GetOpen(i);
				bool rightHanded = DoorBlock.GetRightHanded(i);
				float num = (float)((!rightHanded) ? 1 : -1);
				this.m_blockMeshesByData[i] = new BlockMesh();
				Matrix identity = Matrix.Identity;
				identity *= Matrix.CreateScale(0f - num, 1f, 1f);
				identity *= Matrix.CreateTranslation((0.5f - this.m_pivotDistance) * num, 0f, 0f) * Matrix.CreateRotationY(open ? (num * 3.1415927f / 2f) : 0f) * Matrix.CreateTranslation((0f - (0.5f - this.m_pivotDistance)) * num, 0f, 0f);
				identity *= Matrix.CreateTranslation(0f, 0f, 0.5f - this.m_pivotDistance) * Matrix.CreateRotationY((float)rotation * 3.1415927f / 2f) * Matrix.CreateTranslation(0.5f, 0f, 0.5f);
				this.m_blockMeshesByData[i].AppendModelMeshPart(model.FindMesh("Door", true).MeshParts[0], boneAbsoluteTransform * identity, false, !rightHanded, false, false, Color.White);
				BoundingBox boundingBox = this.m_blockMeshesByData[i].CalculateBoundingBox();
				Vector3 max = boundingBox.Max;
				max.Y = 1f;
				boundingBox.Max = max;
				this.m_collisionBoxesByData[i] = new BoundingBox[]
				{
					boundingBox
				};
			}
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Door", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -1f, 0f), false, false, false, false, Color.White);
			base.Initialize();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000F250 File Offset: 0x0000D450
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int num = Terrain.ExtractData(value);
			if (DoorBlock.IsBottomPart(generator.Terrain, x, y, z) && num < this.m_blockMeshesByData.Length)
			{
				generator.GenerateMeshVertices(this, x, y, z, this.m_blockMeshesByData[num], Color.White, null, geometry.SubsetAlphaTest);
			}
			Vector2 centerOffset = DoorBlock.GetRightHanded(num) ? new Vector2(-0.45f, 0f) : new Vector2(0.45f, 0f);
			generator.GenerateWireVertices(value, x, y, z, DoorBlock.GetHingeFace(num), 0.01f, centerOffset, geometry.SubsetOpaque);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
		public override TerrainVertex SetDiggingCrackingTextureTransform(TerrainVertex vertex)
		{
			float fx = (float)vertex.Tx / 32767f;
			float fy = (float)vertex.Ty / 37267f;
			if (fx <= this.tx)
			{
				vertex.Tx = 0;
			}
			else
			{
				vertex.Tx = short.MaxValue;
			}
			if (fy <= this.ty)
			{
				vertex.Ty = 0;
			}
			else
			{
				vertex.Ty = short.MaxValue;
			}
			return vertex;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000F35C File Offset: 0x0000D55C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 0.75f * size, ref matrix, environmentData);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000F377 File Offset: 0x0000D577
		public override int GetShadowStrength(int value)
		{
			if (!DoorBlock.GetOpen(Terrain.ExtractData(value)))
			{
				return this.DefaultShadowStrength;
			}
			return 4;
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000F390 File Offset: 0x0000D590
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float projectionZPositive = Vector3.Dot(forward, Vector3.UnitZ);
			float projectionXPositive = Vector3.Dot(forward, Vector3.UnitX);
			float projectionZNegative = Vector3.Dot(forward, -Vector3.UnitZ);
			float projectionXNegative = Vector3.Dot(forward, -Vector3.UnitX);
			float maxProjection = MathUtils.Max(projectionZPositive, projectionXPositive, projectionZNegative, projectionXNegative);
			int rotation = 0;
			if (maxProjection == projectionZPositive)
			{
				rotation = 2;
			}
			else if (maxProjection == projectionXPositive)
			{
				rotation = 3;
			}
			else if (maxProjection == projectionZNegative)
			{
				rotation = 0;
			}
			else if (maxProjection == projectionXNegative)
			{
				rotation = 1;
			}
			Point3 point = CellFace.FaceToPoint3(raycastResult.CellFace.Face);
			int x = raycastResult.CellFace.X + point.X;
			int y = raycastResult.CellFace.Y + point.Y;
			int z = raycastResult.CellFace.Z + point.Z;
			int leftNeighborX = 0;
			int leftNeighborY = 0;
			switch (rotation)
			{
			case 0:
				leftNeighborX = x - 1;
				leftNeighborY = z;
				break;
			case 1:
				leftNeighborX = x;
				leftNeighborY = z + 1;
				break;
			case 2:
				leftNeighborX = x + 1;
				leftNeighborY = z;
				break;
			case 3:
				leftNeighborX = x;
				leftNeighborY = z - 1;
				break;
			}
			Block neighborBlock = BlocksManager.Blocks[subsystemTerrain.Terrain.GetCellContents(leftNeighborX, y, leftNeighborY)];
			bool rightHanded = neighborBlock.IsTransparent;
			if (neighborBlock is AlphaTestCubeBlock)
			{
				rightHanded = false;
			}
			int data = DoorBlock.SetRightHanded(DoorBlock.SetOpen(DoorBlock.SetRotation(0, rotation), false), rightHanded);
			return new BlockPlacementData
			{
				Value = Terrain.ReplaceData(Terrain.ReplaceContents(0, this.BlockIndex), data),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000F54C File Offset: 0x0000D74C
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			int num = Terrain.ExtractData(value);
			if (num < this.m_collisionBoxesByData.Length)
			{
				return this.m_collisionBoxesByData[num];
			}
			return null;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000F575 File Offset: 0x0000D775
		public override bool ShouldAvoid(int value)
		{
			return !DoorBlock.GetOpen(Terrain.ExtractData(value));
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000F585 File Offset: 0x0000D785
		public override bool IsHeatBlocker(int value)
		{
			return !DoorBlock.GetOpen(Terrain.ExtractData(value));
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000F598 File Offset: 0x0000D798
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			return new DoorElectricElement(subsystemElectricity, new CellFace(x, y, z, DoorBlock.GetHingeFace(data)));
		}

		// Token: 0x0600021E RID: 542 RVA: 0x0000F5C4 File Offset: 0x0000D7C4
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int hingeFace = DoorBlock.GetHingeFace(Terrain.ExtractData(value));
			if (face == hingeFace)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(hingeFace, 0, connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Input);
				}
			}
			return null;
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000F619 File Offset: 0x0000D819
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000F620 File Offset: 0x0000D820
		public static int GetRotation(int data)
		{
			return data & 3;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000F625 File Offset: 0x0000D825
		public static bool GetOpen(int data)
		{
			return (data & 4) != 0;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000F62D File Offset: 0x0000D82D
		public static bool GetRightHanded(int data)
		{
			return (data & 8) == 0;
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000F635 File Offset: 0x0000D835
		public static int SetRotation(int data, int rotation)
		{
			return (data & -4) | (rotation & 3);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000F63F File Offset: 0x0000D83F
		public static int SetOpen(int data, bool open)
		{
			if (!open)
			{
				return data & -5;
			}
			return data | 4;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000F64C File Offset: 0x0000D84C
		public static int SetRightHanded(int data, bool rightHanded)
		{
			if (rightHanded)
			{
				return data & -9;
			}
			return data | 8;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000F659 File Offset: 0x0000D859
		public static bool IsTopPart(Terrain terrain, int x, int y, int z)
		{
			return BlocksManager.Blocks[terrain.GetCellContents(x, y - 1, z)] is DoorBlock;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000F674 File Offset: 0x0000D874
		public static bool IsBottomPart(Terrain terrain, int x, int y, int z)
		{
			return BlocksManager.Blocks[terrain.GetCellContents(x, y + 1, z)] is DoorBlock;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000F690 File Offset: 0x0000D890
		public static int GetHingeFace(int data)
		{
			int rotation = DoorBlock.GetRotation(data);
			int num = (rotation - 1 < 0) ? 3 : (rotation - 1);
			if (!DoorBlock.GetRightHanded(data))
			{
				num = CellFace.OppositeFace(num);
			}
			return num;
		}

		// Token: 0x04000120 RID: 288
		public float m_pivotDistance;

		// Token: 0x04000121 RID: 289
		public string m_modelName;

		// Token: 0x04000122 RID: 290
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x04000123 RID: 291
		public BlockMesh[] m_blockMeshesByData = new BlockMesh[16];

		// Token: 0x04000124 RID: 292
		public BoundingBox[][] m_collisionBoxesByData = new BoundingBox[16][];

		// Token: 0x04000125 RID: 293
		public float tx = 0.09375f;

		// Token: 0x04000126 RID: 294
		public float ty = 0.375f;
	}
}
