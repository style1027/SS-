using System;
using Engine;

namespace Game
{
	// Token: 0x02000022 RID: 34
	public class BreadBlock : FoodBlock
	{
		// Token: 0x0600013A RID: 314 RVA: 0x0000B89B File Offset: 0x00009A9B
		public BreadBlock() : base("Models/Bread", Matrix.Identity, Color.White, 242)
		{
		}

		// Token: 0x040000AD RID: 173
		public const int Index = 177;
	}
}
