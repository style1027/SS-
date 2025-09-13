using System;
using System.Collections.Generic;
using Engine;

namespace Game
{
	// Token: 0x0200031E RID: 798
	public class PistonElectricElement : ElectricElement
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x000F4CC0 File Offset: 0x000F2EC0
		public PistonElectricElement(SubsystemElectricity subsystemElectricity, Point3 point) : base(subsystemElectricity, new List<CellFace>
		{
			new CellFace(point.X, point.Y, point.Z, 0),
			new CellFace(point.X, point.Y, point.Z, 1),
			new CellFace(point.X, point.Y, point.Z, 2),
			new CellFace(point.X, point.Y, point.Z, 3),
			new CellFace(point.X, point.Y, point.Z, 4),
			new CellFace(point.X, point.Y, point.Z, 5)
		})
		{
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x000F4D94 File Offset: 0x000F2F94
		public override bool Simulate()
		{
			float num = 0f;
			foreach (ElectricConnection connection in base.Connections)
			{
				if (connection.ConnectorType != ElectricConnectorType.Output && connection.NeighborConnectorType != ElectricConnectorType.Input)
				{
					num = MathUtils.Max(num, connection.NeighborElectricElement.GetOutputVoltage(connection.NeighborConnectorFace));
				}
			}
			int num2 = MathUtils.Max((int)(num * 15.999f) - 7, 0);
			if (num2 != this.m_lastLength)
			{
				this.m_lastLength = num2;
				base.SubsystemElectricity.Project.FindSubsystem<SubsystemPistonBlockBehavior>(true).AdjustPiston(base.CellFaces[0].Point, num2);
			}
			return false;
		}

		// Token: 0x0400122D RID: 4653
		public int m_lastLength = -1;
	}
}
