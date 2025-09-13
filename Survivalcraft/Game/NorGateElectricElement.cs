using System;
using Engine;

namespace Game
{
	// Token: 0x0200030F RID: 783
	public class NorGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001A43 RID: 6723 RVA: 0x000F3090 File Offset: 0x000F1290
		public NorGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001A44 RID: 6724 RVA: 0x000F309A File Offset: 0x000F129A
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A45 RID: 6725 RVA: 0x000F30A4 File Offset: 0x000F12A4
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
			this.m_voltage = (float)(~(float)num & 15) / 15f;
			return this.m_voltage != voltage;
		}

		// Token: 0x040011E0 RID: 4576
		public float m_voltage;
	}
}
