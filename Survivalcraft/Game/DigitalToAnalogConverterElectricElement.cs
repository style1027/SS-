using System;

namespace Game
{
	// Token: 0x020002A6 RID: 678
	public class DigitalToAnalogConverterElectricElement : RotateableElectricElement
	{
		// Token: 0x0600181A RID: 6170 RVA: 0x000E1895 File Offset: 0x000DFA95
		public DigitalToAnalogConverterElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x000E189F File Offset: 0x000DFA9F
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x000E18A8 File Offset: 0x000DFAA8
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			this.m_voltage = 0f;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input && ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null)
					{
						if (connectorDirection.Value == ElectricConnectorDirection.Top)
						{
							this.m_voltage += 0.06666667f;
						}
						if (connectorDirection.Value == ElectricConnectorDirection.Right)
						{
							this.m_voltage += 0.13333334f;
						}
						if (connectorDirection.Value == ElectricConnectorDirection.Bottom)
						{
							this.m_voltage += 0.26666668f;
						}
						if (connectorDirection.Value == ElectricConnectorDirection.Left)
						{
							this.m_voltage += 0.53333336f;
						}
					}
				}
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x0400100B RID: 4107
		public float m_voltage;
	}
}
