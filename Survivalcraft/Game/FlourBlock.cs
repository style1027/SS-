using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x0200006F RID: 111
	public class FlourBlock : FlatBlock
	{
		// Token: 0x0600029B RID: 667 RVA: 0x00012508 File Offset: 0x00010708
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color * new Color(248, 255, 232), false, environmentData);
		}

		// Token: 0x04000152 RID: 338
		public const int Index = 175;
	}
}
