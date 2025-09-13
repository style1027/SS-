using System;
using Engine;

namespace Game
{
	// Token: 0x020000E6 RID: 230
	public class RottenMeatBlock : FoodBlock
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x0001C369 File Offset: 0x0001A569
		public RottenMeatBlock() : base("Models/Meat", Matrix.CreateTranslation(-0.0625f, 0f, 0f), Color.White, FoodBlock.m_compostValue)
		{
		}

		// Token: 0x04000239 RID: 569
		public const int Index = 240;
	}
}
