using System;

namespace Game
{
	// Token: 0x020000DD RID: 221
	public class RealTimeClockBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x0001BD2E File Offset: 0x00019F2E
		public RealTimeClockBlock() : base("Models/Gates", "RealTimeClock", 0.5f)
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0001BD45 File Offset: 0x00019F45
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new RealTimeClockElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0001BD60 File Offset: 0x00019F60
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
				ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
				if ((electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null) || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Output);
				}
			}
			return null;
		}

		// Token: 0x0400022A RID: 554
		public const int Index = 187;
	}
}
