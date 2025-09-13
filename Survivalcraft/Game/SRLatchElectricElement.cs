using System;

namespace Game
{
	// Token: 0x02000354 RID: 852
	public class SRLatchElectricElement : RotateableElectricElement
	{
		// Token: 0x06001C76 RID: 7286 RVA: 0x00100040 File Offset: 0x000FE240
		public SRLatchElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			float? num = subsystemElectricity.ReadPersistentVoltage(cellFace.Point);
			if (num != null)
			{
				this.m_voltage = num.Value;
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x0010008E File Offset: 0x000FE28E
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00100098 File Offset: 0x000FE298
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null)
					{
						if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right)
						{
							flag2 = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left)
						{
							flag = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
						{
							flag3 = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
							flag4 = true;
						}
					}
				}
			}
			if (flag4)
			{
				if (flag3 && this.m_clockAllowed)
				{
					this.m_clockAllowed = false;
					if (flag && flag2)
					{
						this.m_voltage = !ElectricElement.IsSignalHigh(this.m_voltage);
					}
					else if (flag)
					{
						this.m_voltage = 1f;
					}
					else if (flag2)
					{
						this.m_voltage = 0f;
					}
				}
			}
			else if (flag && this.m_setAllowed)
			{
				this.m_setAllowed = false;
				this.m_voltage = 1f;
			}
			else if (flag2 && this.m_resetAllowed)
			{
				this.m_resetAllowed = false;
				this.m_voltage = 0f;
			}
			if (!flag3)
			{
				this.m_clockAllowed = true;
			}
			if (!flag)
			{
				this.m_setAllowed = true;
			}
			if (!flag2)
			{
				this.m_resetAllowed = true;
			}
			if (this.m_voltage != voltage)
			{
				base.SubsystemElectricity.WritePersistentVoltage(base.CellFaces[0].Point, this.m_voltage);
				return true;
			}
			return false;
		}

		// Token: 0x040013E1 RID: 5089
		public bool m_setAllowed = true;

		// Token: 0x040013E2 RID: 5090
		public bool m_resetAllowed = true;

		// Token: 0x040013E3 RID: 5091
		public bool m_clockAllowed = true;

		// Token: 0x040013E4 RID: 5092
		public float m_voltage;
	}
}
