using System;
using Engine;

namespace Game
{
	// Token: 0x0200026D RID: 621
	public class AndGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001654 RID: 5716 RVA: 0x000D33FB File Offset: 0x000D15FB
		public AndGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x000D3405 File Offset: 0x000D1605
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x000D3410 File Offset: 0x000D1610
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
			this.m_voltage = ((num == 2) ? ((float)num2 / 15f) : 0f);
			return this.m_voltage != voltage;
		}

		// Token: 0x04000EB8 RID: 3768
		public float m_voltage;
	}
}
