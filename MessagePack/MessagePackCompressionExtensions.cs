using System;

namespace MessagePack
{
	/// <summary>
	/// Extensions for <see cref="T:MessagePack.MessagePackCompression" />.
	/// </summary>
	// Token: 0x0200001F RID: 31
	internal static class MessagePackCompressionExtensions
	{
		// Token: 0x06000103 RID: 259 RVA: 0x0000764F File Offset: 0x0000584F
		public static bool IsCompression(this MessagePackCompression compression)
		{
			return compression > MessagePackCompression.None;
		}
	}
}
