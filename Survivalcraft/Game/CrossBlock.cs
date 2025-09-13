using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200004D RID: 77
	public abstract class CrossBlock : Block
	{
		// Token: 0x060001BF RID: 447 RVA: 0x0000DC34 File Offset: 0x0000BE34
		public override void GenerateTerrainVertices(BlockGeometryGenerator generator, TerrainGeometry geometry, int value, int x, int y, int z)
		{
			generator.GenerateCrossfaceVertices(this, value, x, y, z, Color.White, this.GetFaceTextureSlot(0, value), geometry.SubsetAlphaTest);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000DC62 File Offset: 0x0000BE62
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}
	}
}
