using System;
using System.Collections.Generic;

namespace Game
{
	// Token: 0x020000F2 RID: 242
	public class SaplingBlock : CrossBlock
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x0001CACC File Offset: 0x0001ACCC
		public override string GetDisplayName(SubsystemTerrain subsystemTerrain, int value)
		{
			switch (Terrain.ExtractData(value))
			{
			case 0:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 1)
				});
			case 1:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 2)
				});
			case 2:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 3)
				});
			case 3:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 4)
				});
			case 4:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 5)
				});
			default:
				return LanguageControl.Get(new string[]
				{
					LanguageControl.Get("BaseSaplingBlock", 6)
				});
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001CB9C File Offset: 0x0001AD9C
		public override int GetFaceTextureSlot(int face, int value)
		{
			switch (Terrain.ExtractData(value))
			{
			case 0:
				return 56;
			case 1:
				return 72;
			case 2:
				return 73;
			case 3:
				return 73;
			case 4:
				return 72;
			case 5:
				return 110;
			default:
				return 56;
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001CBE4 File Offset: 0x0001ADE4
		public override IEnumerable<int> GetCreativeValues()
		{
			return new SaplingBlock.<GetCreativeValues>d__3(-2);
		}

		// Token: 0x04000248 RID: 584
		public const int Index = 119;
	}
}
