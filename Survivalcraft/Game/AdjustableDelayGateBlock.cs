using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200000D RID: 13
	public class AdjustableDelayGateBlock : RotateableMountedElectricElementBlock
	{
		// Token: 0x060000BA RID: 186 RVA: 0x00009468 File Offset: 0x00007668
		public AdjustableDelayGateBlock() : base("Models/Gates", "AdjustableDelayGate", 0.375f)
		{
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00009480 File Offset: 0x00007680
		public override void GetDropValues(SubsystemTerrain subsystemTerrain, int oldValue, int newValue, int toolLevel, List<BlockDropValue> dropValues, out bool showDebris)
		{
			showDebris = true;
			if (toolLevel >= this.RequiredToolLevel)
			{
				int delay = AdjustableDelayGateBlock.GetDelay(Terrain.ExtractData(oldValue));
				int data = AdjustableDelayGateBlock.SetDelay(0, delay);
				dropValues.Add(new BlockDropValue
				{
					Value = Terrain.MakeBlockValue(224, 0, data),
					Count = 1
				});
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000094DA File Offset: 0x000076DA
		public override ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z)
		{
			return new AdjustableDelayGateElectricElement(subsystemElectricity, new CellFace(x, y, z, this.GetFace(value)));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000094F4 File Offset: 0x000076F4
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

		// Token: 0x060000BE RID: 190 RVA: 0x0000956B File Offset: 0x0000776B
		public static int GetDelay(int data)
		{
			return data >> 5 & 255;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00009576 File Offset: 0x00007776
		public static int SetDelay(int data, int delay)
		{
			return (data & -8161) | (delay & 255) << 5;
		}

		// Token: 0x04000078 RID: 120
		public const int Index = 224;
	}
}
