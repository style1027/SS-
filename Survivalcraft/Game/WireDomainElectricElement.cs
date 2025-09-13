using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x020003AC RID: 940
	public class WireDomainElectricElement : ElectricElement
	{
		// Token: 0x06001EF9 RID: 7929 RVA: 0x00119921 File Offset: 0x00117B21
		public WireDomainElectricElement(SubsystemElectricity subsystemElectricity, IEnumerable<CellFace> cellFaces) : base(subsystemElectricity, cellFaces)
		{
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x0011992B File Offset: 0x00117B2B
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x00119934 File Offset: 0x00117B34
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int num = 0;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num |= (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
				}
			}
			this.m_voltage = (float)num / 15f;
			return this.m_voltage != voltage;
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x001199D4 File Offset: 0x00117BD4
		public override void OnNeighborBlockChanged(CellFace cellFace, int neighborX, int neighborY, int neighborZ)
		{
			int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
			int num = Terrain.ExtractContents(cellValue);
			if (!(BlocksManager.Blocks[num] is WireBlock))
			{
				return;
			}
			int wireFacesBitmask = WireBlock.GetWireFacesBitmask(cellValue);
			int num2 = wireFacesBitmask;
			if (WireBlock.WireExistsOnFace(cellValue, cellFace.Face))
			{
				Point3 point = CellFace.FaceToPoint3(cellFace.Face);
				int cellValue2 = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X - point.X, cellFace.Y - point.Y, cellFace.Z - point.Z);
				Block block = BlocksManager.Blocks[Terrain.ExtractContents(cellValue2)];
				if (!block.IsCollidable || block.IsTransparent)
				{
					num2 &= ~(1 << cellFace.Face);
				}
			}
			if (num2 == 0)
			{
				base.SubsystemElectricity.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, 0, false, false, null);
				return;
			}
			if (num2 != wireFacesBitmask)
			{
				int newValue = WireBlock.SetWireFacesBitmask(cellValue, num2);
				base.SubsystemElectricity.SubsystemTerrain.DestroyCell(0, cellFace.X, cellFace.Y, cellFace.Z, newValue, false, false, null);
			}
		}

		// Token: 0x04001589 RID: 5513
		public float m_voltage;
	}
}
