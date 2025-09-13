using System;
using Engine;

namespace Game
{
	// Token: 0x020000DA RID: 218
	public class RawBirdBlock : FoodBlock
	{
		// Token: 0x060004AF RID: 1199 RVA: 0x0001BCCB File Offset: 0x00019ECB
		public RawBirdBlock() : base("Models/Bird", Matrix.Identity, new Color(224, 170, 164), 239)
		{
		}

		// Token: 0x04000227 RID: 551
		public const int Index = 77;
	}
}
