using System;
using Engine;

namespace Game
{
	// Token: 0x02000269 RID: 617
	public class AnalogToDigitalConverterElectricElement : RotateableElectricElement
	{
		// Token: 0x06001649 RID: 5705 RVA: 0x000D301D File Offset: 0x000D121D
		public AnalogToDigitalConverterElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000D3028 File Offset: 0x000D1228
		public override float GetOutputVoltage(int face)
		{
			ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, base.Rotation, face);
			if (connectorDirection != null)
			{
				if (connectorDirection.Value == ElectricConnectorDirection.Top)
				{
					return (this.m_bits & 1) != 0;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Right)
				{
					return (this.m_bits & 2) != 0;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Bottom)
				{
					return (this.m_bits & 4) != 0;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Left)
				{
					return (this.m_bits & 8) != 0;
				}
			}
			return 0f;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000D30C0 File Offset: 0x000D12C0
		public override bool Simulate()
		{
			int bits = this.m_bits;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null && connectorDirection.Value == ElectricConnectorDirection.In)
					{
						float outputVoltage = connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace);
						this.m_bits = (int)MathUtils.Round(outputVoltage * 15f);
					}
				}
			}
			return this.m_bits != bits;
		}

		// Token: 0x04000EB5 RID: 3765
		public int m_bits;
	}
}
