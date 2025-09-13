using System;

namespace Game
{
	// Token: 0x02000106 RID: 262
	public class SRLatchBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x0001ECB8 File Offset: 0x0001CEB8
		public SRLatchBlock() : base("Models/Gates", "SRLatch", 0.375f)
		{
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001ECCF File Offset: 0x0001CECF
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new SRLatchElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001ECE8 File Offset: 0x0001CEE8
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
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

		// Token: 0x04000274 RID: 628
		public const int Index = 146;
	}
}
