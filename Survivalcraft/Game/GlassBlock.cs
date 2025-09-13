using System;

namespace Game
{
	// Token: 0x0200007B RID: 123
	public class GlassBlock : AlphaTestCubeBlock
	{
		// Token: 0x060002FA RID: 762 RVA: 0x00014411 File Offset: 0x00012611
		public override bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue, int x, int y, int z)
		{
			return Terrain.ExtractContents(neighborValue) != this.BlockIndex && base.ShouldGenerateFace(subsystemTerrain, face, value, neighborValue, x, y, z);
		}

		// Token: 0x0400016E RID: 366
		public const int Index = 15;
	}
}
