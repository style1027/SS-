using System;

namespace Game
{
	// Token: 0x02000074 RID: 116
	public class FramedGlassBlock : AlphaTestCubeBlock
	{
		// Token: 0x060002CD RID: 717 RVA: 0x00012FC2 File Offset: 0x000111C2
		public override bool ShouldGenerateFace(SubsystemTerrain subsystemTerrain, int face, int value, int neighborValue, int x, int y, int z)
		{
			return Terrain.ExtractContents(neighborValue) != this.BlockIndex && base.ShouldGenerateFace(subsystemTerrain, face, value, neighborValue, x, y, z);
		}

		// Token: 0x04000161 RID: 353
		public const int Index = 44;
	}
}
