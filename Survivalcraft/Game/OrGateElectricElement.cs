using System;
using Engine;

namespace Game
{
	// Token: 0x02000314 RID: 788
	public class OrGateElectricElement : RotateableElectricElement
	{
		// Token: 0x06001A5B RID: 6747 RVA: 0x000F3AE8 File Offset: 0x000F1CE8
		public OrGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000F3AF2 File Offset: 0x000F1CF2
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000F3AFC File Offset: 0x000F1CFC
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

		// Token: 0x040011EF RID: 4591
		public float m_voltage;
	}
}
