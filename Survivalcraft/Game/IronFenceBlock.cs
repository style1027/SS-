using System;
using Engine;

namespace Game
{
	// Token: 0x02000090 RID: 144
	public class IronFenceBlock : FenceBlock
	{
		// Token: 0x0600034A RID: 842 RVA: 0x0001594C File Offset: 0x00013B4C
		public IronFenceBlock() : base("Models/IronFence", true, true, 58, new Color(192, 192, 192), new Color(80, 80, 80))
		{
		}

		// Token: 0x04000194 RID: 404
		public const int Index = 193;
	}
}
