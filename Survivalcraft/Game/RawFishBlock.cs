using System;
using Engine;

namespace Game
{
	// Token: 0x020000DB RID: 219
	public class RawFishBlock : FoodBlock
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x0001BCF6 File Offset: 0x00019EF6
		public RawFishBlock() : base("Models/Fish", Matrix.Identity, Color.White, 241)
		{
		}

		// Token: 0x04000228 RID: 552
		public const int Index = 161;
	}
}
