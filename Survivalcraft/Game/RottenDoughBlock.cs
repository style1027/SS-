using System;
using Engine;

namespace Game
{
	// Token: 0x020000E3 RID: 227
	public class RottenDoughBlock : FoodBlock
	{
		// Token: 0x060004C5 RID: 1221 RVA: 0x0001C2E8 File Offset: 0x0001A4E8
		public RottenDoughBlock() : base("Models/Bread", Matrix.CreateTranslation(-0.375f, -0.25f, 0f), new Color(192, 255, 212), FoodBlock.m_compostValue)
		{
		}

		// Token: 0x04000236 RID: 566
		public const int Index = 247;
	}
}
