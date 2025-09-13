using System;

namespace Game
{
	// Token: 0x020000C7 RID: 199
	public class OrGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x000192BF File Offset: 0x000174BF
		public OrGateBlock() : base("Models/Gates", "OrGate", 0.375f)
		{
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000192D6 File Offset: 0x000174D6
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new OrGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x000192F0 File Offset: 0x000174F0
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Input);
				}
				ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
				ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
				if ((electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null) || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Output);
				}
			}
			return null;
		}

		// Token: 0x040001F6 RID: 502
		public const int Index = 143;
	}
}
