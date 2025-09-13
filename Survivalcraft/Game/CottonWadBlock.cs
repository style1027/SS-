using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200004A RID: 74
	public class CottonWadBlock : FlatBlock
	{
		// Token: 0x060001B6 RID: 438 RVA: 0x0000DA2B File Offset: 0x0000BC2B
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color, false, environmentData);
		}

		// Token: 0x040000F1 RID: 241
		public const int Index = 205;
	}
}
