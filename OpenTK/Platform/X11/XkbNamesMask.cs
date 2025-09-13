using System;

namespace OpenTK.Platform.X11
{
	// Token: 0x02000B52 RID: 2898
	[Flags]
	internal enum XkbNamesMask
	{
		// Token: 0x0400B75F RID: 46943
		Keycodes = 1,
		// Token: 0x0400B760 RID: 46944
		Geometry = 2,
		// Token: 0x0400B761 RID: 46945
		Symbols = 4,
		// Token: 0x0400B762 RID: 46946
		PhysSymbols = 8,
		// Token: 0x0400B763 RID: 46947
		Types = 16,
		// Token: 0x0400B764 RID: 46948
		Compat = 32,
		// Token: 0x0400B765 RID: 46949
		KeyType = 64,
		// Token: 0x0400B766 RID: 46950
		KTLevel = 128,
		// Token: 0x0400B767 RID: 46951
		Indicator = 256,
		// Token: 0x0400B768 RID: 46952
		Key = 512,
		// Token: 0x0400B769 RID: 46953
		KeyAliasesMask = 1024,
		// Token: 0x0400B76A RID: 46954
		VirtualMod = 2048,
		// Token: 0x0400B76B RID: 46955
		Group = 4096,
		// Token: 0x0400B76C RID: 46956
		RG = 8192,
		// Token: 0x0400B76D RID: 46957
		Component = 63,
		// Token: 0x0400B76E RID: 46958
		All = 16383
	}
}
