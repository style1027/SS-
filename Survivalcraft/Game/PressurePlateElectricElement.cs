using System;
using Engine;

namespace Game
{
	// Token: 0x0200032A RID: 810
	public class PressurePlateElectricElement : MountedElectricElement
	{
		// Token: 0x06001AE9 RID: 6889 RVA: 0x000F901A File Offset: 0x000F721A
		public PressurePlateElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x000F9024 File Offset: 0x000F7224
		public void Press(float pressure)
		{
			this.m_lastPressFrameIndex = Time.FrameIndex;
			if (pressure > this.m_pressure)
			{
				this.m_pressure = pressure;
				CellFace cellFace = base.CellFaces[0];
				base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/BlockPlaced", 1f, 0.3f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2.5f, true);
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 1);
			}
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x000F90B4 File Offset: 0x000F72B4
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000F90BC File Offset: 0x000F72BC
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			if (this.m_pressure > 0f && Time.FrameIndex - this.m_lastPressFrameIndex < 2)
			{
				this.m_voltage = PressurePlateElectricElement.PressureToVoltage(this.m_pressure);
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + 10);
			}
			else
			{
				if (ElectricElement.IsSignalHigh(this.m_voltage))
				{
					CellFace cellFace = base.CellFaces[0];
					base.SubsystemElectricity.SubsystemAudio.PlaySound("Audio/BlockPlaced", 0.6f, -0.1f, new Vector3((float)cellFace.X, (float)cellFace.Y, (float)cellFace.Z), 2.5f, true);
				}
				this.m_voltage = 0f;
				this.m_pressure = 0f;
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x000F9197 File Offset: 0x000F7397
		public override void OnCollide(CellFace cellFace, float velocity, ComponentBody componentBody)
		{
			this.Press(componentBody.Mass);
			componentBody.ApplyImpulse(new Vector3(0f, -2E-05f, 0f));
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x000F91C0 File Offset: 0x000F73C0
		public override void OnHitByProjectile(CellFace cellFace, WorldItem worldItem)
		{
			int num = Terrain.ExtractContents(worldItem.Value);
			Block block = BlocksManager.Blocks[num];
			this.Press(1f * block.Density);
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x000F91F4 File Offset: 0x000F73F4
		public static float PressureToVoltage(float pressure)
		{
			if (pressure <= 0f)
			{
				return 0f;
			}
			if (pressure < 1f)
			{
				return 0.53333336f;
			}
			if (pressure < 2f)
			{
				return 0.6f;
			}
			if (pressure < 5f)
			{
				return 0.6666667f;
			}
			if (pressure < 25f)
			{
				return 0.73333335f;
			}
			if (pressure < 100f)
			{
				return 0.8f;
			}
			if (pressure < 250f)
			{
				return 0.8666667f;
			}
			if (pressure < 500f)
			{
				return 0.93333334f;
			}
			return 1f;
		}

		// Token: 0x040012CA RID: 4810
		public float m_voltage;

		// Token: 0x040012CB RID: 4811
		public int m_lastPressFrameIndex;

		// Token: 0x040012CC RID: 4812
		public float m_pressure;
	}
}
