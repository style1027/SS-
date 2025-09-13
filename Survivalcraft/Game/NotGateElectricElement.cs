using System;
using Engine;

namespace Game
{
	// Token: 0x02000310 RID: 784
	public class NotGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001A46 RID: 6726 RVA: 0x000F3148 File Offset: 0x000F1348
		public NotGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x000F3152 File Offset: 0x000F1352
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x000F315C File Offset: 0x000F135C
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int num = 0;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num = (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
					break;
				}
			}
			this.m_voltage = (float)(~(float)num & 15) / 15f;
			return this.m_voltage != voltage;
		}

		// Token: 0x040011E1 RID: 4577
		public float m_voltage;
	}
}
