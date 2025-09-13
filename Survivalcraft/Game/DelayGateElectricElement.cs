using System;

namespace Game
{
	// Token: 0x020002A2 RID: 674
	public class DelayGateElectricElement : BaseDelayGateElectricElement
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x000E1244 File Offset: 0x000DF444
		public override int DelaySteps
		{
			get
			{
				if (base.SubsystemElectricity.CircuitStep - this.m_lastDelayCalculationStep > 50)
				{
					this.m_delaySteps = null;
				}
				if (this.m_delaySteps == null)
				{
					int count = 0;
					DelayGateElectricElement.CountDelayPredecessors(this, ref count);
					this.m_delaySteps = new int?(DelayGateElectricElement.m_delaysByPredecessorsCount[count]);
					this.m_lastDelayCalculationStep = base.SubsystemElectricity.CircuitStep;
				}
				return this.m_delaySteps.Value;
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000E12B8 File Offset: 0x000DF4B8
		public DelayGateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000E12C4 File Offset: 0x000DF4C4
		public static void CountDelayPredecessors(DelayGateElectricElement delayGate, ref int count)
		{
			if (count < 2)
			{
				foreach (ElectricConnection connection in delayGate.Connections)
				{
					if (connection.ConnectorType == ElectricConnectorType.Input)
					{
						DelayGateElectricElement delayGateElectricElement = connection.NeighborElectricElement as DelayGateElectricElement;
						if (delayGateElectricElement != null)
						{
							count++;
							DelayGateElectricElement.CountDelayPredecessors(delayGateElectricElement, ref count);
							break;
						}
					}
				}
			}
		}

		// Token: 0x04001004 RID: 4100
		public int? m_delaySteps;

		// Token: 0x04001005 RID: 4101
		public int m_lastDelayCalculationStep;

		// Token: 0x04001006 RID: 4102
		public static int[] m_delaysByPredecessorsCount = new int[]
		{
			20,
			80,
			400
		};
	}
}
