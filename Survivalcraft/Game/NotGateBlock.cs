using System;

namespace Game
{
	// Token: 0x020000C3 RID: 195
	public class NotGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x00018DF5 File Offset: 0x00016FF5
		public NotGateBlock() : base("Models/Gates", "NotGate", 0.375f)
		{
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00018E0C File Offset: 0x0001700C
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new NotGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00018E28 File Offset: 0x00017028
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

		// Token: 0x040001EF RID: 495
		public const int Index = 140;
	}
}
