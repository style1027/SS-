using System;

namespace Game
{
	// Token: 0x020002B6 RID: 694
	public class ElectricConnection
	{
		// Token: 0x04001080 RID: 4224
		public CellFace CellFace;

		// Token: 0x04001081 RID: 4225
		public int ConnectorFace;

		// Token: 0x04001082 RID: 4226
		public ElectricConnectorType ConnectorType;

		// Token: 0x04001083 RID: 4227
		public ElectricElement NeighborElectricElement;

		// Token: 0x04001084 RID: 4228
		public CellFace NeighborCellFace;

		// Token: 0x04001085 RID: 4229
		public int NeighborConnectorFace;

		// Token: 0x04001086 RID: 4230
		public ElectricConnectorType NeighborConnectorType;
	}
}
