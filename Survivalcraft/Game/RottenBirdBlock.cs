using System;
using Engine;

namespace Game
{
	// Token: 0x020000E1 RID: 225
	public class RottenBirdBlock : FoodBlock
	{
		// Token: 0x060004C3 RID: 1219 RVA: 0x0001C292 File Offset: 0x0001A492
		public RottenBirdBlock() : base("Models/Bird", Matrix.CreateTranslation(-0.9375f, 0.4375f, 0f), Color.White, FoodBlock.m_compostValue)
		{
		}

		// Token: 0x04000234 RID: 564
		public const int Index = 239;
	}
}
