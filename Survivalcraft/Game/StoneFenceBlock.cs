using System;
using Engine;

namespace Game
{
	// Token: 0x02000110 RID: 272
	public class StoneFenceBlock : FenceBlock
	{
		// Token: 0x06000591 RID: 1425 RVA: 0x00020C9A File Offset: 0x0001EE9A
		public StoneFenceBlock() : base("Models/StoneFence", false, false, 24, new Color(212, 212, 212), Color.White)
		{
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00020CC4 File Offset: 0x0001EEC4
		public override bool ShouldConnectTo(int value)
		{
			int num = Terrain.ExtractContents(value);
			return !BlocksManager.Blocks[num].IsTransparent || base.ShouldConnectTo(value);
		}

		// Token: 0x0400028B RID: 651
		public const int Index = 202;
	}
}
