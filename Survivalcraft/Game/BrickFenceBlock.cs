using System;
using Engine;

namespace Game
{
	// Token: 0x02000024 RID: 36
	public class BrickFenceBlock : FenceBlock
	{
		// Token: 0x0600013F RID: 319 RVA: 0x0000B966 File Offset: 0x00009B66
		public BrickFenceBlock() : base("Models/StoneFence", false, false, 39, new Color(212, 212, 212), Color.White)
		{
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000B990 File Offset: 0x00009B90
		public override bool ShouldConnectTo(int value)
		{
			int num = Terrain.ExtractContents(value);
			return !BlocksManager.Blocks[num].IsTransparent || base.ShouldConnectTo(value);
		}

		// Token: 0x040000B0 RID: 176
		public const int Index = 164;
	}
}
