using System;
using Engine;

namespace Game
{
	// Token: 0x0200030E RID: 782
	public class NandGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001A40 RID: 6720 RVA: 0x000F2FC2 File Offset: 0x000F11C2
		public NandGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001A41 RID: 6721 RVA: 0x000F2FCC File Offset: 0x000F11CC
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A42 RID: 6722 RVA: 0x000F2FD4 File Offset: 0x000F11D4
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int num = 0;
			int num2 = 15;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num2 &= (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
					num++;
				}
			}
			this.m_voltage = ((num == 2) ? ((float)(~(float)num2 & 15) / 15f) : 0f);
			return this.m_voltage != voltage;
		}

		// Token: 0x040011DF RID: 4575
		public float m_voltage;
	}
}
