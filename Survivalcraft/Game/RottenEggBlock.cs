using System;
using Engine;

namespace Game
{
	// Token: 0x020000E4 RID: 228
	public class RottenEggBlock : FoodBlock
	{
		// Token: 0x060004C6 RID: 1222 RVA: 0x0001C322 File Offset: 0x0001A522
		public RottenEggBlock() : base("Models/RottenEgg", Matrix.Identity, Color.White, 246)
		{
		}

		// Token: 0x04000237 RID: 567
		public const int Index = 246;
	}
}
