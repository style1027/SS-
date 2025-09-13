using System;

namespace Game
{
	// Token: 0x020002B7 RID: 695
	public class ElectricConnectionPath
	{
		// Token: 0x0600186F RID: 6255 RVA: 0x000E4D24 File Offset: 0x000E2F24
		public ElectricConnectionPath(int neighborOffsetX, int neighborOffsetY, int neighborOffsetZ, int neighborFace, int connectorFace, int neighborConnectorFace)
		{
			this.NeighborOffsetX = neighborOffsetX;
			this.NeighborOffsetY = neighborOffsetY;
			this.NeighborOffsetZ = neighborOffsetZ;
			this.NeighborFace = neighborFace;
			this.ConnectorFace = connectorFace;
			this.NeighborConnectorFace = neighborConnectorFace;
		}

		// Token: 0x04001087 RID: 4231
		public readonly int NeighborOffsetX;

		// Token: 0x04001088 RID: 4232
		public readonly int NeighborOffsetY;

		// Token: 0x04001089 RID: 4233
		public readonly int NeighborOffsetZ;

		// Token: 0x0400108A RID: 4234
		public readonly int NeighborFace;

		// Token: 0x0400108B RID: 4235
		public readonly int ConnectorFace;

		// Token: 0x0400108C RID: 4236
		public readonly int NeighborConnectorFace;
	}
}
