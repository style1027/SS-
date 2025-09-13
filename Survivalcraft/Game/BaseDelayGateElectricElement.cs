using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x02000272 RID: 626
	public abstract class BaseDelayGateElectricElement : RotateableElectricElement
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001671 RID: 5745
		public abstract int DelaySteps { get; }

		// Token: 0x06001672 RID: 5746 RVA: 0x000D3AE1 File Offset: 0x000D1CE1
		public BaseDelayGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001673 RID: 5747 RVA: 0x000D3AF6 File Offset: 0x000D1CF6
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001674 RID: 5748 RVA: 0x000D3B00 File Offset: 0x000D1D00
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			int delaySteps = this.DelaySteps;
			float num = 0f;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num = connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace);
					break;
				}
			}
			if (delaySteps > 0)
			{
				float value;
				if (this.m_voltagesHistory.TryGetValue(base.SubsystemElectricity.CircuitStep, out value))
				{
					this.m_voltage = value;
					this.m_voltagesHistory.Remove(base.SubsystemElectricity.CircuitStep);
				}
				if (num != this.m_lastStoredVoltage)
				{
					this.m_lastStoredVoltage = num;
					if (this.m_voltagesHistory.Count < 300)
					{
						this.m_voltagesHistory[base.SubsystemElectricity.CircuitStep + this.DelaySteps] = num;
						base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + this.DelaySteps);
					}
				}
			}
			else
			{
				this.m_voltage = num;
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x04000EC3 RID: 3779
		public float m_voltage;

		// Token: 0x04000EC4 RID: 3780
		public float m_lastStoredVoltage;

		// Token: 0x04000EC5 RID: 3781
		public Dictionary<int, float> m_voltagesHistory = new Dictionary<int, float>();
	}
}
