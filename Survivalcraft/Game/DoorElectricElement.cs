using System;

namespace Game
{
	// Token: 0x020002A9 RID: 681
	public class DoorElectricElement : ElectricElement
	{
		// Token: 0x0600182D RID: 6189 RVA: 0x000E1CF2 File Offset: 0x000DFEF2
		public DoorElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			this.m_needsReset = true;
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x000E1D14 File Offset: 0x000DFF14
		public override bool Simulate()
		{
			int num = base.SubsystemElectricity.CircuitStep - this.m_lastChangeCircuitStep;
			float voltage = base.CalculateHighInputsCount() > 0;
			if (ElectricElement.IsSignalHigh(voltage) != ElectricElement.IsSignalHigh(this.m_voltage))
			{
				this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			}
			this.m_voltage = voltage;
			if (!ElectricElement.IsSignalHigh(this.m_voltage))
			{
				this.m_needsReset = false;
			}
			if (!this.m_needsReset)
			{
				if (num >= 10)
				{
					if (ElectricElement.IsSignalHigh(this.m_voltage))
					{
						CellFace cellFace = base.CellFaces[0];
						int data = Terrain.ExtractData(base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z));
						base.SubsystemElectricity.Project.FindSubsystem<SubsystemDoorBlockBehavior>(true).OpenCloseDoor(cellFace.X, cellFace.Y, cellFace.Z, !DoorBlock.GetOpen(data));
					}
				}
				else
				{
					base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10 - num);
				}
			}
			return false;
		}

		// Token: 0x0400100F RID: 4111
		public int m_lastChangeCircuitStep;

		// Token: 0x04001010 RID: 4112
		public bool m_needsReset;

		// Token: 0x04001011 RID: 4113
		public float m_voltage;
	}
}
