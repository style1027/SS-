using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x0200012E RID: 302
	public abstract class WoodBlock : CubeBlock
	{
		// Token: 0x06000616 RID: 1558 RVA: 0x00023787 File Offset: 0x00021987
		public WoodBlock(int cutTextureSlot, int sideTextureSlot)
		{
			this.m_cutTextureSlot = cutTextureSlot;
			this.m_sideTextureSlot = sideTextureSlot;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000237A0 File Offset: 0x000219A0
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			int cutFace = WoodBlock.GetCutFace(Terrain.ExtractData(value));
			if (cutFace == 0)
			{
				generator.GenerateCubeVertices(this, value, x, y, z, 1, 0, 0, Color.White, geometry.OpaqueSubsetsByFace);
				return;
			}
			if (cutFace == 4)
			{
				generator.GenerateCubeVertices(this, value, x, y, z, Color.White, geometry.OpaqueSubsetsByFace);
				return;
			}
			generator.GenerateCubeVertices(this, value, x, y, z, 0, 1, 1, Color.White, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00023814 File Offset: 0x00021A14
		public override int GetFaceTextureSlot(int face, int value)
		{
			int cutFace = WoodBlock.GetCutFace(Terrain.ExtractData(value));
			if (cutFace == face || CellFace.OppositeFace(cutFace) == face)
			{
				return this.m_cutTextureSlot;
			}
			return this.m_sideTextureSlot;
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00023848 File Offset: 0x00021A48
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = float.NegativeInfinity;
			int cutFace = 0;
			for (int i = 0; i < 6; i++)
			{
				float num2 = Vector3.Dot(CellFace.FaceToVector3(i), forward);
				if (num2 > num)
				{
					num = num2;
					cutFace = i;
				}
			}
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, WoodBlock.SetCutFace(0, cutFace)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x000238D8 File Offset: 0x00021AD8
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			int data = Terrain.ExtractData(oldValue);
			data = WoodBlock.SetCutFace(data, 4);
			dropValues.Add(new BlockDropValue
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, data),
				Count = 1
			});
			showDebris = true;
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00023924 File Offset: 0x00021B24
		public static int GetCutFace(int data)
		{
			data &= 3;
			if (data == 0)
			{
				return 4;
			}
			if (data != 1)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00023939 File Offset: 0x00021B39
		public static int SetCutFace(int data, int cutFace)
		{
			data &= -4;
			switch (cutFace)
			{
			case 0:
			case 2:
				return data | 1;
			case 1:
			case 3:
				return data | 2;
			default:
				return data;
			}
		}

		// Token: 0x040002BE RID: 702
		public int m_cutTextureSlot;

		// Token: 0x040002BF RID: 703
		public int m_sideTextureSlot;
	}
}
