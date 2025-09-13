using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x02000127 RID: 295
	public class WireBlock : Block, IElectricWireElementBlock, IElectricElementBlock, IPaintableBlock
	{
		// Token: 0x060005F2 RID: 1522 RVA: 0x00022F1C File Offset: 0x0002111C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Wire", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Wire", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Wire", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_standaloneBlockMesh.TransformTextureCoordinates(Matrix.CreateTranslation(0.9375f, 0f, 0f), -1);
			for (int i = 0; i < 6; i++)
			{
				Vector3 v = CellFace.FaceToVector3(i);
				Vector3 v2 = new Vector3(0.5f, 0.5f, 0.5f) - 0.5f * v;
				Vector3 v3;
				Vector3 v4;
				if (v.X != 0f)
				{
					v3 = new Vector3(0f, 1f, 0f);
					v4 = new Vector3(0f, 0f, 1f);
				}
				else if (v.Y != 0f)
				{
					v3 = new Vector3(1f, 0f, 0f);
					v4 = new Vector3(0f, 0f, 1f);
				}
				else
				{
					v3 = new Vector3(1f, 0f, 0f);
					v4 = new Vector3(0f, 1f, 0f);
				}
				Vector3 v5 = v2 - 0.5f * v3 - 0.5f * v4;
				Vector3 v6 = v2 + 0.5f * v3 + 0.5f * v4 + 0.05f * v;
				this.m_collisionBoxesByFace[i] = new BoundingBox(Vector3.Min(v5, v6), Vector3.Max(v5, v6));
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00023119 File Offset: 0x00021319
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return null;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0002311C File Offset: 0x0002131C
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if (!WireBlock.WireExistsOnFace(value, face))
			{
				return null;
			}
			return new ElectricConnectorType?(ElectricConnectorType.InputOutput);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00023144 File Offset: 0x00021344
		public int GetConnectionMask(int value)
		{
			int? color = WireBlock.GetColor(Terrain.ExtractData(value));
			if (color == null)
			{
				return int.MaxValue;
			}
			return 1 << color.Value;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00023178 File Offset: 0x00021378
		public int GetConnectedWireFacesMask(int value, int face)
		{
			int num = 0;
			if (WireBlock.WireExistsOnFace(value, face))
			{
				int num2 = CellFace.OppositeFace(face);
				bool flag = false;
				for (int i = 0; i < 6; i++)
				{
					if (i == face)
					{
						num |= 1 << i;
					}
					else if (i != num2 && WireBlock.WireExistsOnFace(value, i))
					{
						num |= 1 << i;
						flag = true;
					}
				}
				if (flag && WireBlock.WireExistsOnFace(value, num2))
				{
					num |= 1 << num2;
				}
			}
			return num;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000231E4 File Offset: 0x000213E4
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			BoundingBox[] array = new BoundingBox[6];
			for (int i = 0; i < 6; i++)
			{
				array[i] = (WireBlock.WireExistsOnFace(value, i) ? this.m_collisionBoxesByFace[i] : default(BoundingBox));
			}
			return array;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0002322C File Offset: 0x0002142C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			for (int i = 0; i < 6; i++)
			{
				if (WireBlock.WireExistsOnFace(value, i))
				{
					generator.GenerateWireVertices(value, x, y, z, i, 0f, Vector2.Zero, geometry.SubsetOpaque);
				}
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0002326C File Offset: 0x0002146C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int? paintColor = this.GetPaintColor(value);
			Color color2 = (paintColor != null) ? (color * SubsystemPalette.GetColor(environmentData, paintColor)) : (1.25f * WireBlock.WireColor * color);
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color2, 2f * size, ref matrix, environmentData);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000232CC File Offset: 0x000214CC
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Point3 point = CellFace.FaceToPoint3(raycastResult.CellFace.Face);
			int cellValue = subsystemTerrain.Terrain.GetCellValue(raycastResult.CellFace.X + point.X, raycastResult.CellFace.Y + point.Y, raycastResult.CellFace.Z + point.Z);
			int num = Terrain.ExtractContents(cellValue);
			Block block = BlocksManager.Blocks[num];
			int wireFacesBitmask = WireBlock.GetWireFacesBitmask(cellValue);
			int num2 = wireFacesBitmask | 1 << raycastResult.CellFace.Face;
			if (num2 != wireFacesBitmask || !(block is WireBlock))
			{
				return new BlockPlacementData
				{
					Value = WireBlock.SetWireFacesBitmask(value, num2),
					CellFace = raycastResult.CellFace
				};
			}
			return default(BlockPlacementData);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000233A0 File Offset: 0x000215A0
		public override BlockPlacementData GetDigValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, int toolValue, TerrainRaycastResult raycastResult)
		{
			int wireFacesBitmask = WireBlock.GetWireFacesBitmask(value);
			wireFacesBitmask &= ~(1 << raycastResult.CollisionBoxIndex);
			return new BlockPlacementData
			{
				Value = WireBlock.SetWireFacesBitmask(value, wireFacesBitmask),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000233EC File Offset: 0x000215EC
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int? paintColor = this.GetPaintColor(oldValue);
			for (int i = 0; i < 6; i++)
			{
				if (WireBlock.WireExistsOnFace(oldValue, i) && !WireBlock.WireExistsOnFace(newValue, i))
				{
					dropValues.Add(new BlockDropValue
					{
						Value = Terrain.MakeBlockValue(133, 0, WireBlock.SetColor(0, paintColor)),
						Count = 1
					});
				}
			}
			showDebris = (dropValues.Count > 0);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0002345D File Offset: 0x0002165D
		public override IEnumerable<int> GetCreativeValues()
		{
			return new WireBlock.<GetCreativeValues>d__15(-2);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x00023468 File Offset: 0x00021668
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			int? paintColor = this.GetPaintColor(value);
			return SubsystemPalette.GetName(subsystemTerrain, paintColor, base.GetDisplayName(subsystemTerrain, value));
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0002348C File Offset: 0x0002168C
		public int? GetPaintColor(int value)
		{
			return WireBlock.GetColor(Terrain.ExtractData(value));
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0002349C File Offset: 0x0002169C
		public int Paint(SubsystemTerrain subsystemTerrain, int value, int? color)
		{
			int data = Terrain.ExtractData(value);
			return Terrain.ReplaceData(value, WireBlock.SetColor(data, color));
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000234BD File Offset: 0x000216BD
		public static bool WireExistsOnFace(int value, int face)
		{
			return (WireBlock.GetWireFacesBitmask(value) & 1 << face) != 0;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x000234CF File Offset: 0x000216CF
		public static int GetWireFacesBitmask(int value)
		{
			if (Terrain.ExtractContents(value) == 133)
			{
				return Terrain.ExtractData(value) & 63;
			}
			return 0;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x000234EC File Offset: 0x000216EC
		public static int SetWireFacesBitmask(int value, int bitmask)
		{
			int num = Terrain.ExtractData(value);
			num &= -64;
			num |= (bitmask & 63);
			return Terrain.ReplaceData(Terrain.ReplaceContents(value, 133), num);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00023520 File Offset: 0x00021720
		public static int? GetColor(int data)
		{
			if ((data & 64) != 0)
			{
				return new int?(data >> 7 & 15);
			}
			return null;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00023548 File Offset: 0x00021748
		public static int SetColor(int data, int? color)
		{
			if (color != null)
			{
				return (data & -1985) | 64 | (color.Value & 15) << 7;
			}
			return data & -1985;
		}

		// Token: 0x040002B3 RID: 691
		public const int Index = 133;

		// Token: 0x040002B4 RID: 692
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040002B5 RID: 693
		public BoundingBox[] m_collisionBoxesByFace = new BoundingBox[6];

		// Token: 0x040002B6 RID: 694
		public static readonly Color WireColor = new Color(79, 36, 21);
	}
}
