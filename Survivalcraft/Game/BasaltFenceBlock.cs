using System;
using Engine;

namespace Game
{
	// Token: 0x02000016 RID: 22
	public class BasaltFenceBlock : FenceBlock
	{
		// Token: 0x060000EF RID: 239 RVA: 0x0000A52A File Offset: 0x0000872A
		public BasaltFenceBlock() : base("Models/StoneFence", false, false, 40, new Color(212, 212, 212), Color.White)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000A554 File Offset: 0x00008754
		public override bool ShouldConnectTo(int value)
		{
			int num = Terrain.ExtractContents(value);
			return !BlocksManager.Blocks[num].IsTransparent || base.ShouldConnectTo(value);
		}

		// Token: 0x04000098 RID: 152
		public const int Index = 163;
	}
}
