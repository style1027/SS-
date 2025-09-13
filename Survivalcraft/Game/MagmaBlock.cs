using System;
using Engine;

namespace Game
{
	// Token: 0x020000AC RID: 172
	public class MagmaBlock : FluidBlock
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x00017B6C File Offset: 0x00015D6C
		public MagmaBlock() : base(MagmaBlock.MagmaMaxLevel)
		{
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00017B79 File Offset: 0x00015D79
		public override bool IsFaceTransparent(SubsystemTerrain subsystemTerrain, int face, int value)
		{
			return FluidBlock.GetIsTop(Terrain.ExtractData(value)) && face != 5;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00017B94 File Offset: 0x00015D94
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			base.GenerateFluidTerrainVertices(generator, value, x, y, z, Color.White, Color.White, geometry.OpaqueSubsetsByFace);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00017BBF File Offset: 0x00015DBF
		public override bool ShouldAvoid(int value)
		{
			return true;
		}

		// Token: 0x040001C8 RID: 456
		public const int Index = 92;

		// Token: 0x040001C9 RID: 457
		public static int MagmaMaxLevel = 4;
	}
}
