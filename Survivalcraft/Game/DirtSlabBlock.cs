using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x0200005E RID: 94
	public class DirtSlabBlock : SlabBlock
	{
		// Token: 0x060001FF RID: 511 RVA: 0x0000EDB6 File Offset: 0x0000CFB6
		public DirtSlabBlock() : base(2, 2)
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000EDC0 File Offset: 0x0000CFC0
		public override int Paint(SubsystemTerrain terrain, int value, int? color)
		{
			return value;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000EDC4 File Offset: 0x0000CFC4
		public override int? GetPaintColor(int value)
		{
			return null;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000EDDA File Offset: 0x0000CFDA
		public override IEnumerable<int> GetCreativeValues()
		{
			DirtSlabBlock.<GetCreativeValues>d__4 <GetCreativeValues>d__ = new DirtSlabBlock.<GetCreativeValues>d__4(-2);
			<GetCreativeValues>d__.<>4__this = this;
			return <GetCreativeValues>d__;
		}

		// Token: 0x0400011D RID: 285
		public const int Index = 259;
	}
}
