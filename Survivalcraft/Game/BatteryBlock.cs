using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200001A RID: 26
	public class BatteryBlock : Block, IElectricElementBlock
	{
		// Token: 0x06000106 RID: 262 RVA: 0x0000AC0C File Offset: 0x00008E0C
		public override void Initialize()
		{
			Model model = ContentManager.Get<Model>("Models/Battery", null);
			Matrix boneAbsoluteTransform = BlockMesh.GetBoneAbsoluteTransform(model.FindMesh("Battery", true).ParentBone);
			this.m_standaloneBlockMesh.AppendModelMeshPart(model.FindMesh("Battery", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0f, -0.5f, 0f), false, false, false, false, Color.White);
			this.m_blockMesh.AppendModelMeshPart(model.FindMesh("Battery", true).MeshParts[0], boneAbsoluteTransform * Matrix.CreateTranslation(0.5f, 0f, 0.5f), false, false, false, false, Color.White);
			this.m_collisionBoxes[0] = this.m_blockMesh.CalculateBoundingBox();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			if (toolLevel >= this.RequiredToolLevel)
			{
				int data = Terrain.ExtractData(oldValue);
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(138, 0, data),
					Count = 1
				});
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000AD31 File Offset: 0x00008F31
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000AD3C File Offset: 0x00008F3C
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateMeshVertices(this, x, y, z, this.m_blockMesh, Color.White, null, geometry.SubsetOpaque);
			generator.GenerateWireVertices(value, x, y, z, 4, 0.72f, Vector2.Zero, geometry.SubsetOpaque);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000AD8E File Offset: 0x00008F8E
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawMeshBlock(primitivesRenderer, this.m_standaloneBlockMesh, color, 1f * size, ref matrix, environmentData);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000ADA9 File Offset: 0x00008FA9
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new BatteryElectricElement(subsystemElectricity, new CellFace(x, y, z, 4));
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000ADBC File Offset: 0x00008FBC
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			if (face == 4 && SubsystemElectricity.GetConnectorDirection(4, 0, connectorFace) != null)
			{
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			return null;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000ADF0 File Offset: 0x00008FF0
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000ADF7 File Offset: 0x00008FF7
		public static int GetVoltageLevel(int data)
		{
			return 15 - (data & 15);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000AE00 File Offset: 0x00009000
		public static int SetVoltageLevel(int data, int voltageLevel)
		{
			return (data & -16) | 15 - (voltageLevel & 15);
		}

		// Token: 0x0400009F RID: 159
		public const int Index = 138;

		// Token: 0x040000A0 RID: 160
		public BlockMesh m_standaloneBlockMesh = new BlockMesh();

		// Token: 0x040000A1 RID: 161
		public BlockMesh m_blockMesh = new BlockMesh();

		// Token: 0x040000A2 RID: 162
		public BoundingBox[] m_collisionBoxes = new BoundingBox[1];
	}
}
