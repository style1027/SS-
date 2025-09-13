using System;

namespace Game
{
	// Token: 0x0200004B RID: 75
	public class CounterBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000DA45 File Offset: 0x0000BC45
		public CounterBlock() : base("Models/Gates", "Counter", 0.5f)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000DA5C File Offset: 0x0000BC5C
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new CounterElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000DA78 File Offset: 0x0000BC78
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Input);
				}
				ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
				ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
				if ((electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null) || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Output);
				}
			}
			return null;
		}

		// Token: 0x040000F2 RID: 242
		public const int Index = 184;
	}
}
