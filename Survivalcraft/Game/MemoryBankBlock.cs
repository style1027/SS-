using System;

namespace Game
{
	// Token: 0x020000B7 RID: 183
	public class MemoryBankBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060003CD RID: 973 RVA: 0x00018051 File Offset: 0x00016251
		public MemoryBankBlock() : base("Models/Gates", "MemoryBank", 0.875f)
		{
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00018068 File Offset: 0x00016268
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new MemoryBankElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00018084 File Offset: 0x00016284
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Right || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Left || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.Bottom || connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Input);
				}
				ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
				ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
				if (electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null)
				{
					return new ElectricConnectorType?(ElectricConnectorType.Output);
				}
			}
			return null;
		}

		// Token: 0x040001D8 RID: 472
		public const int Index = 186;
	}
}
