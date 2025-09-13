using System;

namespace Game
{
	// Token: 0x0200037D RID: 893
	public class TruthTableCircuitElectricElement : RotateableElectricElement
	{
		// Token: 0x06001DFB RID: 7675 RVA: 0x00113804 File Offset: 0x00111A04
		public TruthTableCircuitElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemTruthTableCircuitBlockBehavior = subsystemElectricity.Project.FindSubsystem<SubsystemTruthTableCircuitBlockBehavior>(true);
		}

		// Token: 0x06001DFC RID: 7676 RVA: 0x00113820 File Offset: 0x00111A20
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001DFD RID: 7677 RVA: 0x00113828 File Offset: 0x00111A28
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int num = 0;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null)
					{
						ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
						ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
						if (electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null)
						{
							if (ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
							{
								num |= 1;
							}
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right)
						{
							if (ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
							{
								num |= 2;
							}
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
						{
							if (ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
							{
								num |= 4;
							}
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left && ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
						{
							num |= 8;
						}
					}
				}
			}
			TruthTableData blockData = this.m_subsystemTruthTableCircuitBlockBehavior.GetBlockData(base.CellFaces[0].Point);
			this.m_voltage = ((blockData != null) ? ((float)blockData.Data[num] / 15f) : 0f);
			return this.m_voltage != voltage;
		}

		// Token: 0x0400154D RID: 5453
		public SubsystemTruthTableCircuitBlockBehavior m_subsystemTruthTableCircuitBlockBehavior;

		// Token: 0x0400154E RID: 5454
		public float m_voltage;
	}
}
