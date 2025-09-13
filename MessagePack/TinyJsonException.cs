using System;
using System.Runtime.Serialization;

namespace MessagePack
{
	// Token: 0x02000018 RID: 24
	[Serializable]
	public class TinyJsonException : MessagePackSerializationException
	{
		// Token: 0x060000E5 RID: 229 RVA: 0x00006A6C File Offset: 0x00004C6C
		public TinyJsonException(string message) : base(message)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006A75 File Offset: 0x00004C75
		protected TinyJsonException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}
	}
}
