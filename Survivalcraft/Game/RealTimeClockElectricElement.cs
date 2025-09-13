using System;
using Engine;

namespace Game
{
	// Token: 0x02000339 RID: 825
	public class RealTimeClockElectricElement : RotateableElectricElement
	{
		// Token: 0x06001B46 RID: 6982 RVA: 0x000FB2D5 File Offset: 0x000F94D5
		public RealTimeClockElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemTimeOfDay = base.SubsystemElectricity.Project.FindSubsystem<SubsystemTimeOfDay>(true);
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x000FB300 File Offset: 0x000F9500
		public override float GetOutputVoltage(int face)
		{
			ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, base.Rotation, face);
			if (connectorDirection != null)
			{
				if (connectorDirection.Value == ElectricConnectorDirection.Top)
				{
					return (float)(this.GetClockValue() & 15) / 15f;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Right)
				{
					return (float)(this.GetClockValue() >> 4 & 15) / 15f;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Bottom)
				{
					return (float)(this.GetClockValue() >> 8 & 15) / 15f;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.Left)
				{
					return (float)(this.GetClockValue() >> 12 & 15) / 15f;
				}
				if (connectorDirection.Value == ElectricConnectorDirection.In)
				{
					return (float)(this.GetClockValue() >> 16 & 15) / 15f;
				}
			}
			return 0f;
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x000FB3D0 File Offset: 0x000F95D0
		public override bool Simulate()
		{
			double day = this.m_subsystemTimeOfDay.Day;
			int num = (int)(((MathUtils.Ceiling(day * 4096.0) + 0.5) / 4096.0 - day) * 1200.0 / 0.009999999776482582);
			int circuitStep = MathUtils.Max(base.SubsystemElectricity.FrameStartCircuitStep + num, base.SubsystemElectricity.CircuitStep + 1);
			base.SubsystemElectricity.QueueElectricElementForSimulation(this, circuitStep);
			int clockValue = this.GetClockValue();
			if (clockValue != this.m_lastClockValue)
			{
				this.m_lastClockValue = clockValue;
				return true;
			}
			return false;
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x000FB46C File Offset: 0x000F966C
		public int GetClockValue()
		{
			return (int)(this.m_subsystemTimeOfDay.Day * 4096.0);
		}

		// Token: 0x04001317 RID: 4887
		public SubsystemTimeOfDay m_subsystemTimeOfDay;

		// Token: 0x04001318 RID: 4888
		public int m_lastClockValue = -1;

		// Token: 0x04001319 RID: 4889
		public const int m_periodsPerDay = 4096;
	}
}
