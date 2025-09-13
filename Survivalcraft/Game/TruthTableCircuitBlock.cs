using System;

namespace Game
{
	// Token: 0x0200011F RID: 287
	public class TruthTableCircuitBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060005DF RID: 1503 RVA: 0x00022AB2 File Offset: 0x00020CB2
		public TruthTableCircuitBlock() : base("Models/Gates", "TruthTableCircuit", 0.5f)
		{
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00022AC9 File Offset: 0x00020CC9
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new TruthTableCircuitElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00022AE4 File Offset: 0x00020CE4
		public override ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z)
		{
			int data = Terrain.ExtractData(value);
			if (this.GetFace(value) == face)
			{
				ElectricConnectorDirection? connectorDirection = SubsystemElectricity.GetConnectorDirection(this.GetFace(value), RotateableMountedElectricElementBlock.GetRotation(data), connectorFace);
				if (connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Right && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Left && connectorDirection.GetValueOrDefault() != ElectricConnectorDirection.Bottom)
				{
					ElectricConnectorDirection? electricConnectorDirection = connectorDirection;
					ElectricConnectorDirection electricConnectorDirection2 = ElectricConnectorDirection.Top;
					if (!(electricConnectorDirection.GetValueOrDefault() == electricConnectorDirection2 & electricConnectorDirection != null))
					{
						if (connectorDirection.GetValueOrDefault() == ElectricConnectorDirection.In)
						{
							return new ElectricConnectorType?(ElectricConnectorType.Output);
						}
						goto IL_74;
					}
				}
				return new ElectricConnectorType?(ElectricConnectorType.Input);
			}
			IL_74:
			return null;
		}

		// Token: 0x040002A9 RID: 681
		public const int Index = 188;
	}
}
