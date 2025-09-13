using System;

namespace Game
{
	// Token: 0x020000C2 RID: 194
	public class NorGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00018D41 File Offset: 0x00016F41
		public NorGateBlock() : base("Models/Gates", "NorGate", 0.375f)
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00018D58 File Offset: 0x00016F58
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new NorGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00018D74 File Offset: 0x00016F74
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

		// Token: 0x040001EE RID: 494
		public const int Index = 135;
	}
}
