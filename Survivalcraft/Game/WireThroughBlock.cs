using System;
using Engine;

namespace Game
{
	// Token: 0x02000128 RID: 296
	public abstract class WireThroughBlock : CubeBlock, IElectricWireElementBlock, IElectricElementBlock
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x000235A3 File Offset: 0x000217A3
		public WireThroughBlock(int wiredTextureSlot, int unwiredTextureSlot)
		{
			this.m_wiredTextureSlot = wiredTextureSlot;
			this.m_unwiredTextureSlot = unwiredTextureSlot;
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x000235B9 File Offset: 0x000217B9
		public ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return null;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x000235BC File Offset: 0x000217BC
		public ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int wiredFace = WireThroughBlock.GetWiredFace(Terrain.ExtractData(value));
			if ((face == wiredFace || face == CellFace.OppositeFace(wiredFace)) && connectorFace == CellFace.OppositeFace(face))
			{
				return new ElectricConnectorType?(ElectricConnectorType.InputOutput);
			}
			return null;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x000235FC File Offset: 0x000217FC
		public int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00023604 File Offset: 0x00021804
		public int GetConnectedWireFacesMask(int value, int face)
		{
			int wiredFace = WireThroughBlock.GetWiredFace(Terrain.ExtractData(value));
			if (wiredFace == face || CellFace.OppositeFace(wiredFace) == face)
			{
				return 1 << wiredFace | 1 << CellFace.OppositeFace(wiredFace);
			}
			return 0;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00023640 File Offset: 0x00021840
		public override int GetFaceTextureSlot(int face, int value)
		{
			int wiredFace = WireThroughBlock.GetWiredFace(Terrain.ExtractData(value));
			if (wiredFace == face || CellFace.OppositeFace(wiredFace) == face)
			{
				return this.m_wiredTextureSlot;
			}
			return this.m_unwiredTextureSlot;
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00023674 File Offset: 0x00021874
		public override BlockPlacementData GetPlacementValue(SubsystemTerrain subsystemTerrain, ComponentMiner componentMiner, int value, TerrainRaycastResult raycastResult)
		{
			Vector3 forward = Matrix.CreateFromQuaternion(componentMiner.ComponentCreature.ComponentCreatureModel.EyeRotation).Forward;
			float num = float.NegativeInfinity;
			int wiredFace = 0;
			for (int i = 0; i < 6; i++)
			{
				float num2 = Vector3.Dot(CellFace.FaceToVector3(i), forward);
				if (num2 > num)
				{
					num = num2;
					wiredFace = i;
				}
			}
			return new BlockPlacementData
			{
				Value = Terrain.MakeBlockValue(this.BlockIndex, 0, WireThroughBlock.SetWiredFace(0, wiredFace)),
				CellFace = raycastResult.CellFace
			};
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00023703 File Offset: 0x00021903
		public static int GetWiredFace(int data)
		{
			if ((data & 3) == 0)
			{
				return 0;
			}
			if ((data & 3) == 1)
			{
				return 1;
			}
			return 4;
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00023715 File Offset: 0x00021915
		public static int SetWiredFace(int data, int wiredFace)
		{
			data &= -4;
			switch (wiredFace)
			{
			case 0:
			case 2:
				return data;
			case 1:
			case 3:
				return data | 1;
			default:
				return data | 2;
			}
		}

		// Token: 0x040002B7 RID: 695
		public int m_wiredTextureSlot;

		// Token: 0x040002B8 RID: 696
		public int m_unwiredTextureSlot;
	}
}
