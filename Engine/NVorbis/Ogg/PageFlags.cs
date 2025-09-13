using System;

namespace NVorbis.Ogg
{
	// Token: 0x0200001B RID: 27
	[Flags]
	internal enum PageFlags
	{
		// Token: 0x040000AB RID: 171
		None = 0,
		// Token: 0x040000AC RID: 172
		ContinuesPacket = 1,
		// Token: 0x040000AD RID: 173
		BeginningOfStream = 2,
		// Token: 0x040000AE RID: 174
		EndOfStream = 4
	}
}
