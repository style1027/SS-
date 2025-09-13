using System;

namespace Game
{
	// Token: 0x02000051 RID: 81
	public class DelayGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060001E2 RID: 482 RVA: 0x0000E7FB File Offset: 0x0000C9FB
		public DelayGateBlock() : base("Models/Gates", "DelayGate", 0.375f)
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000E812 File Offset: 0x0000CA12
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new DelayGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000E82C File Offset: 0x0000CA2C
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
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

		// Token: 0x0400010C RID: 268
		public const int Index = 145;
	}
}
