using System;
using Engine;

namespace Game
{
	// Token: 0x02000375 RID: 885
	public class ThermometerElectricElement : ElectricElement
	{
		// Token: 0x06001DE3 RID: 7651 RVA: 0x00113235 File Offset: 0x00111435
		public ThermometerElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemMetersBlockBehavior = base.SubsystemElectricity.Project.FindSubsystem<SubsystemMetersBlockBehavior>(true);
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x00113256 File Offset: 0x00111456
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x00113260 File Offset: 0x00111460
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			CellFace cellFace = base.CellFaces[0];
			this.m_voltage = MathUtils.Saturate((float)this.m_subsystemMetersBlockBehavior.GetThermometerReading(cellFace.X, cellFace.Y, cellFace.Z) / 15f);
			float num = 0.5f * (0.9f + 0.00020000001f * (float)(this.GetHashCode() % 1000));
			base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + MathUtils.Max((int)(num / 0.01f), 1));
			return this.m_voltage != voltage;
		}

		// Token: 0x0400152E RID: 5422
		public SubsystemMetersBlockBehavior m_subsystemMetersBlockBehavior;

		// Token: 0x0400152F RID: 5423
		public float m_voltage;

		// Token: 0x04001530 RID: 5424
		public const float m_pollingPeriod = 0.5f;
	}
}
