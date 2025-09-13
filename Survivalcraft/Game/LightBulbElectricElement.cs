using System;
using Engine;

namespace Game
{
	// Token: 0x020002F8 RID: 760
	public class LightBulbElectricElement : MountedElectricElement
	{
		// Token: 0x060019CC RID: 6604 RVA: 0x000EF628 File Offset: 0x000ED828
		public LightBulbElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace, int value) : base(subsystemElectricity, cellFace)
		{
			this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			int data = Terrain.ExtractData(value);
			this.m_intensity = LightbulbBlock.GetLightIntensity(data);
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x000EF664 File Offset: 0x000ED864
		public override bool Simulate()
		{
			int num = base.SubsystemElectricity.CircuitStep - this.m_lastChangeCircuitStep;
			float num2 = 0f;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num2 = MathUtils.Max(num2, connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
				}
			}
			int intensity = this.m_intensity;
			this.m_intensity = MathUtils.Clamp((int)MathUtils.Round((num2 - 0.5f) * 30f), 0, 15);
			if (this.m_intensity != intensity)
			{
				this.m_lastChangeCircuitStep = base.SubsystemElectricity.CircuitStep;
			}
			if (num >= 10)
			{
				CellFace cellFace = base.CellFaces[0];
				int cellValue = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetCellValue(cellFace.X, cellFace.Y, cellFace.Z);
				int data = LightbulbBlock.SetLightIntensity(Terrain.ExtractData(cellValue), this.m_intensity);
				int value = Terrain.ReplaceData(cellValue, data);
				base.SubsystemElectricity.SubsystemTerrain.ChangeCell(cellFace.X, cellFace.Y, cellFace.Z, value, true, null);
			}
			else
			{
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10 - num);
			}
			return false;
		}

		// Token: 0x0400116A RID: 4458
		public int m_intensity;

		// Token: 0x0400116B RID: 4459
		public int m_lastChangeCircuitStep;
	}
}
