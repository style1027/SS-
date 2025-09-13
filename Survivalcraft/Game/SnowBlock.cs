using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020000FF RID: 255
	public class SnowBlock : CubeBlock
	{
		// Token: 0x06000533 RID: 1331 RVA: 0x0001E34E File Offset: 0x0001C54E
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			return face != 5;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001E358 File Offset: 0x0001C558
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCubeVertices(this, value, x, y, z, 0.125f, 0.125f, 0.125f, 0.125f, Color.White, Color.White, Color.White, Color.White, Color.White, -1, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001E3A8 File Offset: 0x0001C5A8
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			if (toolLevel >= this.RequiredToolLevel)
			{
				int num = this.Random.Int(1, 3);
				for (int i = 0; i < num; i++)
				{
					dropValues.Add(new BlockDropValue
					{
						Value = Terrain.MakeBlockValue(85),
						Count = 1
					});
				}
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001E403 File Offset: 0x0001C603
		public override BoundingBox[] GetCustomCollisionBoxes(SubsystemTerrain terrain, int value)
		{
			return this.m_collisionBoxes;
		}

		// Token: 0x04000265 RID: 613
		public const int Index = 61;

		// Token: 0x04000266 RID: 614
		public BoundingBox[] m_collisionBoxes = new BoundingBox[]
		{
			new BoundingBox(new Vector3(0f, 0f, 0f), new Vector3(1f, 0.125f, 1f))
		};
	}
}
