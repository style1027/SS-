using System;

namespace Game
{
	// Token: 0x02000125 RID: 293
	public class WickerLampBlock : AlphaTestCubeBlock
	{
		// Token: 0x060005EF RID: 1519 RVA: 0x00022EFB File Offset: 0x000210FB
		public override int GetFaceTextureSlot(int face, int value)
		{
			if (face != 5)
			{
				return this.DefaultTextureSlot;
			}
			return 4;
		}

		// Token: 0x040002B1 RID: 689
		public const int Index = 17;
	}
}
