using System;
using Engine;

namespace Game
{
	// Token: 0x02000301 RID: 769
	public class MemoryBankElectricElement : RotateableElectricElement
	{
		// Token: 0x060019F6 RID: 6646 RVA: 0x000F0C8C File Offset: 0x000EEE8C
		public MemoryBankElectricElement(SubsystemElectricity subsystemElectricity, CellFace cellFace) : base(subsystemElectricity, cellFace)
		{
			this.m_subsystemMemoryBankBlockBehavior = subsystemElectricity.Project.FindSubsystem<SubsystemMemoryBankBlockBehavior>(true);
			MemoryBankData blockData = this.m_subsystemMemoryBankBlockBehavior.GetBlockData(cellFace.Point);
			if (blockData != null)
			{
				this.m_voltage = (float)blockData.LastOutput / 15f;
			}
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x000F0CDC File Offset: 0x000EEEDC
		public override float GetOutputVoltage(int face)
		{
			return this.m_voltage;
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x000F0CE4 File Offset: 0x000EEEE4
		public override bool Simulate()
		{
			float voltage = this.m_voltage;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			float num = 0f;
			int num2 = 0;
			int num3 = 0;
			int rotation = base.Rotation;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(base.CellFaces[0].Face, rotation, connection.ConnectorFace);
					if (connectorDirection != null)
					{
						if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right)
						{
							num2 = (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left)
						{
							num3 = (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
						{
							int num4 = (int)MathUtils.Round(connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace) * 15f);
							flag = (num4 >= 8);
							flag3 = (num4 > 0 && num4 < 8);
							flag2 = true;
						}
						else if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
						{
							num = connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace);
						}
					}
				}
			}
			MemoryBankData memoryBankData = this.m_subsystemMemoryBankBlockBehavior.GetBlockData(base.CellFaces[0].Point);
			int address = num2 + (num3 << 4);
			if (flag2)
			{
				if (flag && this.m_clockAllowed)
				{
					this.m_clockAllowed = false;
					this.m_voltage = ((memoryBankData != null) ? ((float)memoryBankData.Read(address) / 15f) : 0f);
				}
				else if (flag3 && this.m_writeAllowed)
				{
					this.m_writeAllowed = false;
					if (memoryBankData == null)
					{
						memoryBankData = new MemoryBankData();
						this.m_subsystemMemoryBankBlockBehavior.SetBlockData(base.CellFaces[0].Point, memoryBankData);
					}
					memoryBankData.Write(address, (byte)MathUtils.Round(num * 15f));
				}
			}
			else
			{
				this.m_voltage = ((memoryBankData != null) ? ((float)memoryBankData.Read(address) / 15f) : 0f);
			}
			if (!flag)
			{
				this.m_clockAllowed = true;
			}
			if (!flag3)
			{
				this.m_writeAllowed = true;
			}
			if (memoryBankData != null)
			{
				memoryBankData.LastOutput = (byte)MathUtils.Round(this.m_voltage * 15f);
			}
			return this.m_voltage != voltage;
		}

		// Token: 0x0400118D RID: 4493
		public SubsystemMemoryBankBlockBehavior m_subsystemMemoryBankBlockBehavior;

		// Token: 0x0400118E RID: 4494
		public float m_voltage;

		// Token: 0x0400118F RID: 4495
		public bool m_writeAllowed;

		// Token: 0x04001190 RID: 4496
		public bool m_clockAllowed;
	}
}
