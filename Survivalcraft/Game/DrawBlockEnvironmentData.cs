using System;
using Engine;

namespace Game
{
	// Token: 0x020002AD RID: 685
	public class DrawBlockEnvironmentData
	{
		// Token: 0x0600184B RID: 6219 RVA: 0x000E2AE3 File Offset: 0x000E0CE3
		public DrawBlockEnvironmentData()
		{
			this.InWorldMatrix = Matrix.Identity;
			this.Humidity = 15;
			this.Temperature = 8;
			this.Light = 15;
		}

		// Token: 0x04001023 RID: 4131
		public DrawBlockMode DrawBlockMode;

		// Token: 0x04001024 RID: 4132
		public SubsystemTerrain SubsystemTerrain;

		// Token: 0x04001025 RID: 4133
		public Matrix InWorldMatrix;

		// Token: 0x04001026 RID: 4134
		public Matrix? ViewProjectionMatrix;

		// Token: 0x04001027 RID: 4135
		public Vector3? BillboardDirection;

		// Token: 0x04001028 RID: 4136
		public int Humidity;

		// Token: 0x04001029 RID: 4137
		public int Temperature;

		// Token: 0x0400102A RID: 4138
		public int Light;
	}
}
