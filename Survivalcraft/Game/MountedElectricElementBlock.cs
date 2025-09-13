using System;

namespace Game
{
	// Token: 0x020000BC RID: 188
	public abstract class MountedElectricElementBlock : Block, IElectricElementBlock
	{
		// Token: 0x060003E0 RID: 992
		public abstract int GetFace(int value);

		// Token: 0x060003E1 RID: 993
		public abstract ElectricElement CreateElectricElement(SubsystemElectricity subsystemElectricity, int value, int x, int y, int z);

		// Token: 0x060003E2 RID: 994
		public abstract ElectricConnectorType? GetConnectorType(SubsystemTerrain terrain, int value, int face, int connectorFace, int x, int y, int z);

		// Token: 0x060003E3 RID: 995 RVA: 0x000185FB File Offset: 0x000167FB
		public virtual int GetConnectionMask(int value)
		{
			return int.MaxValue;
		}
	}
}
