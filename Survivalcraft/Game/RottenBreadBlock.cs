using System;
using Engine;

namespace Game
{
	// Token: 0x020000E2 RID: 226
	public class RottenBreadBlock : FoodBlock
	{
		// Token: 0x060004C4 RID: 1220 RVA: 0x0001C2BD File Offset: 0x0001A4BD
		public RottenBreadBlock() : base("Models/Bread", Matrix.CreateTranslation(-0.375f, -0.25f, 0f), Color.White, FoodBlock.m_compostValue)
		{
		}

		// Token: 0x04000235 RID: 565
		public const int Index = 242;
	}
}
