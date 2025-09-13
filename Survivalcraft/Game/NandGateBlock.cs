using System;

namespace Game
{
	// Token: 0x020000C1 RID: 193
	public class NandGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x06000400 RID: 1024 RVA: 0x00018C8D File Offset: 0x00016E8D
		public NandGateBlock() : base("Models/Gates", "NandGate", 0.5f)
		{
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x00018CA4 File Offset: 0x00016EA4
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new NandGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00018CC0 File Offset: 0x00016EC0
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

		// Token: 0x040001ED RID: 493
		public const int Index = 134;
	}
}
