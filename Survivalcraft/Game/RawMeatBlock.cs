using System;
using Engine;

namespace Game
{
	// Token: 0x020000DC RID: 220
	public class RawMeatBlock : FoodBlock
	{
		// Token: 0x060004B1 RID: 1201 RVA: 0x0001BD12 File Offset: 0x00019F12
		public RawMeatBlock() : base("Models/Meat", Matrix.Identity, Color.White, 240)
		{
		}

		// Token: 0x04000229 RID: 553
		public const int Index = 88;
	}
}
