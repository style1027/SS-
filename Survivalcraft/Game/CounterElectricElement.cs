using System;
using Engine;

namespace Game
{
	// Token: 0x02000298 RID: 664
	public class CounterElectricElement : RotateableElectricElement
	{
		// Token: 0x060017EA RID: 6122 RVA: 0x000E02B8 File Offset: 0x000DE4B8
		public CounterElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			float? num = subsystemElectricity.ReadPersistentVoltage(cellFace.Point);
			if (num != null)
			{
				this.m_counter = (int)MathUtils.Round(MathUtils.Abs(num.Value) * 15f);
				this.m_overflow = (num.Value < 0f);
			}
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x000E032C File Offset: 0x000DE52C
		public override float GetOutputVoltage(int face)
		{
			ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, base.Rotation, face);
			if (connectorDirection != null)
			{
				if (connectorDirection.Value == ElectricConnectorDirection.Top)
				{
					return (float)this.m_counter / 15f;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Bottom)
				{
					return this.m_overflow > false;
				}
			}
			return 0f;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x000E0394 File Offset: 0x000DE594
		public override bool Simulate()
		{
			int counter = this.m_counter;
			bool overflow = this.m_overflow;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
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
							flag = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left)
						{
							flag2 = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
						{
							flag3 = ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
						}
					}
				}
			}
			if (flag && this.m_plusAllowed)
			{
				this.m_plusAllowed = false;
				if (this.m_counter < 15)
				{
					this.m_counter++;
					this.m_overflow = false;
				}
				else
				{
					this.m_counter = 0;
					this.m_overflow = true;
				}
			}
			else if (flag2 && this.m_minusAllowed)
			{
				this.m_minusAllowed = false;
				if (this.m_counter > 0)
				{
					this.m_counter--;
					this.m_overflow = false;
				}
				else
				{
					this.m_counter = 15;
					this.m_overflow = true;
				}
			}
			else if (flag3 && this.m_resetAllowed)
			{
				this.m_counter = 0;
				this.m_overflow = false;
			}
			if (!flag)
			{
				this.m_plusAllowed = true;
			}
			if (!flag2)
			{
				this.m_minusAllowed = true;
			}
			if (!flag3)
			{
				this.m_resetAllowed = true;
			}
			if (this.m_counter != counter || this.m_overflow != overflow)
			{
				base.SubsystemElectricity.WritePersistentVoltage(base.CellFaces[0].Point, (float)this.m_counter / 15f * (float)((!this.m_overflow) ? 1 : -1));
				return true;
			}
			return false;
		}

		// Token: 0x04000FDC RID: 4060
		public bool m_plusAllowed = true;

		// Token: 0x04000FDD RID: 4061
		public bool m_minusAllowed = true;

		// Token: 0x04000FDE RID: 4062
		public bool m_resetAllowed = true;

		// Token: 0x04000FDF RID: 4063
		public int m_counter;

		// Token: 0x04000FE0 RID: 4064
		public bool m_overflow;
	}
}
