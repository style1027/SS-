using System;

namespace MessagePack
{
	/// <summary>
	/// https://github.com/msgpack/msgpack/blob/master/spec.md#serialization-type-to-format-conversion.
	/// </summary>
	// Token: 0x0200001A RID: 26
	public enum MessagePackType : byte
	{
		// Token: 0x04000061 RID: 97
		Unknown,
		// Token: 0x04000062 RID: 98
		Integer,
		// Token: 0x04000063 RID: 99
		Nil,
		// Token: 0x04000064 RID: 100
		Boolean,
		// Token: 0x04000065 RID: 101
		Float,
		// Token: 0x04000066 RID: 102
		String,
		// Token: 0x04000067 RID: 103
		Binary,
		// Token: 0x04000068 RID: 104
		Array,
		// Token: 0x04000069 RID: 105
		Map,
		// Token: 0x0400006A RID: 106
		Extension
	}
}
