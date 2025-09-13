using System;
using Engine;

namespace Game
{
	// Token: 0x0200003E RID: 62
	public class CookedFishBlock : FoodBlock
	{
		// Token: 0x0600019E RID: 414 RVA: 0x0000D68B File Offset: 0x0000B88B
		public CookedFishBlock() : base("Models/Fish", Matrix.Identity, new Color(160, 80, 40), 241)
		{
		}

		// Token: 0x040000E5 RID: 229
		public const int Index = 162;
	}
}
