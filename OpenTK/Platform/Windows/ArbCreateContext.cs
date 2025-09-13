using System;

namespace OpenTK.Platform.Windows
{
	// Token: 0x020000EA RID: 234
	public enum ArbCreateContext
	{
		// Token: 0x040007AA RID: 1962
		CoreProfileBit = 1,
		// Token: 0x040007AB RID: 1963
		CompatibilityProfileBit,
		// Token: 0x040007AC RID: 1964
		DebugBit = 1,
		// Token: 0x040007AD RID: 1965
		ForwardCompatibleBit,
		// Token: 0x040007AE RID: 1966
		MajorVersion = 8337,
		// Token: 0x040007AF RID: 1967
		MinorVersion,
		// Token: 0x040007B0 RID: 1968
		LayerPlane,
		// Token: 0x040007B1 RID: 1969
		ContextFlags,
		// Token: 0x040007B2 RID: 1970
		ErrorInvalidVersion,
		// Token: 0x040007B3 RID: 1971
		ProfileMask = 37158
	}
}
