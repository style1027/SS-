using System;
using Engine;

namespace Game
{
	// Token: 0x0200003F RID: 63
	public class CookedMeatBlock : FoodBlock
	{
		// Token: 0x0600019F RID: 415 RVA: 0x0000D6B0 File Offset: 0x0000B8B0
		public CookedMeatBlock() : base("Models/Meat", Matrix.Identity, new Color(155, 122, 51), 240)
		{
		}

		// Token: 0x040000E6 RID: 230
		public const int Index = 89;
	}
}
