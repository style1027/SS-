using System;

namespace Game
{
	// Token: 0x0200028F RID: 655
	public class ChristmasTreeElectricElement : ElectricElement
	{
		// Token: 0x060017B1 RID: 6065 RVA: 0x000DE708 File Offset: 0x000DC908
		public ChristmasTreeElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace, int value) : base(subsystemElectricity, cellFace)
		{
			this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			this.m_voltage = (ChristmasTreeBlock.GetLightState(Terrain.ExtractData(value)) > false);
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000DE738 File Offset: 0x000DC938
		public override bool Simulate()
		{
			int num = base.SubsystemElectricity.CircuitStep - this.m_lastChangeCircuitStep;
			float voltage = base.CalculateHighInputsCount() > 0;
			if (ElectricElement.IsSignalHigh(voltage) != ElectricElement.IsSignalHigh(this.m_voltage))
			{
				this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			}
			this.m_voltage = voltage;
			if (num >= 10)
			{
				CellFace cellFace = base.CellFaces[0];
				int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
				int data = ChristmasTreeBlock.SetLightState(Terrain.ExtractData(cellValue), ElectricElement.IsSignalHigh(this.m_voltage));
				int value = Terrain.ReplaceData(cellValue, data);
				base.SubsystemElectricity.SubsystemTerrain.ChangeCell(cellFace.X, cellFace.Y, cellFace.Z, value, true, null);
			}
			else
			{
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10 - num);
			}
			return false;
		}

		// Token: 0x04000FA5 RID: 4005
		public int m_lastChangeCircuitStep;

		// Token: 0x04000FA6 RID: 4006
		public float m_voltage;
	}
}
