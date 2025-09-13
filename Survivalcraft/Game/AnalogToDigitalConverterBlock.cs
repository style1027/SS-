using System;

namespace Game
{
	// Token: 0x02000010 RID: 16
	public class AnalogToDigitalConverterBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060000C5 RID: 197 RVA: 0x000095B8 File Offset: 0x000077B8
		public AnalogToDigitalConverterBlock() : base("Models/Gates", "AnalogToDigitalConverter", 0.375f)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000095CF File Offset: 0x000077CF
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new AnalogToDigitalConverterElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000095E8 File Offset: 0x000077E8
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Input);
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
				return new ElectricConnectorType?(ElectricConnectorType.Output);
			}
			IL_74:
			return null;
		}

		// Token: 0x0400007A RID: 122
		public const int Index = 181;
	}
}
