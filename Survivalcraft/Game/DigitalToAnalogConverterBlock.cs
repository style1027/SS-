using System;

namespace Game
{
	// Token: 0x0200005C RID: 92
	public class DigitalToAnalogConverterBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0000ECD5 File Offset: 0x0000CED5
		public DigitalToAnalogConverterBlock() : base("Models/Gates", "DigitalToAnalogConverter", 0.375f)
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000ECEC File Offset: 0x0000CEEC
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new DigitalToAnalogConverterElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000ED08 File Offset: 0x0000CF08
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Output);
				}
				if (connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Bottom)
				{
					ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
					ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
					if (!(electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null) && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Right && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Left)
					{
						goto IL_74;
					}
				}
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			IL_74:
			return null;
		}

		// Token: 0x0400011B RID: 283
		public const int Index = 180;
	}
}
