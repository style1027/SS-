using System;
using Engine;
using Game.NetWork;

namespace Game
{
	// Token: 0x02000335 RID: 821
	public class RandomGeneratorElectricElement : RotateableElectricElement
	{
		// Token: 0x06001B3A RID: 6970 RVA: 0x000FAD08 File Offset: 0x000F8F08
		public RandomGeneratorElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			float? num = base.SubsystemElectricity.ReadPersistentVoltage(base.CellFaces[0].Point);
			this.m_voltage = ((num != null) ? num.Value : this.GetRandomVoltage());
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x000FAD65 File Offset: 0x000F8F65
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000FAD70 File Offset: 0x000F8F70
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			bool flag = false;
			bool flag2 = false;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					if (ElectricElement.IsSignalHigh(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace)))
					{
						if (this.m_clockAllowed)
						{
							flag = true;
							this.m_clockAllowed = false;
						}
					}
					else
					{
						this.m_clockAllowed = true;
					}
					flag2 = true;
				}
			}
			if (flag2)
			{
				if (flag)
				{
					this.m_voltage = this.GetRandomVoltage();
				}
			}
			else
			{
				this.m_voltage = this.GetRandomVoltage();
				base.SubsystemElectricity.QueueElectricElementForSimulation(this, base.SubsystemElectricity.CircuitStep + MathUtils.Max((int)(RandomGeneratorElectricElement.s_random.Float(0.25f, 0.75f) / 0.01f), 1));
			}
			if (this.m_voltage != voltage)
			{
				base.SubsystemElectricity.WritePersistentVoltage(base.CellFaces[0].Point, this.m_voltage);
				return true;
			}
			return false;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000FAEA8 File Offset: 0x000F90A8
		public float GetRandomVoltage()
		{
			float v = 0f;
			if (CommonLib.WorkType != WorkType.Client)
			{
				return (float)RandomGeneratorElectricElement.s_random.Int(0, 15) / 15f;
			}
			float? vv = base.SubsystemElectricity.ReadPersistentVoltage(base.CellFaces[0].Point);
			if (vv != null)
			{
				v = vv.Value;
			}
			return v;
		}

		// Token: 0x04001305 RID: 4869
		public bool m_clockAllowed = true;

		// Token: 0x04001306 RID: 4870
		public float m_voltage;

		// Token: 0x04001307 RID: 4871
		public static Game.Random s_random = new Game.Random();
	}
}
