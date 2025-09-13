using System;
using Engine;

namespace Game
{
	// Token: 0x020003B2 RID: 946
	public class XorGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001F2B RID: 7979 RVA: 0x0011BE8C File Offset: 0x0011A08C
		public XorGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x0011BE96 File Offset: 0x0011A096
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x0011BEA0 File Offset: 0x0011A0A0
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int? num = null;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					int num2 = (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
					num = ((num == null) ? new int?(num2) : (num ^= num2));
				}
			}
			this.m_voltage = ((num != null) ? ((float)num.Value / 15f) : 0f);
			return this.m_voltage != voltage;
		}

		// Token: 0x040015C6 RID: 5574
		public float m_voltage;
	}
}
