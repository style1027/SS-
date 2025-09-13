using System;

namespace Game
{
	// Token: 0x020002E4 RID: 740
	public class HygrometerElectricElement : ElectricElement
	{
		// Token: 0x0600196D RID: 6509 RVA: 0x000EE8AA File Offset: 0x000ECAAA
		public HygrometerElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x000EE8B4 File Offset: 0x000ECAB4
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x000EE8BC File Offset: 0x000ECABC
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			CellFace cellFace = base.CellFaces[0];
			int humidity = base.SubsystemElectricity.SubsystemTerrain.Terrain.GetHumidity(cellFace.X, cellFace.Z);
			this.m_voltage = (float)humidity / 15f;
			return this.m_voltage != voltage;
		}

		// Token: 0x0400114D RID: 4429
		public float m_voltage;
	}
}
