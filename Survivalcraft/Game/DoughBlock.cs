using System;
using Engine;

namespace Game
{
	// Token: 0x02000062 RID: 98
	public class DoughBlock : FoodBlock
	{
		// Token: 0x06000229 RID: 553 RVA: 0x0000F6C1 File Offset: 0x0000D8C1
		public DoughBlock() : base("Models/Bread", Matrix.CreateTranslation(0.5625f, -0.875f, 0f), new Color(241, 231, 214), 247)
		{
		}

		// Token: 0x04000127 RID: 295
		public const int Index = 176;
	}
}
