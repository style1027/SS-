using System;
using Engine;
using Engine.Graphics;

namespace Game
{
	// Token: 0x020000CD RID: 205
	public class PigmentBlock : FlatBlock
	{
		// Token: 0x06000448 RID: 1096 RVA: 0x00019E9C File Offset: 0x0001809C
		public override void DrawBlock(PrimitivesRenderer3D primitivesRenderer, int value, Color color, float size, ref Matrix matrix, DrawBlockEnvironmentData environmentData)
		{
			int value2 = Terrain.ExtractData(value);
			BlocksManager.DrawFlatOrImageExtrusionBlock(primitivesRenderer, value, size, ref matrix, null, color * SubsystemPalette.GetColor(environmentData, new int?(value2)), false, environmentData);
		}

		// Token: 0x04000204 RID: 516
		public const int Index = 130;
	}
}
