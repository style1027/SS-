using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200005F RID: 95
	public class DirtStairsBlock : StairsBlock
	{
		// Token: 0x06000203 RID: 515 RVA: 0x0000EDEA File Offset: 0x0000CFEA
		public DirtStairsBlock() : base(2)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000EDF3 File Offset: 0x0000CFF3
		public override int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			return value;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000EDF8 File Offset: 0x0000CFF8
		public override int? GetPaintColor(int value)
		{
			return null;
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000EE0E File Offset: 0x0000D00E
		public override IEnumerable<int> GetCreativeValues()
		{
			DirtStairsBlock.<GetCreativeValues>d__4 <GetCreativeValues>d__ = new DirtStairsBlock.<GetCreativeValues>d__4(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0400011E RID: 286
		public const int Index = 260;
	}
}
