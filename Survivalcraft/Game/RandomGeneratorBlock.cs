using System;

namespace Game
{
	// Token: 0x020000D9 RID: 217
	public class RandomGeneratorBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0001BC24 File Offset: 0x00019E24
		public RandomGeneratorBlock() : base("Models/Gates", "RandomGenerator", 0.375f)
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001BC3B File Offset: 0x00019E3B
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new RandomGeneratorElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0001BC54 File Offset: 0x00019E54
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

		// Token: 0x04000226 RID: 550
		public const int Index = 157;
	}
}
