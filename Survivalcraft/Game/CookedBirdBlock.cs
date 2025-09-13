using System;
using Engine;

namespace Game
{
	// Token: 0x0200003D RID: 61
	public class CookedBirdBlock : FoodBlock
	{
		// Token: 0x0600019D RID: 413 RVA: 0x0000D666 File Offset: 0x0000B866
		public CookedBirdBlock() : base("Models/Bird", Matrix.Identity, new Color(150, 69, 15), 239)
		{
		}

		// Token: 0x040000E4 RID: 228
		public const int Index = 78;
	}
}
