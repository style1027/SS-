using System;

namespace Game
{
	// Token: 0x02000101 RID: 257
	public class SoundGeneratorBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x0001E662 File Offset: 0x0001C862
		public SoundGeneratorBlock() : base("Models/Gates", "SoundGenerator", 0.5f)
		{
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001E679 File Offset: 0x0001C879
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new SoundGeneratorElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x0001E694 File Offset: 0x0001C894
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Bottom)
				{
					ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
					ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
					if (!(electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null) && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Right && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Left && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.In)
					{
						goto IL_6D;
					}
				}
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			IL_6D:
			return null;
		}

		// Token: 0x0400026A RID: 618
		public const int Index = 183;
	}
}
