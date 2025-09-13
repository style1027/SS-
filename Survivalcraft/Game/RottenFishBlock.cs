using System;
using Engine;

namespace Game
{
	// Token: 0x020000E5 RID: 229
	public class RottenFishBlock : FoodBlock
	{
		// Token: 0x060004C7 RID: 1223 RVA: 0x0001C33E File Offset: 0x0001A53E
		public RottenFishBlock() : base("Models/Fish", Matrix.CreateTranslation(-0.125f, 0.125f, 0f), Color.White, FoodBlock.m_compostValue)
		{
		}

		// Token: 0x04000238 RID: 568
		public const int Index = 241;
	}
}
