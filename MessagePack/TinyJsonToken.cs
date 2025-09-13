using System;

namespace MessagePack
{
	// Token: 0x02000016 RID: 22
	internal enum TinyJsonToken
	{
		// Token: 0x04000043 RID: 67
		None,
		// Token: 0x04000044 RID: 68
		StartObject,
		// Token: 0x04000045 RID: 69
		EndObject,
		// Token: 0x04000046 RID: 70
		StartArray,
		// Token: 0x04000047 RID: 71
		EndArray,
		// Token: 0x04000048 RID: 72
		Number,
		// Token: 0x04000049 RID: 73
		String,
		// Token: 0x0400004A RID: 74
		True,
		// Token: 0x0400004B RID: 75
		False,
		// Token: 0x0400004C RID: 76
		Null
	}
}
