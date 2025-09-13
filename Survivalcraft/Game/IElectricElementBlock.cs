using System;

namespace Game
{
	// Token: 0x02000086 RID: 134
	public interface IElectricElementBlock
	{
		// Token: 0x0600032F RID: 815
		ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z);

		// Token: 0x06000330 RID: 816
		ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z);

		// Token: 0x06000331 RID: 817
		int GetConnectionMask(int value);
	}
}
